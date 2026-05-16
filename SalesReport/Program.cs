using System.Text;

string salesDirectory = "SalesData";
string reportFile = "sales-summary.txt";

Directory.CreateDirectory(salesDirectory);

// Sample sales files
File.WriteAllText(Path.Combine(salesDirectory, "store1.txt"), "1500.50");
File.WriteAllText(Path.Combine(salesDirectory, "store2.txt"), "2750.75");
File.WriteAllText(Path.Combine(salesDirectory, "store3.txt"), "3200.25");

GenerateSalesSummary(salesDirectory, reportFile);

Console.WriteLine("Sales summary report created.");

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