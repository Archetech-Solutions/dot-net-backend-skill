using Syncfusion.DocIO.DLS;
using Syncfusion.DocIORenderer;
using Syncfusion.OCRProcessor;
using Syncfusion.Pdf;
using Syncfusion.Pdf.Graphics;
using Syncfusion.Pdf.Parsing;
using Syncfusion.Presentation;
using Syncfusion.PresentationToPdfConverter;
using Syncfusion.XlsIO;
using Syncfusion.XlsIORenderer;
using System.Drawing;

namespace __SOLUTION__.SharedKernel.Helpers;

public class ToPDFConverter
{
    private static readonly byte[] BMP = { 66, 77 };
    private static readonly byte[] DOC = { 208, 207, 17, 224, 161, 177, 26, 225 };
    private static readonly byte[] EXE_DLL = { 77, 90 };
    private static readonly byte[] GIF = { 71, 73, 70, 56 };
    private static readonly byte[] ICO = { 0, 0, 1, 0 };
    private static readonly byte[] JPG = { 255, 216, 255 };
    private static readonly byte[] MP3 = { 255, 251, 48 };
    private static readonly byte[] OGG = { 79, 103, 103, 83, 0, 2, 0, 0, 0, 0, 0, 0, 0, 0 };
    private static readonly byte[] PDF = { 37, 80, 68, 70, 45, 49, 46 };
    private static readonly byte[] PNG = { 137, 80, 78, 71, 13, 10, 26, 10, 0, 0, 0, 13, 73, 72, 68, 82 };
    private static readonly byte[] RAR = { 82, 97, 114, 33, 26, 7, 0 };
    private static readonly byte[] SWF = { 70, 87, 83 };
    private static readonly byte[] TIFF = { 73, 73, 42, 0 };
    private static readonly byte[] TORRENT = { 100, 56, 58, 97, 110, 110, 111, 117, 110, 99, 101 };
    private static readonly byte[] TTF = { 0, 1, 0, 0, 0 };
    private static readonly byte[] WAV_AVI = { 82, 73, 70, 70 };
    private static readonly byte[] WMV_WMA = { 48, 38, 178, 117, 142, 102, 207, 17, 166, 217, 0, 170, 0, 98, 206, 108 };
    private static readonly byte[] ZIP_DOCX = { 80, 75, 3, 4 };
    public static byte[] WordToPdf(byte[] content)
    {
        WordDocument wordDocument = new WordDocument(new MemoryStream(content), Syncfusion.DocIO.FormatType.Automatic);
        DocIORenderer render = new DocIORenderer();
        render.Settings.ChartRenderingOptions.ImageFormat = Syncfusion.OfficeChart.ExportImageFormat.Jpeg;
        PdfDocument pdfDocument = render.ConvertToPDF(wordDocument);
        render.Dispose();
        wordDocument.Dispose();
        MemoryStream outputStream = new MemoryStream();
        pdfDocument.Save(outputStream);
        pdfDocument.Close();

        return outputStream.ToArray();
    }

    public static byte[] ExcelToPdf(byte[] content)
    {
        MemoryStream outputStream = new MemoryStream();

        using (ExcelEngine excelEngine = new ExcelEngine())
        {
            IApplication application = excelEngine.Excel;
            IWorkbook workbook = application.Workbooks.Open(new MemoryStream(content));
            XlsIORenderer renderer = new XlsIORenderer();
            XlsIORendererSettings sett = new XlsIORendererSettings();
            sett.LayoutOptions = LayoutOptions.FitAllColumnsOnOnePage;
            sett.ExportQualityImage = true;
            sett.IsConvertBlankSheet = false;
            PdfDocument pdfDocument = renderer.ConvertToPDF(workbook, sett);

            pdfDocument.Save(outputStream);
            pdfDocument.Close();
            workbook.Close();
        }

        return outputStream.ToArray();
    }

    public static byte[] PowerpointToPdf(byte[] content)
    {
        MemoryStream outputStream = new MemoryStream();

        //Opens a PowerPoint Presentation
        IPresentation pptxDoc = Presentation.Open(new MemoryStream(content));

        //Converts the PowerPoint Presentation into PDF document
        PdfDocument pdfDocument = PresentationToPdfConverter.Convert(pptxDoc);

        //Saves the PDF document
        pdfDocument.Save(outputStream);

        //Closes the PDF document
        pdfDocument.Close(true);

        //Closes the Presentation
        pptxDoc.Close();

        return outputStream.ToArray();
    }

