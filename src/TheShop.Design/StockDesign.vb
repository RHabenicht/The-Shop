Imports System.Text.Json
Imports System.Text.Json.Serialization

Public NotInheritable Class StockDesign
    <JsonRequired>
    Public Property ChassisId As String
    <JsonRequired>
    Public Property PowerPlantId As String
    <JsonIgnore(Condition:=JsonIgnoreCondition.WhenWritingNull)>
    Public Property AuxiliaryPowerPlantId As String
    <JsonIgnore(Condition:=JsonIgnoreCondition.WhenWritingNull)>
    Public Property StreetIndex As Decimal?
    <JsonIgnore(Condition:=JsonIgnoreCondition.WhenWritingNull)>
    Public Property Name As String
    Public Property SpecialtyClass As VehicleSpecialtyClass
    <JsonIgnore(Condition:=JsonIgnoreCondition.WhenWritingNull)>
    Public Property EngineStress As Integer?
    Public Property MarkupAdjustment As Decimal
    Public Property CargoCapacity As Decimal?
    Public Property LoadCapacityKg As Decimal?
    Public Property Additions As New List(Of DesignAddition)
    <JsonIgnore(Condition:=JsonIgnoreCondition.WhenWritingNull)>
    Public Property Upgrades As DesignUpgrades
    <JsonIgnore(Condition:=JsonIgnoreCondition.WhenWritingNull)>
    Public Property LegacyReference As JsonElement?
    <JsonIgnore(Condition:=JsonIgnoreCondition.WhenWritingNull)>
    Public Property LegacyImportNotes As List(Of String)
    <JsonIgnore(Condition:=JsonIgnoreCondition.WhenWritingNull)>
    Public Property AvailabilityClass As VehicleAvailabilityClass?
    <JsonIgnore(Condition:=JsonIgnoreCondition.WhenWritingNull)>
    Public Property CatalogModifications As List(Of ModificationSelection)
    <JsonIgnore(Condition:=JsonIgnoreCondition.WhenWritingNull)>
    Public Property InstalledRetrofits As List(Of ModificationSelection)
    <JsonIgnore(Condition:=JsonIgnoreCondition.WhenWritingNull)>
    Public Property Payload As List(Of VehiclePayloadItem)
    <JsonIgnore(Condition:=JsonIgnoreCondition.WhenWritingNull)>
    Public Property EquipmentSettings As List(Of EquipmentSetting)
    <JsonIgnore(Condition:=JsonIgnoreCondition.WhenWritingNull)>
    Public Property Workspaces As List(Of WorkspaceAllocation)

    Public Function Calculate(catalog As IReadOnlyList(Of StockChassis)) As StockDesignResult
        If Additions Is Nothing Then Throw New ArgumentException("Additions must be an array.")
        If Additions.Any(Function(item) item Is Nothing) Then Throw New ArgumentException("An addition cannot be null.")
        If LegacyImportNotes IsNot Nothing AndAlso LegacyImportNotes.Any(Function(note) note Is Nothing) Then Throw New ArgumentException("Import notes cannot contain null entries.")
        If Not [Enum].IsDefined(SpecialtyClass) Then Throw New ArgumentException("Unknown vehicle specialty class.")
        If AvailabilityClass.HasValue AndAlso Not [Enum].IsDefined(AvailabilityClass.Value) Then Throw New ArgumentException("Unknown Availability class.")
        Dim designSelections = RetrofitCatalog.NormalizeSelections(CatalogModifications)
        Dim retrofitSelections = RetrofitCatalog.NormalizeSelections(InstalledRetrofits)
        If EngineStress.HasValue AndAlso EngineStress.Value < 0 Then Throw New ArgumentException("Permanent engine Stress cannot be negative.")
        Dim chassis = StockCatalog.FindById(catalog, ChassisId)
        Dim powerPlant = chassis.PowerPlants.SingleOrDefault(
            Function(candidate) String.Equals(candidate.Id, PowerPlantId, StringComparison.OrdinalIgnoreCase))
        If powerPlant Is Nothing Then
            Throw New ArgumentException($"Power plant '{PowerPlantId}' is unavailable for '{chassis.Id}' in this catalog.")
        End If

        powerPlant = DesignEnhancements.PreparePlant(chassis, powerPlant, designSelections)
        Dim auxiliary = AuxiliaryEngine.Resolve(AuxiliaryPowerPlantId, chassis)
        If auxiliary IsNot Nothing Then
            Dim sharedEnhancements = designSelections.Where(Function(item) item IsNot Nothing AndAlso
                Not String.Equals(item.Id, "hybrid-engine", StringComparison.OrdinalIgnoreCase)).ToArray()
            auxiliary = DesignEnhancements.PreparePlant(chassis, auxiliary, sharedEnhancements)
        End If
        Dim maximumLoad = If(auxiliary Is Nothing, powerPlant.MaximumLoadKg, Math.Min(powerPlant.MaximumLoadKg, auxiliary.MaximumLoadKg))
        Dim startingLoad = If(auxiliary Is Nothing, powerPlant.StartingLoadKg, Math.Min(powerPlant.StartingLoadKg, auxiliary.StartingLoadKg))
        Dim cargo = If(CargoCapacity, chassis.StartingCargo)
        Dim load = If(LoadCapacityKg, startingLoad)
        Dim configuredListCost As Decimal
        Dim configuredStreetCost As Decimal
        Dim payloadAdditions = VehiclePayload.Additions(Me, chassis, configuredListCost, configuredStreetCost)
        Dim design As New VehicleDesign With {
            .ChassisDesignPoints = chassis.DesignPoints,
            .PowerPlantDesignPoints = powerPlant.DesignPoints,
            .ChassisMarkup = chassis.Markup,
            .CargoCapacity = cargo,
            .LoadCapacityKg = load,
            .StreetIndex = If(StreetIndex, BookStreetIndex()),
            .MarkupAdjustment = MarkupAdjustment,
            .Additions = If(Additions, New List(Of DesignAddition)).Concat(payloadAdditions).Concat(WorkspaceRules.Additions(Workspaces)).ToList()
        }
        If auxiliary IsNot Nothing Then
            Dim size = CDec(If(chassis.Hull, chassis.Body).GetValueOrDefault())
            Dim factor = If(chassis.Hull.HasValue, 100D * size * size, 1D)
            design.Additions = New List(Of DesignAddition)(design.Additions) From {
                New DesignAddition With {.Name = "Auxiliary engine — " & auxiliary.Name,
                    .DesignPoints = auxiliary.DesignPoints, .CargoConsumed = (size + factor) * 2D,
                    .LoadConsumedKg = maximumLoad * 0.1D}
            }
        End If
        Dim ratings = If(Upgrades, New DesignUpgrades()).Apply(chassis, powerPlant, design, CargoCapacity, LoadCapacityKg,
            DesignEnhancements.Has(designSelections, "engine-water-seal") AndAlso (chassis.IsDrone OrElse DesignEnhancements.Has(designSelections, "cabin-water-seal")), designSelections)
        If design.CargoCapacity > chassis.MaximumCargo Then
            Throw New ArgumentException($"Cargo capacity exceeds the catalog maximum of {chassis.MaximumCargo} CF.")
        End If
        If design.LoadCapacityKg > maximumLoad Then
            Throw New ArgumentException($"Load capacity exceeds the catalog maximum of {maximumLoad} kg.")
        End If

        Dim validationCargo = design.CargoCapacity
        Dim validationLoad = design.LoadCapacityKg
        Dim priorAdditions = design.Additions.ToArray()
        Dim modifiedRatings As ModifiedRatings = Nothing
        Dim modifications = ModificationCatalog.Apply(designSelections, chassis, powerPlant, design, ratings, modifiedRatings)
        Dim totals = design.Calculate()
        Dim equipmentList = EquipmentCatalog.ListCost(Payload)
        Dim equipmentStreet = EquipmentCatalog.StreetCost(Payload)
        totals.StreetCostNuyen = (totals.BaseCostNuyen - equipmentList) * design.StreetIndex + equipmentStreet
        Dim originalCargo = totals.CargoRemaining + payloadAdditions.Take(If(Payload?.Count, 0)).Sum(Function(item) item.CargoConsumed)
        Dim retrofits = RetrofitCatalog.Apply(retrofitSelections, designSelections, chassis, powerPlant, ratings, totals, validationCargo, validationLoad, modifiedRatings,
                                              design.StreetIndex, If(EffectiveClass().HasValue, VehicleAvailability.Calculate(EffectiveClass().Value, totals.BaseCostNuyen), Nothing), originalCargo, priorAdditions)
        EquipmentCatalog.ValidateActive(Payload, chassis, powerPlant, StockCatalog.FactoryMountSelections(chassis).
            Concat(RetrofitCatalog.CombinedSelections(designSelections, retrofitSelections)).ToArray(), modifiedRatings)
        Dim externalCargo = If(retrofits?.Sum(Function(item) item.Quote.ExternalCargoCapacity), 0D)
        Dim resolvedClass = EffectiveClass()
        Dim availability = If(resolvedClass.HasValue, VehicleAvailability.Calculate(resolvedClass.Value, totals.BaseCostNuyen), Nothing)
        If availability IsNot Nothing AndAlso DesignEnhancements.Has(CatalogModifications, "fin-drive") Then
            availability.Rating += 4D
            availability.PlayerAccessible = availability.Rating <= 30D
        End If
        Return New StockDesignResult With {
            .ChassisId = chassis.Id, .PowerPlantId = powerPlant.Id, .Totals = totals, .UpgradedRatings = ratings,
            .AppliedModifications = modifications, .ModifiedRatings = modifiedRatings, .InstalledRetrofits = retrofits, .AuxiliaryEngine = AuxiliaryEngine.Ratings(auxiliary),
            .ExternalCargoCapacity = externalCargo, .OperatingModes = VehicleOperatingModes.Build(RetrofitCatalog.CombinedSelections(CatalogModifications, InstalledRetrofits), powerPlant, chassis, ratings, modifiedRatings, externalCargo),
            .Availability = availability, .EffectiveStreetIndex = design.StreetIndex, .ConfiguredRetrofitListCost = configuredListCost, .ConfiguredRetrofitStreetCost = configuredStreetCost, .EngineStress = EngineStress, .EffectiveAvailabilityClass = resolvedClass, .OriginalCargoCapacity = originalCargo
        }
    End Function

    Private Function EffectiveClass() As VehicleAvailabilityClass?
        Dim result = AvailabilityClass
        Dim required As VehicleAvailabilityClass? = Nothing
        If DesignEnhancements.Has(CatalogModifications, "smart-armor") OrElse DesignEnhancements.Has(CatalogModifications, "radar-absorbent-materials") OrElse DesignEnhancements.Has(InstalledRetrofits, "radar-absorbent-materials") Then
            required = VehicleAvailabilityClass.Military
        ElseIf DesignEnhancements.Has(InstalledRetrofits, "ablative-armor") Then
            required = VehicleAvailabilityClass.Security
        End If
        If required.HasValue AndAlso (Not result.HasValue OrElse result.Value < required.Value) Then Return required
        Return result
    End Function

    Private Function BookStreetIndex() As Decimal
        Dim index = 1D
        Select Case EffectiveClass().GetValueOrDefault()
            Case VehicleAvailabilityClass.Luxury, VehicleAvailabilityClass.Security
                index = 2D
            Case VehicleAvailabilityClass.Military
                index = 3D
        End Select
        Select Case SpecialtyClass
            Case VehicleSpecialtyClass.Medical
                index += 0.5D
            Case VehicleSpecialtyClass.NonCombat
                index += 1D
            Case VehicleSpecialtyClass.None
            Case Else
                Throw New ArgumentException("Unknown vehicle specialty class.")
        End Select
        If DesignEnhancements.Has(CatalogModifications, "smart-materials") OrElse DesignEnhancements.Has(CatalogModifications, "fin-drive") Then index += 1D
        Return index
    End Function
