using __SOLUTION__.Utilities.Result;
using Syncfusion.DocIO;
using Syncfusion.DocIO.DLS;

namespace __SOLUTION__.SharedKernel.Helpers;

public static class WordDocumentManipulator
{

    public static async Task<Result<byte[]>> ReplaceWordTemplate(string wordDocumentPath, string[] fieldNames, string[] fieldValues)
    {

        using var msStream = new MemoryStream(await System.IO.File.ReadAllBytesAsync(wordDocumentPath));

        using var document = new WordDocument(msStream, FormatType.Docx);

        //Performs the mail merge
        document.MailMerge.Execute(fieldNames, fieldValues);
        //Saves the Word document to MemoryStream
        using var stream = new MemoryStream();
        document.Save(stream, FormatType.Docx);
        //Closes the Word document
        document.Close();
        stream.Position = 0;
        var byteArray = stream.ToArray();

        return byteArray;

    }

    public static async Task<Result<byte[]>> ReplaceWordAndConvertToPdf(string wordDocumentPath, string[] fieldNames, string[] fieldValues)
    {
        var convertedBytes = await ReplaceWordTemplate(wordDocumentPath,
            fieldNames, fieldValues);

        if (!convertedBytes.IsSuccess)
        {
            return convertedBytes.Errors;
        }
        var pdfBytes = ToPDFConverter.WordToPdf(convertedBytes.Value);

        return pdfBytes;
    }

    public static async Task<Result<byte[]>> ReplaceWordAndSaveToPdf(string wordDocumentPath, string[] fieldNames, string[] fieldValues, string pdfPath)
    {
        var pdfContent = await ReplaceWordAndConvertToPdf(wordDocumentPath, fieldNames, fieldValues);

        if (!pdfContent.IsSuccess)
            return pdfContent.Errors;


        // Save File Bytes and Content
        await SaveFileAsync(pdfPath, pdfContent.Value);

        return pdfContent.Value;
    }

    public static void SaveFile(string filePath, byte[] fileContent)
    {   // What to do if it exists

        using var fileStream = new System.IO.FileStream(filePath, FileMode.Create, System.IO.FileAccess.Write);
        fileStream.Write(fileContent, 0, fileContent.Length);

    }

    public static async Task SaveFileAsync(string filePath, byte[] fileContent)
    {

        await using var fileStream = new System.IO.FileStream(filePath, FileMode.Create, System.IO.FileAccess.Write);
        await fileStream.WriteAsync(fileContent, 0, fileContent.Length);

    }
}