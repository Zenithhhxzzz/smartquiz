using System;
using System.IO;
using System.Text;
using UglyToad.PdfPig;
using DocumentFormat.OpenXml.Packaging;

namespace SmartQuizGenerator
{
    public class DocumentReader
    {
        public static string ReadFile(string path)
        {
            string extension =
                Path.GetExtension(path).ToLower();

            if (extension == ".txt")
                return File.ReadAllText(path);

            if (extension == ".pdf")
            {
                StringBuilder result = new StringBuilder();

                using (var pdf = PdfDocument.Open(path))
                {
                    foreach (var page in pdf.GetPages())
                        result.AppendLine(page.Text);
                }

                return result.ToString();
            }

            if (extension == ".docx")
            {
                using (var doc =
                    WordprocessingDocument.Open(path, false))
                {
                    return doc.MainDocumentPart?
                        .Document.Body?.InnerText ?? "";
                }
            }

            throw new Exception("Unsupported file format.");
        }
    }
}