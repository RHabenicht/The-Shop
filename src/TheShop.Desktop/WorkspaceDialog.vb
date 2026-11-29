Imports System.ComponentModel
Imports System.Drawing
Imports System.Text.Json
Imports System.Windows.Forms
Imports TheShop.Design

Friend NotInheritable Class WorkspaceDialog
    Inherits Form
    Private ReadOnly rows As BindingList(Of WorkspaceAllocation)
    Private ReadOnly validationMessage As New Label With {.Name = "workspaceValidation", .AutoSize = True, .ForeColor = Color.DarkRed, .MaximumSize = New Size(850, 0)}
    Public ReadOnly Property Selection As List(Of WorkspaceAllocation)
        Get
            Return If(rows.Count = 0, Nothing, rows.ToList())
        End Get
    End Property
    Public Sub New(current As List(Of WorkspaceAllocation), Optional validate As Action(Of List(Of WorkspaceAllocation)) = Nothing)
        Text = "Workspaces — Rigger 3 Revised pp. 119–120"
        AutoScaleMode = AutoScaleMode.Dpi
        ClientSize = New Size(920, 450)
        MinimumSize = New Size(760, 360)
        StartPosition = FormStartPosition.CenterParent
        rows = New BindingList(Of WorkspaceAllocation)(JsonSerializer.Deserialize(Of List(Of WorkspaceAllocation))(JsonSerializer.Serialize(If(current, New List(Of WorkspaceAllocation)))))
        Dim frame As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 3, .Padding = New Padding(10)}
        frame.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        frame.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        frame.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        Controls.Add(frame)
        frame.Controls.Add(New Label With {.AutoSize = True, .MaximumSize = New Size(880, 0),
            .Text = "Count means people, except vehicle workspaces where it means vehicles. Body applies to serviced vehicles. Miscellaneous uses actual object kg. These allocations reserve CF and load; tools and facility equipment are purchased separately. Enter each workspace once."}, 0, 0)
        Dim grid As New DataGridView With {.Name = "workspaceGrid", .Dock = DockStyle.Fill, .AutoGenerateColumns = False,
            .AllowUserToAddRows = True, .AllowUserToDeleteRows = True, .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells}
        grid.Columns.Add(New DataGridViewComboBoxColumn With {.Name = "Kind", .HeaderText = "Workspace", .DataPropertyName = "Kind", .DataSource = WorkspaceRules.Kinds})
        grid.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "Count", .HeaderText = "Count", .DataPropertyName = "Count"})
        grid.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "Body", .HeaderText = "Vehicle Body", .DataPropertyName = "Body"})
        grid.Columns.Add(New DataGridViewComboBoxColumn With {.Name = "Occupants", .HeaderText = "Occupant size", .DataPropertyName = "Occupants", .DataSource = WorkspaceRules.OccupantSizes})
        grid.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "ObjectWeightKg", .HeaderText = "Actual object kg", .DataPropertyName = "ObjectWeightKg"})
        grid.DataSource = rows
        AddHandler grid.DataError, Sub(sender, e)
            e.ThrowException = False : e.Cancel = True
            validationMessage.Text = "Correct the invalid value before applying. Counts and Body require whole numbers."
        End Sub
        AddHandler grid.CellEndEdit, Sub(sender, e) validationMessage.Text = ""
        frame.Controls.Add(grid, 0, 1)
        Dim actions As New FlowLayoutPanel With {.Dock = DockStyle.Fill, .AutoSize = True}
        Dim apply As New Button With {.Name = "applyWorkspaces", .Text = "Apply", .AutoSize = True, .CausesValidation = False}
        AddHandler apply.Click, Sub(sender, e)
            If Not grid.EndEdit() Then Return
            BindingContext(rows).EndCurrentEdit()
            Try
                WorkspaceRules.Additions(Selection)
                If validate IsNot Nothing Then validate(Selection)
            Catch ex As Exception When TypeOf ex Is ArgumentException OrElse TypeOf ex Is OverflowException
                validationMessage.Text = ex.Message
                Return
            End Try
            DialogResult = DialogResult.OK
        End Sub
        Dim cancel As New Button With {.Text = "Cancel", .DialogResult = DialogResult.Cancel, .AutoSize = True, .CausesValidation = False}
        actions.Controls.Add(apply) : actions.Controls.Add(cancel) : actions.Controls.Add(validationMessage)
        frame.Controls.Add(actions, 0, 2)
        CancelButton = cancel
    End Sub
End Class
