Imports System.Net
Imports System.Text
Imports System.Text.Json

Public NotInheritable Class PublishedVehicle
    Public Property Id As String
    Public Property Name As String
    Public Property SourcePage As Integer
    Public Property ChassisId As String
    Public Property Category As String
    Public Property IsDrone As Boolean
    Public Property Ratings As Dictionary(Of String, String)
    Public Property Features As String
    Public Property MaximumDepth As Integer?
End Class

Public Module PublishedVehicleCatalog
    Private ReadOnly entries As IReadOnlyList(Of PublishedVehicle) = Load()
    Public ReadOnly Property Vehicles As IReadOnlyList(Of PublishedVehicle)
        Get
            Return entries
        End Get
    End Property
    Private Function Load() As IReadOnlyList(Of PublishedVehicle)
        Using data = GetType(PublishedVehicle).Assembly.GetManifestResourceStream("TheShop.Design.PublishedVehicles.json")
            Return Array.AsReadOnly(JsonSerializer.Deserialize(Of PublishedVehicle())(data))
        End Using
    End Function
    Public Function Find(id As String) As PublishedVehicle
        Dim result = entries.SingleOrDefault(Function(item) String.Equals(item.Id, id, StringComparison.OrdinalIgnoreCase))
        If result Is Nothing Then Throw New ArgumentException($"Unknown published vehicle '{id}'.")
        Return result
    End Function
    Public Function Search(query As String) As IReadOnlyList(Of PublishedVehicle)
        query = If(query, "").Trim()
        Return entries.Where(Function(item) (item.Name & " " & item.Category & " " & item.ChassisId.Replace("-", " ")).Contains(query, StringComparison.OrdinalIgnoreCase)).
            OrderBy(Function(item) item.Name).ToArray()
    End Function
    Public Function Render(vehicle As PublishedVehicle) As String
        If vehicle Is Nothing Then Throw New ArgumentNullException(NameOf(vehicle))
        Dim page As New StringBuilder("<!doctype html><html lang='en'><head><meta charset='utf-8'><meta name='viewport' content='width=device-width, initial-scale=1'><title>")
        page.Append(WebUtility.HtmlEncode(vehicle.Name)).Append(" — The Shop 2.0</title><style>body{font:15px/1.5 system-ui,sans-serif;max-width:900px;margin:32px auto;padding:20px;color:#17202b}table{width:100%;border-collapse:collapse}td{padding:7px;border-bottom:1px solid #ddd}td:first-child{width:40%;font-weight:600}h1{margin-bottom:0}@media print{body{margin:0}tr{break-inside:avoid}}</style></head><body><h1>")
        page.Append(WebUtility.HtmlEncode(vehicle.Name)).Append("</h1><p>Rigger 3 Revised p. ").Append(vehicle.SourcePage).
            Append(" · Published vehicle · ").Append(WebUtility.HtmlEncode(vehicle.Category)).Append("</p><table>")
        For Each rating In vehicle.Ratings
            page.Append("<tr><td>").Append(WebUtility.HtmlEncode(rating.Key)).Append("</td><td>").Append(WebUtility.HtmlEncode(rating.Value)).Append("</td></tr>")
        Next
        If vehicle.MaximumDepth.HasValue Then page.Append("<tr><td>Maximum depth</td><td>").Append(vehicle.MaximumDepth).Append(" m</td></tr>")
        page.Append("</table>")
        If Not String.IsNullOrWhiteSpace(vehicle.Features) Then page.Append("<h2>Factory features and source notes</h2><p>").Append(WebUtility.HtmlEncode(vehicle.Features)).Append("</p>")
        page.Append("<p>Paired ratings, parentheses, People Space and printed dashes are retained. A dash is not a zero price or unrestricted Availability. Factory features are included in the listed vehicle. These published ratings are distinct from a new chassis design.</p><p>The Shop 2.0 · Updated by NightLife · Original by James Ojaste</p></body></html>")
        Return page.ToString()
    End Function
End Module
