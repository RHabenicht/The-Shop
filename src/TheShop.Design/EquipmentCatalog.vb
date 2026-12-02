Imports System.Globalization
Imports System.Text.Json

Public NotInheritable Class EquipmentRule
    Public Property Id As String
    Public Property Name As String
    Public Property Category As String
    Public Property SourcePage As Integer
    Public Property UnitLabel As String
    Public Property UnitWeightKg As Decimal?
    Public Property CostNuyen As Decimal?
    Public Property StreetIndex As Decimal?
    Public Property Availability As String
    Public Property Legality As String
    Public Property WeaponClass As String
    Public Property Specifications As Dictionary(Of String, String)
    Public Property Notes As String
    Public Property ReferenceOnly As Boolean
    Public Property ParameterLabel As String
    Public Property MinimumRating As Integer = 1
    Public Property MaximumRating As Integer = Integer.MaxValue
    Public Property CostPerParameter As Decimal
    Public Property WeightPerParameter As Decimal
    Public Property SoftwareMultiplier As Integer
    Public Property SoftwareCostPerMp As Decimal = 250D
End Class

Public NotInheritable Class EquipmentQuote
    Public Property Rule As EquipmentRule
    Public Property Parameter As Integer
    Public Property UnitWeightKg As Decimal?
    Public Property ListCostNuyen As Decimal?
    Public Property Availability As String
    Public Property MemoryMp As Decimal?
    Public Property StreetIndex As Decimal?
    Public ReadOnly Property StreetCostNuyen As Decimal?
        Get
            Return ListCostNuyen * StreetIndex
        End Get
    End Property
End Class

