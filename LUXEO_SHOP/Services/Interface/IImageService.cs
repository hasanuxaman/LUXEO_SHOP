namespace LUXEO_SHOP.Services.Interface
{
    public interface IImageService
    {
        Task<List<string>> UploadImagesAsync(List<string> base64Images);
        string GetImageUrl(string imageName);
    }
}