End Class

Public Module StockCatalog
    Public Function FactoryMountSelections(chassis As StockChassis) As IReadOnlyList(Of ModificationSelection)
        Dim result = RetrofitCatalog.NormalizeSelections(chassis.FactoryEquipment).ToList()
        If chassis.FactoryTorpedoTubes > 0 Then result.Add(New ModificationSelection With {.Id = "factory-torpedo-tube", .Quantity = chassis.FactoryTorpedoTubes})
        Return result
    End Function
    Public Function Read(options As JsonSerializerOptions) As IReadOnlyList(Of StockChassis)
        Using data = GetType(StockChassis).Assembly.GetManifestResourceStream("TheShop.Design.StockCatalog.json")
            Return JsonSerializer.Deserialize(Of StockChassis())(data, options)
        End Using
    End Function

    Public Function FindById(catalog As IReadOnlyList(Of StockChassis), id As String) As StockChassis
        Dim chassis = catalog.SingleOrDefault(
            Function(candidate) String.Equals(candidate.Id, id, StringComparison.OrdinalIgnoreCase))
        If chassis Is Nothing Then
            Throw New ArgumentException($"Unknown catalog chassis '{id}'. Use --catalog to list available chassis.")
        End If
        Return chassis
    End Function
End Module

Public NotInheritable Class StockChassis
    Public Property Id As String
    Public Property Name As String
    Public Property Category As String
    <JsonIgnore(Condition:=JsonIgnoreCondition.WhenWritingDefault)>
    Public Property IsDrone As Boolean
    <JsonIgnore(Condition:=JsonIgnoreCondition.WhenWritingNull)>
    Public Property Pilot As Integer?
    <JsonIgnore(Condition:=JsonIgnoreCondition.WhenWritingNull)>
    Public Property Autonav As Integer?
    <JsonIgnore(Condition:=JsonIgnoreCondition.WhenWritingNull)>
    Public Property Sensor As Integer?
    <JsonIgnore(Condition:=JsonIgnoreCondition.WhenWritingNull)>
    Public Property TakeoffLandingProfile As String
    <JsonIgnore(Condition:=JsonIgnoreCondition.WhenWritingNull)>
    Public Property SetupMinutes As Integer?
    Public Property DesignPoints As Decimal
    Public Property Markup As Decimal
    <JsonIgnore(Condition:=JsonIgnoreCondition.WhenWritingNull)>
    Public Property Body As Integer?
    <JsonIgnore(Condition:=JsonIgnoreCondition.WhenWritingNull)>
    Public Property Armor As Integer?
    <JsonIgnore(Condition:=JsonIgnoreCondition.WhenWritingNull)>
    Public Property Hull As Integer?
    <JsonIgnore(Condition:=JsonIgnoreCondition.WhenWritingNull)>
    Public Property Bulwark As Integer?
    <JsonIgnore(Condition:=JsonIgnoreCondition.WhenWritingNull)>
    Public Property Sonar As Integer?
    <JsonIgnore(Condition:=JsonIgnoreCondition.WhenWritingNull)>
    Public Property StartingDepth As Integer?
    <JsonIgnore(Condition:=JsonIgnoreCondition.WhenWritingNull)>
    Public Property MaximumDepth As Integer?
    <JsonIgnore(Condition:=JsonIgnoreCondition.WhenWritingNull)>
    Public Property OnRoadHandling As Integer?
    <JsonIgnore(Condition:=JsonIgnoreCondition.WhenWritingNull)>
    Public Property OffRoadHandling As Integer?
    <JsonIgnore(Condition:=JsonIgnoreCondition.WhenWritingNull)>
    Public Property Handling As Integer?
    <JsonIgnore(Condition:=JsonIgnoreCondition.WhenWritingNull)>
    Public Property PeopleSpaceCf As Decimal?
    <JsonIgnore(Condition:=JsonIgnoreCondition.WhenWritingNull)>
    Public Property MaximumPeopleSpaceCf As Decimal?
    Public Property StartingCargo As Decimal
    Public Property MaximumCargo As Decimal
    Public Property PowerPlants As StockPowerPlant()
    <JsonIgnore(Condition:=JsonIgnoreCondition.WhenWritingNull)>
    Public Property FactoryEquipment As List(Of ModificationSelection)
    <JsonIgnore(Condition:=JsonIgnoreCondition.WhenWritingNull)>
    Public Property FactoryFeatures As List(Of String)
    <JsonIgnore(Condition:=JsonIgnoreCondition.WhenWritingNull)>
    Public Property FactoryArmStrength As Integer?
    <JsonIgnore(Condition:=JsonIgnoreCondition.WhenWritingDefault)>
    Public Property FactoryTorpedoTubes As Integer
