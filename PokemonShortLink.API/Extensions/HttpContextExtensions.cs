namespace PokemonShortLink.API.Extensions
{
    public static class HttpContextExtensions
    {
        private const string OwnerContextKey = "OwnerContext";
        public static OwnerContext GetOwnerContext(this HttpContext context)
        {
            return (OwnerContext)context.Items[OwnerContextKey]!;
        }
        public static void SetOwnerContext(this HttpContext context, OwnerContext ownerContext)
        {
            context.Items[OwnerContextKey] = ownerContext;
        }
    }
}
