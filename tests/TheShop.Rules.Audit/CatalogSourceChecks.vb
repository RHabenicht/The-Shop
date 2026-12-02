Imports System.Text.Json
Imports TheShop.Design

Public Module CatalogSourceChecks
    Public Sub Run(catalog As IReadOnlyList(Of StockChassis), test As Action(Of String, Action))
        ' Counts transcribed page-by-page from the revised vehicle list, not inferred from implementation.
        Dim pageCounts = {4,5,5,5,9,4,4,5,5,7,6,6,5,10,9,5,6,6,5,5,5,5,4,7,5,5,6,6,5,3,3,4,4,4,4,6}
        For index = 0 To pageCounts.Length - 1
            Dim page = index + 158, expected = pageCounts(index)
            test($"Vehicle list coverage, printed p. {page}", Sub()
                Check(PublishedVehicleCatalog.Vehicles.Where(Function(v) v.SourcePage = page).Count() = expected, "Missing vehicle or variant on page " & page)
            End Sub)
        Next
        test("Published vehicle inventory and unique IDs", Sub()
            Check(PublishedVehicleCatalog.Vehicles.Count = 192, "192 published rows")
            Check(PublishedVehicleCatalog.Vehicles.Select(Function(v) v.Id).Distinct(StringComparer.OrdinalIgnoreCase).Count() = 192, "Unique vehicle IDs")
            For Each vehicle In PublishedVehicleCatalog.Vehicles
                Check(catalog.Any(Function(c) c.Id = vehicle.ChassisId), "Unknown chassis for " & vehicle.Name)
                Check(vehicle.Ratings.Count = 20 AndAlso vehicle.Ratings.All(Function(r) Not String.IsNullOrWhiteSpace(r.Value)), "Incomplete printed row " & vehicle.Name)
                Dim reopened = JsonSerializer.Deserialize(Of PublishedVehicle)(JsonSerializer.Serialize(vehicle))
                Check(PublishedVehicleCatalog.Render(reopened).Contains("Rigger 3 Revised p. " & vehicle.SourcePage), "Source missing on sheet")
            Next
        End Sub)
        Dim vehicleSamples = {
            "ford-americar|Speed|105", "ford-americar|Cost (¥)|20000",
            "volkswagen-superkombi-iii|Load (kg)|150", "volkswagen-superkombi-iii-pickup|Cargo (CF)|4",
            "mct-hachiman|Armor|5 (7)", "colorado-craft-cigarette-hydrofoil|Speed|75 (105)",
            "artemis-industries-nightglider|Fuel|EC (100 PF)", "artemis-industries-nightglider|Economy|0.75 km/L",
            "mf-akihito-class-supercarrier|Cost (¥)|9000000000", "mf-akihito-class-supercarrier|Street Index|—",
            "uss-new-hampshire-class-attack-sub|Speed|50/35 (22/15)",
            "gm-nissan-doberman|Cargo (CF)|2.5", "aeroquip-redball-express|Cost (¥)|85000"}
        For Each sample In vehicleSamples
            Dim fields = sample.Split("|"c)
            test("Printed vehicle value: " & fields(0) & " " & fields(1), Sub()
                Check(PublishedVehicleCatalog.Find(fields(0)).Ratings(fields(1)) = fields(2), sample)
            End Sub)
        Next
        test("Published catalog search and escaped sheet", Sub()
            Check(PublishedVehicleCatalog.Search("Superkombi").Count = 5, "All five Superkombi variants")
            Dim v As New PublishedVehicle With {.Name = "<script>alert(1)</script>", .Category = "A&B", .Ratings = New Dictionary(Of String,String) From {{"Cost", "<1>"}}}
            Dim html = PublishedVehicleCatalog.Render(v)
            Check(Not html.Contains("<script>") AndAlso html.Contains("&lt;script&gt;") AndAlso html.Contains("A&amp;B"), "Escape source and user-facing values")
        End Sub)
        test("Equipment coverage, revised pp. 90–101", Sub()
            Check(EquipmentCatalog.Rules.Count = 71, "71 equipment rows")
            Check(EquipmentCatalog.Rules.Select(Function(r) r.Id).Distinct(StringComparer.OrdinalIgnoreCase).Count() = 71, "Unique equipment IDs")
            Check(EquipmentCatalog.Rules.Where(Function(r) r.Category = "Vehicle weapons").Count() = 13, "13 weapons")
            Check(EquipmentCatalog.Rules.Where(Function(r) r.Category = "Piranha ordnance").Count() = 6, "Six Piranha variants")
            Check(EquipmentCatalog.Rules.Where(Function(r) r.Category = "Remote-control accessories").Count() = 11, "11 deck accessories")
            For Each rule In EquipmentCatalog.Rules
                Dim q = EquipmentCatalog.Quote(rule.Id, rule.MinimumRating)
                Check(Not q.Availability.Contains("{"), "Resolve rating formula")
                Check(rule.SourcePage >= 90 AndAlso rule.SourcePage <= 101, "Source page")
                If Not rule.ReferenceOnly Then
                    Dim p = EquipmentCatalog.CreatePayload(rule.Id, rule.MinimumRating)
                    Check(EquipmentCatalog.Resolve(JsonSerializer.Deserialize(Of VehiclePayloadItem)(JsonSerializer.Serialize(p))).UnitCostNuyen = q.ListCostNuyen, "Payload round trip")
                End If
            Next
        End Sub)
        ' Independent table fixtures: kg / list nuyen / SI, per printed sale unit.
        Dim equipmentSamples = {
            "andrews|1200|600000|-", "firelance|48|300000|-", "harpoon-gun|20|6500|2",
            "light-naval-gun|250|225000|-", "medium-naval-gun|600|475000|-",
            "piranha-launcher|120|15000|3", "relampago|770|620000|-", "vaporizer|1540|1000000|-",
            "vengeance|30|50000|3.5", "vanquisher|45|75000|3.5", "vigilant|90|90000|5",
            "victory|105|125000|5", "xicohtencatl|135|135000|-",
            "piranha-rocket-ap|4|3000|2.5", "piranha-rocket-he|2.5|2500|2.5", "piranha-rocket-ink|2.5|4000|2.5",
            "piranha-missile-ap|4.25|7500|3.5", "piranha-missile-he|2.75|5000|3.5", "piranha-missile-ink|2.75|4000|3.5",
            "harpoons|20|250|1", "explosive-harpoons|20|2000|2", "light-naval-shells|250|800|-",
            "medium-naval-shells|750|1500|-", "light-railgun-slugs|20|150|-", "medium-railgun-slugs|100|800|-", "heavy-railgun-slugs|300|2500|-",
            "aim-11r|90|25000|-", "kingfisher|25|15000|-", "outlaw-i|200|15000|-",
            "outlaw-ii|200|25000|-", "outlaw-iii|200|35000|-", "silencer|250|25000|-", "rascam|160|100000|-",
            "asroc|2250|450000|-", "javelot|495|425000|-", "madcap|750|350000|-", "sea-saber|900|750000|-",
            "sirocco|750|600000|-", "torpedo-decoy|950|150000|-", "torpedo-probe|950|150000|-",
            "morphing-plate|1|5000|2", "oil-slick-sprayer|5|600|2", "oil-refill|2|50|2",
            "smoke-small|2.5|700|1", "smoke-large|5|1000|1", "smoke-small-ir|2.5|840|2", "smoke-large-ir|5|1200|2",
            "spike-strip|5|500|2", "zapper-strip|3|5000|3"}
        For Each sample In equipmentSamples
            Dim fields = sample.Split("|"c)
            test("Printed equipment value: " & fields(0), Sub()
                Dim q = EquipmentCatalog.Quote(fields(0))
                Check(q.UnitWeightKg = Number(fields(1)) AndAlso q.ListCostNuyen = Number(fields(2)), "Printed weight/price")
                If fields(3) = "-" Then
                    Check(Not q.StreetIndex.HasValue AndAlso Not q.StreetCostNuyen.HasValue, "Dash remains unresolved")
                Else
                    Check(q.StreetIndex = Number(fields(3)), "Printed SI")
                End If
            End Sub)
        Next
        test("Ten-round pack weight and price remain per pack", Sub()
            Check(EquipmentCatalog.Find("heavy-railgun-slugs").UnitLabel = "pack of 10", "Pack label")
            Dim p = EquipmentCatalog.CreatePayload("harpoons", quantity:=2)
            Check(p.UnitWeightKg * p.Quantity = 40D AndAlso p.UnitCostNuyen * p.Quantity = 500D, "Two ten-round packs")
        End Sub)
        test("Piranha ammunition requires its specialized launcher when active, p. 89", Sub()
            Dim missile = EquipmentCatalog.CreatePayload("piranha-missile-he")
            missile.Active = True
            Dim d As New StockDesign With {.ChassisId = "attack-submarine", .PowerPlantId = "diesel",
                .CatalogModifications = New List(Of ModificationSelection) From {
                    New ModificationSelection With {.Id = "medium-launch-control", .Quantity = 1},
                    New ModificationSelection With {.Id = "internal-missile-storage", .Quantity = 1}},
                .Payload = New List(Of VehiclePayloadItem) From {missile}}
            Reject(Sub() d.Calculate(catalog))
            Dim launcher = EquipmentCatalog.CreatePayload("piranha-launcher")
            launcher.Active = True
            d.Payload.Add(launcher)
            d.Calculate(catalog)
            launcher.Active = False
            Reject(Sub() d.Calculate(catalog))
            missile.Active = False
            d.Calculate(catalog)
        End Sub)
        test("Active ANDREWS and AIM-11R cannot bypass their platform rules, pp. 88, 91", Sub()
            Dim chassis = StockCatalog.FindById(catalog, "van")
            Dim plant = chassis.PowerPlants.Single(Function(p) p.Id = "gasoline")
            Dim andrews = EquipmentCatalog.CreatePayload("andrews")
            andrews.Active = True
            Reject(Sub() EquipmentCatalog.ValidateActive({andrews}, chassis, plant, Array.Empty(Of ModificationSelection)(), Nothing))
            Dim aim = EquipmentCatalog.CreatePayload("aim-11r")
            aim.Active = True
            Reject(Sub() EquipmentCatalog.ValidateActive({aim}, chassis, plant, Array.Empty(Of ModificationSelection)(), Nothing))
            aim.Active = False
            EquipmentCatalog.ValidateActive({aim}, chassis, plant, Array.Empty(Of ModificationSelection)(), Nothing)
        End Sub)
        test("Software and deck rating formulas, pp. 98–101", Sub()
            Dim q = EquipmentCatalog.Quote("clearsight", 3)
            Check(q.MemoryMp = 54D AndAlso q.ListCostNuyen = 13500D, "Rating squared × 6; ¥250/Mp")
            Check(EquipmentCatalog.Quote("sharpshooter", 3).ListCostNuyen = 18000D, "Multiplier 8")
            Check(EquipmentCatalog.Quote("transponder-library", 4).ListCostNuyen = 960D, "Multiplier 3; ¥20/Mp")
            Check(EquipmentCatalog.Quote("rcd-memory", 200).ListCostNuyen = 1200D, "¥6/Mp")
            Check(EquipmentCatalog.Quote("rigger-decryption", 4).Availability = "6 / 4 days", "Rating-based Availability")
            Check(EquipmentCatalog.Quote("rcd-signal-amplifier", 3).UnitWeightKg = 3D, "Rated amplifier mass")
            Reject(Sub() EquipmentCatalog.Quote("rcd-biofeedback", 4))
            Reject(Sub() EquipmentCatalog.CreatePayload("snake-eyes", 2))
        End Sub)
        test("Equipment uses its SI and canonical values, not vehicle SI", Sub()
            Dim d As New StockDesign With {.ChassisId = "van", .PowerPlantId = "gasoline", .StreetIndex = 3D,
                .Payload = New List(Of VehiclePayloadItem) From {EquipmentCatalog.CreatePayload("harpoon-gun")}}
            d.Payload(0).UnitCostNuyen = 1D
            Dim r = d.Calculate(catalog)
            Check(r.Totals.BaseCostNuyen = 16500D AndAlso r.Totals.StreetCostNuyen = 43000D, "10000 × 3 plus 6500 × 2")
            d.Payload(0) = EquipmentCatalog.CreatePayload("firelance")
            Check(Not d.Calculate(catalog).Totals.StreetCostNuyen.HasValue, "Do not fabricate a military SI")
            d.Payload(0).StreetIndexOverride = 2D
            Check(d.Calculate(catalog).Totals.StreetCostNuyen = 630000D, "GM override")
            Check(VehicleSheet.Render(d,catalog).Contains("Rigger 3 Revised p. 90"), "Saved source metadata")
        End Sub)
        test("Wheeled drone tire choices, with tracked exclusions", Sub()
            Dim c = StockCatalog.FindById(catalog,"medium-wheeled-crawler"), p = c.PowerPlants.First()
            For Each id In {"standard-tires","off-road-tires","improved-suspension"}
                Check(ModificationCatalog.IsCompatible(ModificationCatalog.Rules.Single(Function(r) r.Id=id),c,p),"Missing " & id)
            Next
            Dim tracked=StockCatalog.FindById(catalog,"medium-tracked-crawler")
            Check(Not ModificationCatalog.IsCompatible(ModificationCatalog.Rules.Single(Function(r) r.Id="standard-tires"),tracked,tracked.PowerPlants.First()),"Tracks do not take tires")
        End Sub)
        test("Hull-rated fittings use Hull Factor, p. 114", Sub()
            Dim c=StockCatalog.FindById(catalog,"freighter"),p=c.PowerPlants.First()
            For Each id In {"crane","mechanical-arm","drone-rack-body-1","cabin-gas-seal","airlock","smart-materials","improved-control-surfaces"}
                Check(ModificationCatalog.IsCompatible(ModificationCatalog.Rules.Single(Function(r) r.Id=id),c,p),"Hidden Hull fitting: " & id)
            Next
        End Sub)
        ' Independent workspace fixtures from pp. 119–120, including Body-table maxima on p. 62.
        Dim workspaceSamples = {
            "Computer / electronics|2|1|216|400", "Weapons|2|1|1024|500",
            "Enchanting magic|2|1|628|500", "Ritual conjuring / sorcery|2|1|628|200",
            "Medical clinic — patients|2|1|128|300", "Medical clinic — medtechs|2|1|192|300",
            "Ambulance — patients|2|1|72|200", "Ambulance — medtechs|2|1|96|200",
            "Miscellaneous|2|1|800|400", "Body 0 vehicles|2|0|324|400",
            "Ground / water vehicles|1|2|360|300", "Fixed-wing aircraft|1|3|3375|750",
            "Other aircraft|1|4|4096|2500"}
        For Each sample In workspaceSamples
            Dim fields=sample.Split("|"c)
            test("Printed workspace allocation: " & fields(0), Sub()
                Dim w As New WorkspaceAllocation With {.Kind=fields(0),.Count=Integer.Parse(fields(1)),.Body=Integer.Parse(fields(2))}
                Dim q=WorkspaceRules.Quote(w)
                Check(q.CargoConsumed=Number(fields(3)) AndAlso q.LoadConsumedKg=Number(fields(4)),sample)
            End Sub)
        Next
        test("Workspace occupant sizes preserve actual vehicle and object mass", Sub()
            Dim w As New WorkspaceAllocation With {.Kind="Computer / electronics",.Occupants="Dwarf only"}
            Check(WorkspaceRules.Quote(w).CargoConsumed=54D AndAlso WorkspaceRules.Quote(w).LoadConsumedKg=100D,"Dwarf workspace")
            w.Occupants="Troll"
            Check(WorkspaceRules.Quote(w).CargoConsumed=162D AndAlso WorkspaceRules.Quote(w).LoadConsumedKg=300D,"Troll workspace")
            w.Kind="Ground / water vehicles" : w.Body=2
            Check(WorkspaceRules.Quote(w).CargoConsumed=540D AndAlso WorkspaceRules.Quote(w).LoadConsumedKg=300D,"Vehicle mass is physical mass")
            w.Kind="Miscellaneous" : w.ObjectWeightKg=75D
            Check(WorkspaceRules.Quote(w).CargoConsumed=1200D AndAlso WorkspaceRules.Quote(w).LoadConsumedKg=375D,"Actual object mass")
            w.Kind="Other aircraft" : w.Body=10 : w.Occupants="Standard"
            Check(WorkspaceRules.Quote(w).LoadConsumedKg=100000D,"Body 10 maximum weight")
            Reject(Sub() WorkspaceRules.Quote(New WorkspaceAllocation With {.Count=0}))
            Reject(Sub() WorkspaceRules.Quote(New WorkspaceAllocation With {.Kind="Ground / water vehicles",.Body=0}))
            Reject(Sub() WorkspaceRules.Quote(New WorkspaceAllocation With {.ObjectWeightKg=-1D}))
        End Sub)
        test("Workspace design save and export retain allocations", Sub()
            Dim d As New StockDesign With {.ChassisId="freighter",.PowerPlantId="diesel",
                .Workspaces=New List(Of WorkspaceAllocation) From {New WorkspaceAllocation With {.Kind="Computer / electronics",.Count=2}}}
            Dim baseline As New StockDesign With {.ChassisId="freighter",.PowerPlantId="diesel"}
            Dim reopened=JsonSerializer.Deserialize(Of StockDesign)(JsonSerializer.Serialize(d))
            Check(baseline.Calculate(catalog).Totals.CargoRemaining-reopened.Calculate(catalog).Totals.CargoRemaining=216D,"Reserve workspace CF")
            Check(baseline.Calculate(catalog).Totals.LoadRemainingKg-reopened.Calculate(catalog).Totals.LoadRemainingKg=400D,"Reserve workspace load")
            Check(VehicleSheet.Render(reopened,catalog).Contains("119–120"),"Workspace source retained")
        End Sub)
        test("Kingfishers fit two per heavy slot or torpedo tube, p. 91", Sub()
            Dim c=StockCatalog.FindById(catalog,"attack-submarine")
            Dim listCost As Decimal,streetCost As Decimal
            Dim d As New StockDesign With {.CatalogModifications=New List(Of ModificationSelection) From {
                New ModificationSelection With {.Id="internal-heavy-missile-storage",.Quantity=1}}}
            Dim p=EquipmentCatalog.CreatePayload("kingfisher",quantity:=2)
            p.MountId="internal-heavy-missile-storage"
            d.Payload=New List(Of VehiclePayloadItem) From {p}
            Check(VehiclePayload.Additions(d,c,listCost,streetCost).Sum(Function(a) a.LoadConsumedKg)=50D,"Two Kingfishers per heavy slot")
            p.Quantity=3
            Reject(Sub() VehiclePayload.Additions(d,c,listCost,streetCost))
            p.Quantity=1
            Dim second=EquipmentCatalog.CreatePayload("kingfisher")
            second.MountId=p.MountId
            d.Payload.Add(second)
            VehiclePayload.Additions(d,c,listCost,streetCost)
            d.Payload.Add(second)
            Reject(Sub() VehiclePayload.Additions(d,c,listCost,streetCost))
            d.Payload=New List(Of VehiclePayloadItem) From {p}
            p.MountId="factory-torpedo-tube" : p.Quantity=2
            VehiclePayload.Additions(d,c,listCost,streetCost)
            p.Quantity=3
            Reject(Sub() VehiclePayload.Additions(d,c,listCost,streetCost))
        End Sub)
        test("Chameleon paint cannot coexist with ablative armor, p. 153", Sub()
            Dim d As New StockDesign With {.ChassisId="van",.PowerPlantId="diesel",
                .CatalogModifications=New List(Of ModificationSelection) From {New ModificationSelection With {.Id="chameleon-paint",.Quantity=1}},
                .InstalledRetrofits=New List(Of ModificationSelection) From {New ModificationSelection With {.Id="ablative-armor",.Quantity=1}}}
            Reject(Sub() d.Calculate(catalog))
        End Sub)
    End Sub
    Private Sub Check(value As Boolean?,message As String)
        If Not value.GetValueOrDefault() Then Throw New Exception(message)
    End Sub
    Private Function Number(value As String) As Decimal
        Return Decimal.Parse(value,Globalization.CultureInfo.InvariantCulture)
    End Function
    Private Sub Reject(action As Action)
        Try
            action()
        Catch ex As ArgumentException
            Return
        End Try
        Throw New Exception("Expected a validation failure")
    End Sub
End Module
