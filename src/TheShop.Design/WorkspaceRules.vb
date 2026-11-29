Imports System.Text.Json.Serialization

Public NotInheritable Class WorkspaceAllocation
    Public Property Kind As String = "Computer / electronics"
    Public Property Count As Integer = 1
    Public Property Body As Integer = 1
    Public Property Occupants As String = "Standard"
    Public Property ObjectWeightKg As Decimal
End Class

Public Module WorkspaceRules
    Public ReadOnly Kinds As String() = {"Computer / electronics","Weapons","Enchanting magic",
        "Medical clinic — patients","Medical clinic — medtechs","Ambulance — patients","Ambulance — medtechs",
        "Miscellaneous","Ritual conjuring / sorcery","Body 0 vehicles","Ground / water vehicles","Fixed-wing aircraft","Other aircraft"}
    Public ReadOnly OccupantSizes As String() = {"Standard","Dwarf only","Troll"}
    Private ReadOnly maximumBodyWeights As Decimal() = {5D,75D,300D,750D,2500D,7500D,20000D,30000D,45000D,60000D,100000D}
    Public Function Quote(item As WorkspaceAllocation) As DesignAddition
        If item Is Nothing OrElse Not Kinds.Contains(item.Kind) OrElse Not OccupantSizes.Contains(item.Occupants) Then Throw New ArgumentException("Choose a listed workspace and occupant size.")
        If item.Count < 1 OrElse item.Body < 0 OrElse item.ObjectWeightKg < 0D Then Throw New ArgumentException("Workspace count must be positive; Body and object mass cannot be negative.")
        Dim factor = If(item.Occupants="Dwarf only",0.5D,If(item.Occupants="Troll",1.5D,1D))
        Dim count=CDec(item.Count), cargo As Decimal, mass As Decimal, vehicleMass As Decimal
        Select Case item.Kind
            Case "Computer / electronics"
                cargo=108D*count : mass=200D*count
            Case "Weapons"
                cargo=512D*count : mass=250D*count
            Case "Enchanting magic"
                cargo=500D + 64D*count : mass=250D*count
            Case "Ritual conjuring / sorcery"
                cargo=500D + 64D*count : mass=100D*count
            Case "Medical clinic — patients"
                cargo=64D*count : mass=150D*count
            Case "Medical clinic — medtechs"
                cargo=96D*count : mass=150D*count
            Case "Ambulance — patients"
                cargo=36D*count : mass=100D*count
            Case "Ambulance — medtechs"
                cargo=48D*count : mass=100D*count
            Case "Miscellaneous"
                cargo=800D : mass=200D*count
                vehicleMass=item.ObjectWeightKg
            Case "Body 0 vehicles"
                cargo=162D*count : mass=200D*count
            Case "Ground / water vehicles","Fixed-wing aircraft","Other aircraft"
                If item.Body < 1 Then Throw New ArgumentException("Use the Body 0 workspace for Body 0 vehicles.")
                Dim body=CDec(item.Body)
                cargo=If(item.Kind="Ground / water vehicles",45D,If(item.Kind="Fixed-wing aircraft",125D,64D))*body*body*body*count
                vehicleMass=maximumBodyWeights(Math.Min(item.Body,10))*count
        End Select
        Return New DesignAddition With {.Name=$"Workspace — {item.Kind} ×{item.Count} ({item.Occupants}; R3 Revised pp. 119–120)",
            .CargoConsumed=cargo*factor,.LoadConsumedKg=mass*factor+vehicleMass}
    End Function
    Public Function Additions(items As IReadOnlyList(Of WorkspaceAllocation)) As IReadOnlyList(Of DesignAddition)
        Return If(items,Array.Empty(Of WorkspaceAllocation)()).Select(Function(item) Quote(item)).ToArray()
    End Function
End Module
