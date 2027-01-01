using System.Text.Encodings.Web;

public interface IEmailTemplateService
{
    Task<string> RenderAsync(
        string templateName,
        string subject,
        Dictionary<string, string> values
    );
}

public class EmailTemplateService : IEmailTemplateService
{
    private readonly string _templatePath;

    public EmailTemplateService(IWebHostEnvironment environment)
    {
        _templatePath = Path.Combine(
            environment.ContentRootPath,
            "Templates",
            "Email"
        );
    }

    public async Task<string> RenderAsync(
        string templateName,
        string subject,
        Dictionary<string, string> values)
    {
        var layout = await File.ReadAllTextAsync(
            Path.Combine(_templatePath, "Base.html")
        );

        var content = await File.ReadAllTextAsync(
            Path.Combine(_templatePath, $"{templateName}.html")
        );

        foreach (var value in values)
        {
            content = content.Replace(
                $"{{{{{value.Key}}}}}",
                HtmlEncoder.Default.Encode(value.Value)
            );
        }

        return layout
            .Replace("{{Subject}}", HtmlEncoder.Default.Encode(subject))
            .Replace("{{Year}}", DateTime.UtcNow.Year.ToString())
            .Replace("{{Content}}", content);
    }
}