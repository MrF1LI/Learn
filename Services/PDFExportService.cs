
using PuppeteerSharp.Media;
using PuppeteerSharp;
using System.IO;
using System.Threading.Tasks;

namespace Learn.Services;
public class PdfExportService
{
    private readonly string _outputDir = Path.Combine(
        System.Environment.GetFolderPath(System.Environment.SpecialFolder.MyDocuments),
        "PentestReports");

    public PdfExportService()
    {
        Directory.CreateDirectory(_outputDir);
    }

    public async Task<string> ExportHtmlToPdfAsync(string html)
    {
        // Use the modern BrowserFetcher API
        var fetcher = new BrowserFetcher();
        await fetcher.DownloadAsync(); // downloads the latest Chromium revision

        var launchOptions = new LaunchOptions
        {
            Headless = true,
            Args = new[] { "--no-sandbox", "--disable-setuid-sandbox" }
        };

        using var browser = await Puppeteer.LaunchAsync(launchOptions);
        using var page = await browser.NewPageAsync();
        await page.SetContentAsync(html);

        var fileName = Path.Combine(_outputDir, $"report_{System.DateTime.Now:yyyyMMdd_HHmmss}.pdf");
        await page.PdfAsync(fileName, new PdfOptions
        {
            Format = PaperFormat.A4,
            PrintBackground = true,
            MarginOptions = new MarginOptions
            {
                Top = "20px",
                Bottom = "20px",
                Left = "20px",
                Right = "20px"
            }
        });

        return fileName;
    }
}