End Class

Public NotInheritable Class StockPowerPlant
    <JsonIgnore(Condition:=JsonIgnoreCondition.WhenWritingNull)>
    Public Property SourceNote As String
    Friend Function Copy() As StockPowerPlant
        Return DirectCast(MemberwiseClone(), StockPowerPlant)
    End Function
    <JsonIgnore>
    Public ReadOnly Property EconomyUnit As String
        Get
            If StartingEconomyKmPerLiter.HasValue Then Return "km/L"
            If StartingEconomyKmPerPowerFactor.HasValue Then Return "km/PF"
            If StartingEconomyKmPerBar.HasValue Then Return "km/bar"
            Return Nothing
        End Get
    End Property

    Public Property Id As String
    Public Property Name As String
    Public Property DesignPoints As Decimal
    Public Property StartingLoadKg As Decimal
    Public Property MaximumLoadKg As Decimal
    <JsonIgnore(Condition:=JsonIgnoreCondition.WhenWritingNull)>
    Public Property StartingSpeed As Integer?
    <JsonIgnore(Condition:=JsonIgnoreCondition.WhenWritingNull)>
    Public Property MaximumSpeed As Integer?
    <JsonIgnore(Condition:=JsonIgnoreCondition.WhenWritingNull)>
    Public Property StartingStallSpeed As Integer?
    <JsonIgnore(Condition:=JsonIgnoreCondition.WhenWritingNull)>
    Public Property MaximumStallSpeed As Integer?
    <JsonIgnore(Condition:=JsonIgnoreCondition.WhenWritingNull)>
    Public Property StartingAcceleration As Integer?
    <JsonIgnore(Condition:=JsonIgnoreCondition.WhenWritingNull)>
    Public Property MaximumAcceleration As Integer?
    <JsonIgnore(Condition:=JsonIgnoreCondition.WhenWritingNull)>
    Public Property Signature As Integer?
    <JsonIgnore(Condition:=JsonIgnoreCondition.WhenWritingNull)>
    Public Property SonarSignature As Integer?
    <JsonIgnore(Condition:=JsonIgnoreCondition.WhenWritingNull)>
    Public Property StartingSecondarySpeed As Integer?
    <JsonIgnore(Condition:=JsonIgnoreCondition.WhenWritingNull)>
    Public Property MaximumSecondarySpeed As Integer?
    <JsonIgnore(Condition:=JsonIgnoreCondition.WhenWritingNull)>
    Public Property StartingEconomyKmPerLiter As Decimal?
    <JsonIgnore(Condition:=JsonIgnoreCondition.WhenWritingNull)>
    Public Property MaximumEconomyKmPerLiter As Decimal?
    <JsonIgnore(Condition:=JsonIgnoreCondition.WhenWritingNull)>
    Public Property FuelLiters As Decimal?
    <JsonIgnore(Condition:=JsonIgnoreCondition.WhenWritingNull)>
    Public Property StartingEconomyKmPerPowerFactor As Decimal?
    <JsonIgnore(Condition:=JsonIgnoreCondition.WhenWritingNull)>
    Public Property MaximumEconomyKmPerPowerFactor As Decimal?
    <JsonIgnore(Condition:=JsonIgnoreCondition.WhenWritingNull)>
    Public Property BatteryPowerFactors As Decimal?
    <JsonIgnore(Condition:=JsonIgnoreCondition.WhenWritingNull)>
    Public Property FuelCellPowerFactors As Decimal?
    <JsonIgnore(Condition:=JsonIgnoreCondition.WhenWritingNull)>
    Public Property RocketPowerFactors As Decimal?
    <JsonIgnore(Condition:=JsonIgnoreCondition.WhenWritingNull)>
    Public Property FuelBars As Decimal?
    <JsonIgnore(Condition:=JsonIgnoreCondition.WhenWritingNull)>
    Public Property StartingEconomyKmPerBar As Decimal?
    <JsonIgnore(Condition:=JsonIgnoreCondition.WhenWritingNull)>
    Public Property MaximumEconomyKmPerBar As Decimal?
    <JsonIgnore(Condition:=JsonIgnoreCondition.WhenWritingNull)>
    Public Property PeopleSpaceKg As Decimal?
