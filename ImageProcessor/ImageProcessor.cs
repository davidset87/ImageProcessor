public class ImageProcessor
{
    public void ProcessImage(IImage image, string filename)
    {
        Console.WriteLine($"\n--- Processing {image.GetType().Name} ---");
        image.Load(filename);
        image.Display();
    }
}