Public Module EquipmentCatalog
    Private ReadOnly entries As IReadOnlyList(Of EquipmentRule) = Load()
    Public ReadOnly Property Rules As IReadOnlyList(Of EquipmentRule)
        Get
            Return entries
        End Get
    End Property
    Private Function Load() As IReadOnlyList(Of EquipmentRule)
        Using data = GetType(EquipmentRule).Assembly.GetManifestResourceStream("TheShop.Design.EquipmentCatalog.json")
            Return Array.AsReadOnly(JsonSerializer.Deserialize(Of EquipmentRule())(data))
        End Using
    End Function
    Public Function Find(id As String) As EquipmentRule
        Dim rule = entries.SingleOrDefault(Function(item) String.Equals(item.Id, id, StringComparison.OrdinalIgnoreCase))
        If rule Is Nothing Then Throw New ArgumentException($"Unknown equipment catalog entry '{id}'.")
        Return rule
    End Function
    Public Function Quote(id As String, Optional parameter As Integer = 1, Optional streetIndexOverride As Decimal? = Nothing) As EquipmentQuote
        Dim rule = Find(id)
        If rule.ParameterLabel IsNot Nothing AndAlso (parameter < rule.MinimumRating OrElse parameter > rule.MaximumRating) Then
            Throw New ArgumentException($"{rule.Name}: {rule.ParameterLabel} must be between {rule.MinimumRating} and {rule.MaximumRating}.")
        End If
        If streetIndexOverride.HasValue AndAlso streetIndexOverride.Value <= 0D Then Throw New ArgumentException("A Street Index override must be positive.")
        Dim memory As Decimal? = Nothing
        Dim price = rule.CostNuyen
        If rule.SoftwareMultiplier > 0 Then
            memory = CDec(parameter) * parameter * rule.SoftwareMultiplier
            price = memory * rule.SoftwareCostPerMp
        ElseIf rule.ParameterLabel IsNot Nothing Then
            price += rule.CostPerParameter * parameter
        End If
        Dim weight = rule.UnitWeightKg
        If rule.WeightPerParameter > 0D Then weight = parameter * rule.WeightPerParameter
        Dim availability = rule.Availability.Replace("{rating+2}", (CDec(parameter) + 2D).ToString(CultureInfo.InvariantCulture)).
            Replace("{rating*2}", (CDec(parameter) * 2D).ToString(CultureInfo.InvariantCulture)).
            Replace("{rating*12}", (CDec(parameter) * 12D).ToString(CultureInfo.InvariantCulture)).
            Replace("{rating}", parameter.ToString(CultureInfo.InvariantCulture))
        Return New EquipmentQuote With {.Rule = rule, .Parameter = parameter, .UnitWeightKg = weight,
            .ListCostNuyen = price, .StreetIndex = If(streetIndexOverride, rule.StreetIndex), .Availability = availability, .MemoryMp = memory}
    End Function
    Private Function PayloadName(quote As EquipmentQuote) As String
        Dim name = quote.Rule.Name
        If quote.Rule.ParameterLabel IsNot Nothing Then name &= $" ({quote.Rule.ParameterLabel} {quote.Parameter})"
        If quote.Rule.UnitLabel <> "each" Then name &= " (" & quote.Rule.UnitLabel & ")"
        Return name
    End Function
    Public Function CreatePayload(id As String, Optional parameter As Integer = 1, Optional quantity As Integer = 1) As VehiclePayloadItem
        Dim quote = EquipmentCatalog.Quote(id, parameter)
        If quote.Rule.ReferenceOnly Then Throw New ArgumentException("This is a reference entry, not vehicle payload.")
        If quantity < 1 Then Throw New ArgumentException("Equipment quantity must be positive.")
        Return New VehiclePayloadItem With {.CatalogId = quote.Rule.Id, .CatalogRating = parameter, .Quantity = quantity,
            .Name = PayloadName(quote), .UnitCostNuyen = quote.ListCostNuyen.Value, .UnitWeightKg = quote.UnitWeightKg.GetValueOrDefault()}
    End Function
    Public Function Resolve(item As VehiclePayloadItem) As VehiclePayloadItem
        If item Is Nothing OrElse String.IsNullOrWhiteSpace(item.CatalogId) Then Return item
        Dim quote = EquipmentCatalog.Quote(item.CatalogId, item.CatalogRating, item.StreetIndexOverride)
        If quote.Rule.ReferenceOnly Then Throw New ArgumentException("Character implants and unpriced reference entries cannot be installed as vehicle payload.")
        Return New VehiclePayloadItem With {.CatalogId = quote.Rule.Id, .CatalogRating = item.CatalogRating,
            .CatalogVariant = item.CatalogVariant, .Active = item.Active, .StreetIndexOverride = item.StreetIndexOverride,
            .Quantity = item.Quantity, .Name = PayloadName(quote) & If(String.IsNullOrWhiteSpace(item.CatalogVariant), "", " — " & item.CatalogVariant),
            .UnitCostNuyen = quote.ListCostNuyen.Value, .UnitWeightKg = quote.UnitWeightKg.GetValueOrDefault(), .UnitCargoCf = item.UnitCargoCf,
            .MountId = item.MountId, .MountNumber = item.MountNumber, .Direction = item.Direction,
            .WeaponClass = If(String.IsNullOrWhiteSpace(item.MountId), "", quote.Rule.WeaponClass)}
    End Function
    Public Function ListCost(payload As IReadOnlyList(Of VehiclePayloadItem)) As Decimal
        Return If(payload, Array.Empty(Of VehiclePayloadItem)()).Where(Function(item) item IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(item.CatalogId)).
            Sum(Function(item) Resolve(item).UnitCostNuyen * item.Quantity)
    End Function
    Public Function StreetCost(payload As IReadOnlyList(Of VehiclePayloadItem)) As Decimal?
        Dim total As Decimal = 0D
        For Each item In If(payload, Array.Empty(Of VehiclePayloadItem)())
            If item Is Nothing OrElse String.IsNullOrWhiteSpace(item.CatalogId) Then Continue For
            Dim quote = EquipmentCatalog.Quote(item.CatalogId, item.CatalogRating, item.StreetIndexOverride)
            If Not quote.StreetCostNuyen.HasValue Then Return Nothing
            total += quote.StreetCostNuyen.Value * item.Quantity
        Next
        Return total
    End Function
    Public Sub ValidateActive(payload As IReadOnlyList(Of VehiclePayloadItem), chassis As StockChassis, plant As StockPowerPlant,
                              selections As IReadOnlyList(Of ModificationSelection), ratings As ModifiedRatings)
        Dim pilot = If(ratings?.Pilot, chassis.Pilot.GetValueOrDefault())
        Dim softwareRating As Long
        Dim seen As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
        For Each item In If(payload, Array.Empty(Of VehiclePayloadItem)())
            If item Is Nothing OrElse String.IsNullOrWhiteSpace(item.CatalogId) Then Continue For
            Dim rule = Find(item.CatalogId)
            If item.Active AndAlso rule.Category = "Autosofts" Then
                If Not DesignEnhancements.Has(selections, "autosoft-interpretation") Then Throw New ArgumentException("An active autosoft requires an autosoft interpretation system.")
                If item.CatalogRating > pilot Then Throw New ArgumentException("An active autosoft rating cannot exceed the drone's Pilot rating.")
                If item.Quantity <> 1 OrElse Not seen.Add(rule.Id) Then Throw New ArgumentException("Activate one copy of each autosoft.")
                If rule.Id = "performance-profile" AndAlso String.IsNullOrWhiteSpace(item.CatalogVariant) Then Throw New ArgumentException("Identify the vehicle model for Performance Profile.")
                softwareRating += item.CatalogRating
            End If
            If Not String.IsNullOrWhiteSpace(item.MountId) Then
                If rule.Id = "andrews" AndAlso (plant.Id <> "nuclear" OrElse Not item.MountId.StartsWith("remote-", StringComparison.OrdinalIgnoreCase) OrElse
                    Not {"medium", "large", "extra-large"}.Any(Function(size) item.MountId.Contains(size & "-turret", StringComparison.OrdinalIgnoreCase))) Then
                    Throw New ArgumentException("ANDREWS requires nuclear power and a medium or larger remote turret.")
                End If
                If rule.Id = "aim-11r" AndAlso Not (chassis.Category.Contains("Aircraft") OrElse chassis.Category = "Rotor Craft") Then Throw New ArgumentException("AIM-11R missiles can be mounted only on aircraft.")
            End If
            If item.Active AndAlso rule.Id = "andrews" AndAlso String.IsNullOrWhiteSpace(item.MountId) Then
                Throw New ArgumentException("An installed ANDREWS requires a medium or larger remote turret on a nuclear-powered vehicle.")
            End If
            If item.Active AndAlso rule.Id = "aim-11r" AndAlso Not (chassis.Category.Contains("Aircraft") OrElse chassis.Category = "Rotor Craft") Then
                Throw New ArgumentException("An installed AIM-11R is restricted to aircraft.")
            End If
            If item.Active AndAlso rule.Id = "piranha-launcher" Then
                If Not DesignEnhancements.Has(selections, "medium-launch-control") OrElse Not DesignEnhancements.Has(selections, "internal-missile-storage") Then
                    Throw New ArgumentException("A Piranha launcher requires medium launch control and internal missile mounts.")
                End If
            End If
            If item.Active AndAlso rule.Category = "Piranha ordnance" AndAlso
                Not payload.Any(Function(candidate) candidate IsNot Nothing AndAlso candidate.Active AndAlso
                    String.Equals(candidate.CatalogId, "piranha-launcher", StringComparison.OrdinalIgnoreCase)) Then
                Throw New ArgumentException("Active Piranha ammunition requires an installed Piranha launcher.")
            End If
        Next
        If softwareRating > CLng(pilot) * 2 Then Throw New ArgumentException("Combined active autosoft ratings cannot exceed Pilot × 2.")
    End Sub
End Module
