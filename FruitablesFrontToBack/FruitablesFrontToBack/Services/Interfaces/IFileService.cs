namespace FruitablesFrontToBack.Services.Interfaces
{
    public interface IFileService
    {
       Task<string>  ReadFile(string path);
    }
}
