namespace PokemonShortLink.Services.Commons.Options
{
    public class AppSettings
    {
        public const string SectionName = "AppSettings";
        public int ResourceExpirationHours { get; set; } = 24;
    }
}
