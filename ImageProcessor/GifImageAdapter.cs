public class GifImageAdapter : IImage
{
    private GifHandler _gifHandler;

    public GifImageAdapter(GifHandler gifHandler)
    {
        _gifHandler = gifHandler;
    }

    public void Load(string filename)
    {
        
        _gifHandler.OpenFile(filename);
    }

    public void Display()
    {
       
        _gifHandler.RenderGif();
    }
}