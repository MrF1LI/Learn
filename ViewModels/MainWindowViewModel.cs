using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Learn.Services;

namespace Learn.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly MarkdownService _mdService;
    private readonly PdfExportService _pdfService;

    public MainWindowViewModel(MarkdownService mdService, PdfExportService pdfService)
    {
        _mdService = mdService;
        _pdfService = pdfService;
        MarkdownText = "# New Report\n\n";
    }
    
    [ObservableProperty] private string _markdownText = string.Empty;
    [ObservableProperty] private string _vulnTitle = string.Empty;
    [ObservableProperty] private string _cvss = string.Empty;
    [ObservableProperty] private string _impact = string.Empty;
    [ObservableProperty] private string _remediation = string.Empty;
    [ObservableProperty] private string _statusMessage = string.Empty;

    [RelayCommand]
    public void New()
    {
        MarkdownText = "# New Report\n\n";
        StatusMessage = "New report created";
    }

    [RelayCommand]
    public void InsertTitle()
    {
        if (!string.IsNullOrWhiteSpace(VulnTitle))
        {
            MarkdownText += $"\n## {VulnTitle}\n\n";
            StatusMessage = "Title inserted";
        }
    }

    [RelayCommand]
    public void InsertVulnTemplate()
    {
        var template = $"### {VulnTitle}\n\n" +
                       $"**CVSS:** {Cvss}\n\n" +
                       $"**Description:**\n{(string.IsNullOrWhiteSpace(MarkdownText) ? "" : "\n")}{Impact}\n\n" +
                       $"**Remediation:**\n{Remediation}\n\n";
        MarkdownText += template;
        StatusMessage = "Vulnerability template inserted";
    }

    [RelayCommand]
    public async Task ExportPdfAsync()
    {
        StatusMessage = "Exporting PDF...";
        try
        {
            // convert markdown -> HTML (for PuppeteerSharp)
            var html = _mdService.ToHtml(MarkdownText);
            var path = await _pdfService.ExportHtmlToPdfAsync(html);
            StatusMessage = $"PDF exported: {path}";
        }
        catch (System.Exception ex)
        {
            StatusMessage = "Export failed: " + ex.Message;
        }
    }
}