    public static byte[] ImageToPdf(byte[] content)
    {
        MemoryStream outputStream = new MemoryStream();

        PdfDocument doc = new PdfDocument();
        PdfPage page = doc.Pages.Add();
        Syncfusion.Drawing.SizeF pageSize = page.GetClientSize();
        PdfGraphics graphics = page.Graphics;
        PdfBitmap image = new PdfBitmap(new MemoryStream(content));
        if (pageSize.Width < image.Width || pageSize.Height < image.Height)
        {
            graphics.DrawImage(image, new Syncfusion.Drawing.RectangleF(0, 0, pageSize.Width, pageSize.Height));
        }
        else
        {
            graphics.DrawImage(image, new Syncfusion.Drawing.RectangleF(0, 0, image.Width, image.Height));
        }

        doc.Save(outputStream);
        doc.Close();

        return outputStream.ToArray();
    }

    public static byte[] TiffToPdf(byte[] content)
    {
        PdfDocument document = new PdfDocument();
        //Load the multi frame TIFF image from the disk 
        MemoryStream imageStream = new MemoryStream(content);
        PdfTiffImage tiffImage = new PdfTiffImage(imageStream);
        //Get the frame count 
        int frameCount = tiffImage.FrameCount;
        //Access each frame and draw into the page 
        for (int i = 0; i < frameCount; i++)
        {
            //Add a section to the PDF document 
            PdfSection section = document.Sections.Add();
            //Set page margins 
            section.PageSettings.Margins.All = 0;
            tiffImage.ActiveFrame = i;
            //Create a PDF unit converter instance 
            PdfUnitConverter converter = new PdfUnitConverter();
            //Convert to point 
            Syncfusion.Drawing.SizeF size = converter.ConvertFromPixels(tiffImage.PhysicalDimension, PdfGraphicsUnit.Point);
            //Set page orientation 
            section.PageSettings.Orientation = (size.Width > size.Height) ? PdfPageOrientation.Landscape : PdfPageOrientation.Portrait;
            //Set page size 
            section.PageSettings.Size = size;
            //Add a page to the section 
            PdfPage page = section.Pages.Add();
            //Draw TIFF image into the PDF page 
            page.Graphics.DrawImage(tiffImage, Syncfusion.Drawing.PointF.Empty, size);
        }
        //Creating the stream object 
        using (var docStream = new MemoryStream())
        {
            //Save and close the PDF document  
            document.Save(docStream);
            document.Close(true);

            return docStream.ToArray();
        }
    }

    public static string WordToText(byte[] content)
    {
        //Loads a template document
        WordDocument document = new WordDocument(new MemoryStream(content), Syncfusion.DocIO.FormatType.Automatic);
        //Gets the document text
        string text = document.GetText();
        //Dispose the document instance 
        document.Close();

        return text;
    }

    public static string PDFToString(byte[] content)
    {
        PdfLoadedDocument loadedDocument = new PdfLoadedDocument(content);

        // Loading page collections
        PdfLoadedPageCollection loadedPages = loadedDocument.Pages;

        string extractedText = string.Empty;

        // Extract text from existing PDF document pages
        foreach (PdfLoadedPage loadedPage in loadedPages)
        {
            extractedText += loadedPage.ExtractText();
        }

        return extractedText;

    }

