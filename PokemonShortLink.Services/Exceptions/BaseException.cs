namespace PokemonShortLink.Services.Exceptions
{
    public abstract class BaseException : Exception
    {
        public int StatusCode { get; }
        public string Title { get; }

        protected BaseException(string message, int statusCode, string title) : base(message)
        {
            StatusCode = statusCode;
            Title = title;
        }
    }
}
