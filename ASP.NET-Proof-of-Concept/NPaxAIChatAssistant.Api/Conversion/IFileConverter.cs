namespace NPaxAIChatAssistant.Api.Conversion
{
    public interface IFileConverter
    {
        public string FromPDFConvertToText(byte[] data);
        public string FromDocxConvertToText(byte[] data);
    }
}