End Class

Public NotInheritable Class StockDesignResult
    Public Property OriginalCargoCapacity As Decimal
    Public Property ChassisId As String
    Public Property PowerPlantId As String
    Public Property Totals As DesignTotals
    <JsonIgnore(Condition:=JsonIgnoreCondition.WhenWritingNull)>
    Public Property UpgradedRatings As UpgradedRatings
    <JsonIgnore(Condition:=JsonIgnoreCondition.WhenWritingNull)>
    Public Property Availability As VehicleAvailability
    <JsonIgnore(Condition:=JsonIgnoreCondition.WhenWritingNull)>
    Public Property AppliedModifications As IReadOnlyList(Of DesignAddition)
    <JsonIgnore(Condition:=JsonIgnoreCondition.WhenWritingNull)>
    Public Property ModifiedRatings As ModifiedRatings
    <JsonIgnore(Condition:=JsonIgnoreCondition.WhenWritingDefault)>
    Public Property ExternalCargoCapacity As Decimal
    <JsonIgnore(Condition:=JsonIgnoreCondition.WhenWritingNull)>
    Public Property OperatingModes As IReadOnlyList(Of VehicleOperatingMode)
    <JsonIgnore(Condition:=JsonIgnoreCondition.WhenWritingNull)>
    Public Property AuxiliaryEngine As AuxiliaryEngineRatings
    <JsonIgnore(Condition:=JsonIgnoreCondition.WhenWritingNull)>
    Public Property InstalledRetrofits As IReadOnlyList(Of InstalledRetrofit)
    Public Property EngineStress As Integer?
    Public Property EffectiveAvailabilityClass As VehicleAvailabilityClass?
    Public Property ConfiguredRetrofitListCost As Decimal
    Public Property ConfiguredRetrofitStreetCost As Decimal
    Public Property EffectiveStreetIndex As Decimal
    Public ReadOnly Property RetrofitListPartsCostNuyen As Decimal
        Get
            Return If(InstalledRetrofits?.Sum(Function(item) item.Quote.PartsCostNuyen), 0D) + ConfiguredRetrofitListCost
        End Get
    End Property
    Public ReadOnly Property RetrofitPartsCostNuyen As Decimal?
        Get
            If InstalledRetrofits IsNot Nothing AndAlso InstalledRetrofits.Any(Function(item) Not item.Quote.StreetPartsCostNuyen.HasValue) Then Return Nothing
            Return If(InstalledRetrofits?.Sum(Function(item) item.Quote.StreetPartsCostNuyen.GetValueOrDefault()), 0D) + ConfiguredRetrofitStreetCost
        End Get
    End Property
End Class
