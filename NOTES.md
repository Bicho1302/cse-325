# W01 Assignment Notes

## Part 1: Pizza API Evidence

Additional pizza record added:
- Hawaiian

CRUD request examples tested:

GET /pizza
- Status Code: 200 OK

POST /pizza
- Status Code: 201 Created

PUT /pizza/1
- Status Code: 204 No Content

DELETE /pizza/2
- Status Code: 204 No Content

## Part 2: Sales Summary Function

```csharp
static void GenerateSalesSummary(string salesFilesDirectory, string reportFilePath)
{
    StringBuilder report = new StringBuilder();

    report.AppendLine("Sales Summary");
    report.AppendLine("----------------------------");

    decimal totalSales = 0;

    Dictionary<string, decimal> fileTotals = new Dictionary<string, decimal>();

    foreach (string file in Directory.GetFiles(salesFilesDirectory, "*.txt"))
    {
        string content = File.ReadAllText(file);

        decimal saleAmount = decimal.Parse(content);

        fileTotals[Path.GetFileName(file)] = saleAmount;

        totalSales += saleAmount;
    }

    report.AppendLine($" Total Sales: {totalSales:C}");
    report.AppendLine();
    report.AppendLine(" Details:");

    foreach (var item in fileTotals)
    {
        report.AppendLine($"  {item.Key}: {item.Value:C}");
    }

    File.WriteAllText(reportFilePath, report.ToString());
}