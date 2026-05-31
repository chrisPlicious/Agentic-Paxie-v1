using System.Text;
using UglyToad.PdfPig;
using Xceed.Words.NET;

namespace NPaxAIChatAssistant.Api.Conversion
{
    #region Converter class
    public class FileConverter : IFileConverter
    {
        public string FromDocxConvertToText(byte[] data)
        {
            using var msWord = new MemoryStream(data);
            using var doc = DocX.Load(msWord);
            return doc.Text;
        }

        public string FromPDFConvertToText(byte[] data)
        {
            using var pdf = new MemoryStream(data); 
            using var reader = PdfDocument.Open(pdf);
            var sBuilder = new StringBuilder();

            foreach (var page in reader.GetPages())
            {
                sBuilder.AppendLine(page.Text);
            }
            return sBuilder.ToString();
        }
    }
    #endregion
}
