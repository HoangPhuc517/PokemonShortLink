namespace PokemonShortLink.Services.Implementations
{
    public static class ShortCodeGenerator
    {
        private const string Chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
        public static string Generate(int length = 8)
        {
            return new string(Enumerable.Range(0, length)
                .Select(_ => Chars[Random.Shared.Next(Chars.Length)])
                .ToArray());
        }
    }
}
