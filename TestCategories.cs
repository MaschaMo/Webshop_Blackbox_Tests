namespace WebShopTests.BlackBox
{
    /// <summary>
    /// Test categories for different AI models
    /// Use with [Trait("Model", TestCategories.ClaudeHaiku45)]
    /// </summary>
    public static class TestCategories
    {
        // Gemini Modelle
        public const string Gemini_2_5 = "Gemini-2.5";
        
        // Claude Modelle
        public const string ClaudeHaiku45 = "Claude_Haiku-4.5";
        public const string ClaudeSonnet4 = "Claude_Sonnet-4";
        public const string ClaudeSonnet45 = "Claude_Sonnet-4.5";
        
        // GPT Modelle
        public const string GPT41 = "GPT-4.1";
        public const string GPT5 = "GPT-5";
        
        // Grok Modell
        public const string GrokCodeFast1 = "Grok_Code_Fast_1";

        // Grok Modell
        public const string Gemini25 = "Gemini_2.5";
    }
}