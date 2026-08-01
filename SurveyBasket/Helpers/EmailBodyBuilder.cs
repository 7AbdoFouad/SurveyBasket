namespace SurveyBasket.Helpers;

public static class EmailBodyBuilder
{
    public static string GenerateEmailBody(string template, Dictionary<string, string> templateModel)
    {
        var templatePath = $"{Directory.GetCurrentDirectory()}/Templates/{template}.html";
        var streamReader = new StreamReader(templatePath);
        var body = streamReader.ReadToEnd();
        streamReader.Close();

        foreach (var item in templateModel)
            body = body.Replace(item.Key, item.Value);

        return body;
    }
}

/*
أفضل وأكثر أمانًا Path.Combine استخدام 
StreamReader أبسط وأسرع من File.ReadAllText
إضافة التحقق من وجود الملف
تجاهل حالة الأحرف (اختياري


 public static string GenerateEmailBody(string templateName, Dictionary<string, string> placeholders)
{
    var templatePath = Path.Combine(Directory.GetCurrentDirectory(), "Templates", $"{templateName}.html");

    if (!File.Exists(templatePath))
        throw new FileNotFoundException($"Template not found: {templatePath}");

    var body = File.ReadAllText(templatePath);

    foreach (var item in placeholders)
    {
        body = body.Replace(item.Key, item.Value, StringComparison.OrdinalIgnoreCase);
    }

    return body;
}
 */