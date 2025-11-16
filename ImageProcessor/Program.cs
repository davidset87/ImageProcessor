
var imageProcessor = new ImageProcessor();

Console.WriteLine("=== IMAGE PROCESSING SYSTEM ===");


var jpegImage = new JpegImage();
imageProcessor.ProcessImage(jpegImage, "photo.jpg");
 
var pngImage = new PngImage();
imageProcessor.ProcessImage(pngImage, "diagram.png");

var gifHandler = new GifHandler();
var gifAdapter = new GifImageAdapter(gifHandler);
imageProcessor.ProcessImage(gifAdapter, "animation.gif");

Console.WriteLine("\n=== ALL IMAGES PROCESSED SUCCESSFULLY ===");
Console.WriteLine("Press any key to exit...");
Console.ReadKey();