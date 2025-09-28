namespace KvizWebServer.Interfaces
{
    public interface ITokenService
    {
        string GenerateToken(string username);
    }
}