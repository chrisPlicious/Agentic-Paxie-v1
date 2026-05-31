namespace NPaxAIChatAssistant.Api.EFModels
{
    public class Key
    {
        public int Id { get; set; }
        public string PublicKey { get; set; } = string.Empty;
        public string PrivateKey { get; set; } = string.Empty;
        public DateOnly LastUpdated { get; set; }
    }
}
