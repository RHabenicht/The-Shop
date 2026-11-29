Imports System.Drawing
Imports System.Globalization
Imports System.Windows.Forms
Imports TheShop.Design

Friend NotInheritable Class EquipmentCatalogDialog
    Inherits Form
    Private ReadOnly search As New TextBox With {.Name = "equipmentSearch", .Dock = DockStyle.Fill, .PlaceholderText = "Find a weapon, ammunition, accessory or autosoft…"}
    Private ReadOnly entries As New ListBox With {.Name = "equipmentCatalog", .Dock = DockStyle.Fill, .DisplayMember = NameOf(EquipmentRule.Name)}
    Private ReadOnly details As New TextBox With {.Name = "equipmentDetails", .Multiline = True, .ReadOnly = True, .Dock = DockStyle.Fill, .ScrollBars = ScrollBars.Vertical}
    Private ReadOnly rating As New NumericUpDown With {.Name = "equipmentRating", .Minimum = 1, .Maximum = 1000000, .Value = 1}
    Private ReadOnly count As New NumericUpDown With {.Name = "equipmentQuantity", .Minimum = 1, .Maximum = 1000000, .Value = 1}
    Private ReadOnly variantBox As New TextBox With {.Name = "equipmentVariant", .Width = 180, .PlaceholderText = "Vehicle model, if required"}
    Private ReadOnly active As New CheckBox With {.Name = "equipmentActive", .AutoSize = True, .Text = "Installed / active"}
    Private ReadOnly add As New Button With {.Name = "addCatalogEquipment", .Text = "Add to payload", .AutoSize = True}
    Private adjusting As Boolean
    Public ReadOnly Property Selection As VehiclePayloadItem
        Get
            Dim rule = DirectCast(entries.SelectedItem, EquipmentRule)
            Dim result = EquipmentCatalog.CreatePayload(rule.Id, CInt(rating.Value), CInt(count.Value))
            result.CatalogVariant = If(String.IsNullOrWhiteSpace(variantBox.Text), Nothing, variantBox.Text.Trim())
            result.Active = active.Checked
            Return result
        End Get
    End Property
    Public Sub New()
        Text = "Rigger 3 Revised equipment catalog"
        AutoScaleMode = AutoScaleMode.Dpi
        ClientSize = New Size(930, 560)
        MinimumSize = New Size(800, 480)
        StartPosition = FormStartPosition.CenterParent
        Dim frame As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 4, .Padding = New Padding(12)}
        frame.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        frame.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        frame.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        frame.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        Controls.Add(frame)
        frame.Controls.Add(search, 0, 0)
        Dim split As New SplitContainer With {.Size = New Size(900, 430), .Dock = DockStyle.Fill, .SplitterDistance = 360}
        split.Panel1.Controls.Add(entries) : split.Panel2.Controls.Add(details)
        frame.Controls.Add(split, 0, 1)
        Dim settings As New FlowLayoutPanel With {.AutoSize = True, .Dock = DockStyle.Fill}
        settings.Controls.Add(New Label With {.Text = "Rating / Mp", .AutoSize = True}) : settings.Controls.Add(rating)
        settings.Controls.Add(New Label With {.Text = "Quantity / packs", .AutoSize = True}) : settings.Controls.Add(count)
        settings.Controls.Add(variantBox) : settings.Controls.Add(active) : frame.Controls.Add(settings, 0, 2)
        Dim actions As New FlowLayoutPanel With {.AutoSize = True, .Dock = DockStyle.Fill}
        actions.Controls.Add(add)
        Dim closeButton As New Button With {.Text = "Close", .AutoSize = True, .DialogResult = DialogResult.Cancel}
        actions.Controls.Add(closeButton) : frame.Controls.Add(actions, 0, 3)
        CancelButton = closeButton
        AddHandler add.Click, Sub(sender, e) DialogResult = DialogResult.OK
        AddHandler search.TextChanged, Sub(sender, e) Filter()
        AddHandler entries.SelectedIndexChanged, Sub(sender, e) ConfigureSelection()
        AddHandler rating.ValueChanged, Sub(sender, e)
            If Not adjusting Then ShowQuote()
        End Sub
        Filter()
    End Sub
    Private Sub Filter()
        Dim query = search.Text.Trim()
        entries.DataSource = EquipmentCatalog.Rules.Where(Function(item) (item.Name & " " & item.Category).Contains(query, StringComparison.OrdinalIgnoreCase)).
            OrderBy(Function(item) item.Category).ThenBy(Function(item) item.Name).ToArray()
        ConfigureSelection()
    End Sub
    Private Sub ConfigureSelection()
        Dim rule = TryCast(entries.SelectedItem, EquipmentRule)
        If rule Is Nothing Then
            add.Enabled = False : details.Text = "No matching entries." : Return
        End If
        adjusting = True
        Try
            rating.Minimum = 1
            rating.Maximum = Math.Max(rule.MaximumRating, rule.MinimumRating)
            rating.Value = Math.Min(Math.Max(rating.Value, rule.MinimumRating), rating.Maximum)
            rating.Minimum = rule.MinimumRating
            rating.Enabled = rule.ParameterLabel IsNot Nothing
            active.Enabled = Not rule.ReferenceOnly
        Finally
            adjusting = False
        End Try
        ShowQuote()
    End Sub
    Private Sub ShowQuote()
        Dim rule = TryCast(entries.SelectedItem, EquipmentRule)
        add.Enabled = rule IsNot Nothing AndAlso Not rule.ReferenceOnly
        If rule Is Nothing Then Return
        Dim quote = EquipmentCatalog.Quote(rule.Id, CInt(rating.Value))
        Dim lines As New List(Of String) From {rule.Name, rule.Category, $"Rigger 3 Revised p. {rule.SourcePage}",
            $"Unit: {rule.UnitLabel}", "Weight: " & If(quote.UnitWeightKg.HasValue, $"{quote.UnitWeightKg:0.###} kg", "— (not listed)"),
            "List price: " & If(quote.ListCostNuyen.HasValue, $"¥{quote.ListCostNuyen:N2}", "Not listed"),
            "Street Index: " & If(quote.StreetIndex?.ToString(CultureInfo.CurrentCulture), "— (GM assigned)"),
            "Street price: " & If(quote.StreetCostNuyen.HasValue, $"¥{quote.StreetCostNuyen:N2}", "Pending GM review"),
            "Availability: " & quote.Availability, "Legality: " & rule.Legality}
        If quote.MemoryMp.HasValue Then lines.Add($"Program size: {quote.MemoryMp:0.##} Mp")
        If rule.Specifications IsNot Nothing Then
            For Each spec In rule.Specifications
                lines.Add(spec.Key & ": " & spec.Value)
            Next
        End If
        If rule.Notes IsNot Nothing Then lines.Add(Environment.NewLine & rule.Notes)
        If rule.ReferenceOnly Then lines.Add(Environment.NewLine & "Reference entry; not vehicle payload.")
        details.Text = String.Join(Environment.NewLine, lines)
    End Sub
End Class
