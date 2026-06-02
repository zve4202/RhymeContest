using GTranslate.Translators;
public static class YandexTranslatorExtention
{
    private static readonly YandexTranslator _translator = new();
    public static async Task<string> TranslateAsync(this string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return text;

        var result = await _translator.TranslateAsync(text, "ru");
        return result.Translation;
    }
}