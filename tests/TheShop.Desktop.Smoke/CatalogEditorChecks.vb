Imports System.Windows.Forms
Imports TheShop.Design
Imports TheShop.Desktop

Public Module CatalogEditorChecks
    Public Sub Run()
        Using dialog As New EquipmentCatalogDialog()
            dialog.Show() : Application.DoEvents()
            Dim search=Find(Of TextBox)(dialog,"equipmentSearch")
            Dim list=Find(Of ListBox)(dialog,"equipmentCatalog")
            Dim add=Find(Of Button)(dialog,"addCatalogEquipment")
            Dim rating=Find(Of NumericUpDown)(dialog,"equipmentRating")
            For Each rule In EquipmentCatalog.Rules
                list.SelectedItem=rule
                Application.DoEvents()
                Check(add.Enabled <> rule.ReferenceOnly,"Reference-only selection " & rule.Id)
                Check(Find(Of TextBox)(dialog,"equipmentDetails").Text.Contains("p. " & rule.SourcePage),"Source shown " & rule.Id)
            Next
            search.Text="storage memory" : rating.Value=1000000
            search.Text="biofeedback" : Application.DoEvents()
            Check(rating.Maximum=3 AndAlso rating.Value<=3,"Rating range adjusts without throwing")
            search.Text="harpoon gun" : Application.DoEvents()
            Check(list.Items.Count=1 AndAlso dialog.Selection.UnitCostNuyen=6500D,"Catalog payload selection")
            search.Text="no such equipment 99" : Application.DoEvents()
            Check(Not add.Enabled,"Empty search disables Add")
            dialog.Close()
        End Using
        Using dialog As New PublishedVehicleDialog()
            dialog.Show() : Application.DoEvents()
            Dim search=Find(Of TextBox)(dialog,"publishedVehicleSearch")
            Dim list=Find(Of ListBox)(dialog,"publishedVehicleList")
            Check(list.Items.Count=192,"All published vehicles shown")
            search.Text="Superkombi" : Application.DoEvents()
            Check(list.Items.Count=5,"Variant search")
            Check(Find(Of TextBox)(dialog,"publishedVehicleDetails").Text.Contains("p. 172"),"Vehicle source")
            search.Text="no such vehicle 99" : Application.DoEvents()
            Check(Not Find(Of Button)(dialog,"exportPublishedVehicle").Enabled,"Empty search disables export")
            dialog.Close()
        End Using
        Using dialog As New PayloadDialog(New List(Of VehiclePayloadItem) From {EquipmentCatalog.CreatePayload("harpoons")},Nothing)
            dialog.Show() : Application.DoEvents()
            Check(Find(Of Button)(dialog,"browseEquipmentCatalog").Enabled,"Catalog reachable from payload editor")
            Check(Find(Of DataGridView)(dialog,"payloadGrid").Columns.Cast(Of DataGridViewColumn)().All(Function(c) c.Name<>"CatalogId"),"Internal IDs hidden")
            Check(dialog.Payload.Single().UnitWeightKg=20D,"Catalog units retained")
            dialog.Close()
        End Using
    End Sub
    Private Function Find(Of T As Control)(form As Control,name As String) As T
        Return DirectCast(form.Controls.Find(name,True).Single(),T)
    End Function
    Private Sub Check(value As Boolean,message As String)
        If Not value Then Throw New Exception(message)
    End Sub
End Module
