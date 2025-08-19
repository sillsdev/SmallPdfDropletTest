// See https://aka.ms/new-console-template for more information
using PdfDroplet.LayoutMethods;
using PdfSharp.Drawing;

Console.WriteLine("SmallPdfDropletTest: Using PdfDroplet functionality");

string inputPath = "moon_and_cap_pages.pdf"; // You must provide this file in the working directory
string outputPath = "sample-output.pdf";

if (!File.Exists(inputPath))
{
    Console.WriteLine($"Input PDF '{inputPath}' not found. Please provide a sample PDF.");
    return;
}

using var inputPdf = XPdfForm.FromFile(inputPath);
var layouter = new SideFold4UpBookletLayouter();
PaperTarget paperTarget = new PaperTarget("foo", PdfSharp.PageSize.A4);
layouter.Layout(inputPdf, inputPath, outputPath, paperTarget, rightToLeft: false, showCropMarks: false);

Console.WriteLine($"PDF processed and saved to '{outputPath}' using PdfDroplet SideFold4UpBookletLayouter();.");
