using System.Threading.Channels;

namespace PokemonShortLink.Services.BackgroundServices
{
    public class JobQueue
    {
        private readonly Channel<Guid> _channel = Channel.CreateUnbounded<Guid>();
        public async Task EnqueueAsync(Guid jobId)
            => await _channel.Writer.WriteAsync(jobId);
        public async Task<Guid> DequeueAsync(CancellationToken ct)
            => await _channel.Reader.ReadAsync(ct);
    }
}
