namespace Learn.Services;

using Markdig;

public class MarkdownService
{
    private readonly MarkdownPipeline _pipeline;

    public MarkdownService()
    {
        _pipeline = new MarkdownPipelineBuilder()
            .UseAdvancedExtensions()
            .UsePipeTables()
            .UseAutoIdentifiers()
            .Build();
    }

    public string ToHtml(string markdown)
    {
        var body = Markdown.ToHtml(markdown ?? "", _pipeline);
        return $$"""
                 <!doctype html>O
                 <html>
                   <head>
                     <meta charset="utf-8"/>
                     <style>
                       body \{\{ font-family: 'Segoe UI', Arial, sans-serif; padding: 20px; \}\}
                       h1,h2,h3 \{\{ color: #333; \}\}
                       pre \{\{ background:#f6f8fa; padding:8px; border-radius:4px; \}\}
                       table \{\{ border-collapse: collapse; \}\}
                       table, th, td \{\{ border:1px solid #ddd; padding:6px; \}\}
                     </style>
                   </head>
                   <body>\{\{\{body\}\}\}</body>
                 </html>
                 """;
    }
}
