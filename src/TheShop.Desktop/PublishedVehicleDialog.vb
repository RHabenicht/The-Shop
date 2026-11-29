Imports System.Drawing
Imports System.IO
Imports System.Windows.Forms
Imports TheShop.Design

Friend NotInheritable Class PublishedVehicleDialog
    Inherits Form
    Private ReadOnly entries As New ListBox With {.Name = "publishedVehicleList", .Dock = DockStyle.Fill, .DisplayMember = NameOf(PublishedVehicle.Name)}
    Private ReadOnly details As New TextBox With {.Name = "publishedVehicleDetails", .Multiline = True, .ReadOnly = True, .Dock = DockStyle.Fill, .ScrollBars = ScrollBars.Vertical}
    Public Sub New()
        Text = "Rigger 3 Revised vehicle catalog"
        AutoScaleMode = AutoScaleMode.Dpi
        ClientSize = New Size(980, 650)
        MinimumSize = New Size(800, 480)
        StartPosition = FormStartPosition.CenterParent
        Dim frame As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 4, .Padding = New Padding(12)}
        frame.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        frame.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        frame.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        frame.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        Controls.Add(frame)
        Dim search As New TextBox With {.Name = "publishedVehicleSearch", .Dock = DockStyle.Fill, .PlaceholderText = "Search published vehicles, drones and variants…"}
        frame.Controls.Add(search, 0, 0)
        Dim split As New SplitContainer With {.Size = New Size(940, 500), .Dock = DockStyle.Fill, .SplitterDistance = 380}
        split.Panel1.Controls.Add(entries) : split.Panel2.Controls.Add(details)
        frame.Controls.Add(split, 0, 1)
        frame.Controls.Add(New Label With {.AutoSize = True, .Text = "Published statistics and factory features. Build new vehicles with the chassis and power plant selections in the editor."}, 0, 2)
        Dim actions As New FlowLayoutPanel With {.AutoSize = True, .Dock = DockStyle.Fill}
        Dim export As New Button With {.Name = "exportPublishedVehicle", .Text = "Export vehicle sheet…", .AutoSize = True}
        AddHandler export.Click, Sub(sender, e)
            Dim vehicle = TryCast(entries.SelectedItem, PublishedVehicle)
            If vehicle Is Nothing Then Return
            Using dialog As New SaveFileDialog With {.Filter = "HTML vehicle sheet|*.html", .DefaultExt = "html", .AddExtension = True, .FileName = vehicle.Id & ".html"}
                If dialog.ShowDialog(Me) <> DialogResult.OK Then Return
                Try
                    File.WriteAllText(dialog.FileName, PublishedVehicleCatalog.Render(vehicle))
                Catch ex As Exception When TypeOf ex Is IOException OrElse TypeOf ex Is UnauthorizedAccessException
                    MessageBox.Show(Me, ex.Message, "Cannot export vehicle", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End Using
        End Sub
        Dim closeButton As New Button With {.Text = "Close", .DialogResult = DialogResult.Cancel, .AutoSize = True}
        actions.Controls.Add(export) : actions.Controls.Add(closeButton) : frame.Controls.Add(actions, 0, 3)
        CancelButton = closeButton
        Dim showSelection As Action = Sub()
            Dim vehicle = TryCast(entries.SelectedItem, PublishedVehicle)
            export.Enabled = vehicle IsNot Nothing
            If vehicle Is Nothing Then
                details.Text = "No matching vehicles." : Return
            End If
            Dim lines As New List(Of String) From {vehicle.Name, $"Rigger 3 Revised p. {vehicle.SourcePage}", vehicle.Category, ""}
            For Each rating In vehicle.Ratings
                lines.Add(rating.Key & ": " & rating.Value)
            Next
            If vehicle.MaximumDepth.HasValue Then lines.Add($"Maximum depth: {vehicle.MaximumDepth} m")
            If Not String.IsNullOrWhiteSpace(vehicle.Features) Then lines.Add(Environment.NewLine & vehicle.Features)
            details.Text = String.Join(Environment.NewLine, lines)
        End Sub
        AddHandler entries.SelectedIndexChanged, Sub(sender, e) showSelection()
        AddHandler search.TextChanged, Sub(sender, e)
            entries.DataSource = PublishedVehicleCatalog.Search(search.Text).ToArray()
            showSelection()
        End Sub
        entries.DataSource = PublishedVehicleCatalog.Search("").ToArray()
        showSelection()
    End Sub
End Class
