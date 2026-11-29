Imports System.ComponentModel
Imports System.Drawing
Imports System.Text.Json
Imports System.Windows.Forms
Imports TheShop.Design

Friend NotInheritable Class PayloadDialog
    Inherits Form
    Private NotInheritable Class MountChoice
        Public Property Id As String
        Public Property Name As String
    End Class
    Private ReadOnly mountChoices As New List(Of MountChoice)
    Private ReadOnly payloadRows As BindingList(Of VehiclePayloadItem)
    Private ReadOnly settingRows As BindingList(Of EquipmentSetting)
    Private ReadOnly validationMessage As New Label With {.Name = "payloadValidation", .AutoSize = True, .ForeColor = Color.DarkRed, .MaximumSize = New Size(900, 0)}
    Public ReadOnly Property Payload As List(Of VehiclePayloadItem)
        Get
            Return If(payloadRows.Count = 0, Nothing, payloadRows.Select(Function(item) EquipmentCatalog.Resolve(item)).ToList())
        End Get
    End Property
    Public ReadOnly Property Settings As List(Of EquipmentSetting)
        Get
            Return If(settingRows.Count = 0, Nothing, settingRows.ToList())
        End Get
    End Property
    Public Sub New(currentPayload As List(Of VehiclePayloadItem), currentSettings As List(Of EquipmentSetting), Optional mounts As IReadOnlyList(Of ModificationSelection) = Nothing,
                   Optional validate As Action(Of List(Of VehiclePayloadItem), List(Of EquipmentSetting)) = Nothing)
        Text = "Payload and individual equipment"
        ClientSize = New Size(1000, 540)
        MinimumSize = New Size(760, 420)
        StartPosition = FormStartPosition.CenterParent
        payloadRows = New BindingList(Of VehiclePayloadItem)(JsonSerializer.Deserialize(Of List(Of VehiclePayloadItem))(JsonSerializer.Serialize(If(currentPayload, New List(Of VehiclePayloadItem)))))
        settingRows = New BindingList(Of EquipmentSetting)(JsonSerializer.Deserialize(Of List(Of EquipmentSetting))(JsonSerializer.Serialize(If(currentSettings, New List(Of EquipmentSetting)))))
        mountChoices.Add(New MountChoice With {.Id = "", .Name = "No mount"})
        Dim ids = If(mounts, Array.Empty(Of ModificationSelection)()).Select(Function(item) item.Id).Concat(payloadRows.Select(Function(item) item.MountId)).Where(Function(id) Not String.IsNullOrWhiteSpace(id)).Distinct(StringComparer.OrdinalIgnoreCase)
        For Each id In ids
            Dim rule = ModificationCatalog.Rules.SingleOrDefault(Function(item) item.Id = id)
            mountChoices.Add(New MountChoice With {.Id = id, .Name = If(rule?.Name, If(id = "factory-torpedo-tube", "Factory torpedo tube", id))})
        Next
        Dim frame As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 3, .Padding = New Padding(10)}
        frame.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        frame.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        frame.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        Controls.Add(frame)
        frame.Controls.Add(New Label With {.Text = "Payload includes weapons, ammunition, crew, tools and carried drones. Enter actual unit weights and list prices. Mount IDs match catalog IDs; instances start at 1.", .AutoSize = True, .MaximumSize = New Size(940, 0)}, 0, 0)
        Dim tabs As New TabControl With {.Dock = DockStyle.Fill}
        Dim payloadPage As New TabPage("Payload / weapons")
        Dim settingsPage As New TabPage("Individual equipment")
        tabs.TabPages.Add(payloadPage)
        tabs.TabPages.Add(settingsPage)
        Dim payloadGrid = MakeGrid("payloadGrid", payloadRows)
        payloadPage.Controls.Add(payloadGrid)
        Dim settingGrid = MakeGrid("equipmentSettingsGrid", settingRows)
        settingsPage.Controls.Add(settingGrid)
        Dim instructions As New Label With {.Dock = DockStyle.Top, .Height = 45, .Text = "Component: Arm strength, Recoil or Amplifier. Target: catalog mount ID for Recoil, or device name for Amplifier. Arm settings use the mechanical-arm instances. Use individual settings instead of a uniform enhancement."}
        settingsPage.Controls.Add(instructions)
        frame.Controls.Add(tabs, 0, 1)
        Dim actions As New FlowLayoutPanel With {.Dock = DockStyle.Fill, .AutoSize = True}
        Dim catalogButton As New Button With {.Name = "browseEquipmentCatalog", .Text = "Equipment catalog…", .AutoSize = True}
        AddHandler catalogButton.Click, Sub(sender, e)
            Using dialog As New EquipmentCatalogDialog()
                If dialog.ShowDialog(Me) = DialogResult.OK Then payloadRows.Add(dialog.Selection)
            End Using
        End Sub
        actions.Controls.Add(catalogButton)
        Dim applyButton As New Button With {.Name = "applyPayload", .Text = "Apply", .AutoSize = True, .CausesValidation = False}
        AddHandler applyButton.Click, Sub(sender, e)
                                          If Not payloadGrid.EndEdit() OrElse Not settingGrid.EndEdit() Then Return
                                          BindingContext(payloadRows).EndCurrentEdit()
                                          BindingContext(settingRows).EndCurrentEdit()
                                          If validate IsNot Nothing Then
                                              Try
                                                  validate(Payload, Settings)
                                              Catch ex As Exception When TypeOf ex Is ArgumentException OrElse TypeOf ex Is OverflowException
                                                  validationMessage.Text = ex.Message
                                                  Return
                                              End Try
                                          End If
                                          DialogResult = DialogResult.OK
                                      End Sub
        Dim cancelButton As New Button With {.Text = "Cancel", .DialogResult = DialogResult.Cancel, .AutoSize = True, .CausesValidation = False}
        actions.Controls.Add(applyButton)
        actions.Controls.Add(cancelButton)
        actions.Controls.Add(validationMessage)
        frame.Controls.Add(actions, 0, 2)
        CancelButton = cancelButton
    End Sub
    Private Function MakeGrid(name As String, data As Object) As DataGridView
        Dim grid As New DataGridView With {.Name = name, .Dock = DockStyle.Fill, .AutoGenerateColumns = False,
            .AllowUserToAddRows = True, .AllowUserToDeleteRows = True, .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells}
        Dim rowType = If(TypeOf data Is BindingList(Of VehiclePayloadItem), GetType(VehiclePayloadItem), GetType(EquipmentSetting))
        For Each field As PropertyDescriptor In TypeDescriptor.GetProperties(rowType)
            If field.Name = "CatalogId" Then Continue For
            Dim column As DataGridViewColumn
            If field.Name = "MountId" Then
                column = New DataGridViewComboBoxColumn With {.DataSource = mountChoices.ToArray(), .DisplayMember = "Name", .ValueMember = "Id"}
            ElseIf field.PropertyType Is GetType(Boolean) Then
                column = New DataGridViewCheckBoxColumn()
            ElseIf field.Name = "Component" Then
                Dim components As New DataGridViewComboBoxColumn()
                components.Items.AddRange({"Arm strength", "Recoil", "Amplifier"})
                column = components
            ElseIf field.Name = "WeaponClass" Then
                Dim choices As New DataGridViewComboBoxColumn()
                choices.Items.Add("")
                choices.Items.AddRange(VehiclePayload.WeaponClasses.Cast(Of Object)().ToArray())
                column = choices
            Else
                column = New DataGridViewTextBoxColumn()
            End If
            column.Name = field.Name
            column.HeaderText = If(field.Name = "UnitWeightKg", "Unit kg", If(field.Name = "UnitCostNuyen", "Unit list ¥", If(field.Name = "UnitCargoCf", "Unit CF", If(field.Name = "MountId", "Mount", field.Name))))
            Select Case field.Name
                Case "CatalogRating" : column.HeaderText = "Rating / Mp"
                Case "CatalogVariant" : column.HeaderText = "Vehicle model / variant"
                Case "StreetIndexOverride" : column.HeaderText = "SI override"
                Case "Active" : column.HeaderText = "Installed / active"
            End Select
            column.DataPropertyName = field.Name
            grid.Columns.Add(column)
        Next
        grid.DataSource = data
        AddHandler grid.CellBeginEdit, Sub(sender, e)
            If Not TypeOf data Is BindingList(Of VehiclePayloadItem) Then Return
            Dim item = TryCast(grid.Rows(e.RowIndex).DataBoundItem, VehiclePayloadItem)
            If item IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(item.CatalogId) AndAlso
                {"Name", "UnitWeightKg", "UnitCostNuyen", "WeaponClass"}.Contains(grid.Columns(e.ColumnIndex).Name) Then e.Cancel = True
        End Sub
        AddHandler grid.DataError, Sub(sender, e)
                                      e.ThrowException = False
                                      e.Cancel = True
                                      validationMessage.Text = "Correct the invalid value before applying. Numeric fields require numbers."
                                  End Sub
        AddHandler grid.CellEndEdit, Sub(sender, e) validationMessage.Text = ""
        Return grid
    End Function
End Class
