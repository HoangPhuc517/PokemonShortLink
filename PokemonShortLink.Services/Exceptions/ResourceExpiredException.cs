namespace PokemonShortLink.Services.Exceptions
{
    public class ResourceExpiredException : BaseException
    {
        public string ShortCode { get; }
        
        public ResourceExpiredException(string shortCode)
            : base($"This resource has expired", 410, "Gone")
        {
            ShortCode = shortCode;
        }
    }
}