    public static string PDFToStringOCR(byte[] content)
    {
        string _folderPath = Path.Combine(Directory.GetCurrentDirectory(), @"wwwroot\ocrbinaries\Tesseractbinaries\Windows\");

        //Initialize OCR processor
        OCRProcessor processor = new OCRProcessor(_folderPath);

        //Load a PDF document

        PdfLoadedDocument lDoc = new PdfLoadedDocument(content);

        //Set OCR language to process

        processor.Settings.Language = Languages.English;

        OCRLayoutResult hocrBounds;

        string _folderPathTess = Path.Combine(Directory.GetCurrentDirectory(), @"wwwroot\ocrbinaries\tessdata\");

        processor.PerformOCR(lDoc, @_folderPathTess, out hocrBounds);

        string extractedText = string.Empty;

        foreach (Page pages in hocrBounds.Pages)
        {
            foreach (Line line in pages.Lines)
            {
                foreach (var word in line.Words)
                    extractedText += word.Text + " ";

                extractedText += "\n";
            }
        }

        lDoc.Close(true);

        processor.Dispose();

        return extractedText;
    }

    public static string ImagetoStringOCR(byte[] content)
    {
        string _folderPath = Path.Combine(Directory.GetCurrentDirectory(), @"wwwroot\ocrbinaries\Tesseractbinaries\Windows\");

        using (OCRProcessor processor = new OCRProcessor(_folderPath))
        {
            //loading the input image

            MemoryStream stream = new MemoryStream(content);

            Bitmap image = new Bitmap(stream);

            //Set OCR language to process
            processor.Settings.Language = Languages.English;

            string _folderPathTess = Path.Combine(Directory.GetCurrentDirectory(), @"wwwroot\ocrbinaries\tessdata\");

            //Process OCR by providing the bitmap image, data dictionary, and language
            string ocrText = processor.PerformOCR(image, @_folderPathTess);

            return ocrText;

        }
    }

    public static string GetMimeType(byte[] file, string fileName)
    {

        string mime = "application/octet-stream"; //DEFAULT UNKNOWN MIME TYPE

        //Ensure that the filename isn't empty or null
        if (string.IsNullOrWhiteSpace(fileName))
        {
            return mime;
        }

        //Get the file extension
        string extension = Path.GetExtension(fileName) == null
                               ? string.Empty
                               : Path.GetExtension(fileName).ToUpper();

        //Get the MIME Type
        if (file.Take(2).SequenceEqual(BMP))
        {
            mime = "image/bmp";
        }
        else if (file.Take(8).SequenceEqual(DOC))
        {
            mime = "application/msword";
        }
        else if (file.Take(2).SequenceEqual(EXE_DLL))
        {
            mime = "application/x-msdownload"; //both use same mime type
        }
        else if (file.Take(4).SequenceEqual(GIF))
        {
            mime = "image/gif";
        }
        else if (file.Take(4).SequenceEqual(ICO))
        {
            mime = "image/x-icon";
        }
        else if (file.Take(3).SequenceEqual(JPG))
        {
            mime = "image/jpeg";
        }
        else if (file.Take(3).SequenceEqual(MP3))
        {
            mime = "audio/mpeg";
        }
        else if (file.Take(14).SequenceEqual(OGG))
        {
            if (extension == ".OGX")
            {
                mime = "application/ogg";
            }
            else if (extension == ".OGA")
            {
                mime = "audio/ogg";
            }
            else
            {
                mime = "video/ogg";
            }
        }
        else if (file.Take(7).SequenceEqual(PDF))
        {
            mime = "application/pdf";
        }
        else if (file.Take(16).SequenceEqual(PNG))
        {
            mime = "image/png";
        }
        else if (file.Take(7).SequenceEqual(RAR))
        {
            mime = "application/x-rar-compressed";
        }
        else if (file.Take(3).SequenceEqual(SWF))
        {
            mime = "application/x-shockwave-flash";
        }
        else if (file.Take(4).SequenceEqual(TIFF))
        {
            mime = "image/tiff";
        }
        else if (file.Take(11).SequenceEqual(TORRENT))
        {
            mime = "application/x-bittorrent";
        }
        else if (file.Take(5).SequenceEqual(TTF))
        {
            mime = "application/x-font-ttf";
        }
        else if (file.Take(4).SequenceEqual(WAV_AVI))
        {
            mime = extension == ".AVI" ? "video/x-msvideo" : "audio/x-wav";
        }
        else if (file.Take(16).SequenceEqual(WMV_WMA))
        {
            mime = extension == ".WMA" ? "audio/x-ms-wma" : "video/x-ms-wmv";
        }
        else if (file.Take(4).SequenceEqual(ZIP_DOCX))
        {
            mime = extension == ".DOCX" ? "application/vnd.openxmlformats-officedocument.wordprocessingml.document" : "application/x-zip-compressed";
        }

        return mime;
    }
}