using PokemonShortLink.Services.BackgroundServices;
using PokemonShortLink.Services.Extensions;

namespace PokemonShortLink.Services.Implementations
{
    public class PokemonService : IPokemonService
    {
        private readonly AppDbContext _db;
        private readonly JobQueue _queue;
        public PokemonService(AppDbContext db, JobQueue queue)
        {
            _db = db;
            _queue = queue;
        }
        public async Task<CreatePokemonResponse> CreateAsync(CreatePokemonRequest request, OwnerContext owner, string baseUrl)
        {
            
            var normalizedName = request.Name.ToLowerInvariant().Trim();
            
            var existingResource = await _db.PokemonResources
                .FirstOrDefaultAsync(r =>
                                     r.OwnerId == owner.OwnerId &&
                                     r.PokemonName == normalizedName &&
                                     r.ExpiresAt > DateTime.UtcNow);

            if (existingResource != null)
            {
                return CreatePokemonResponse.Existing(
                    existingResource.ShortCode,
                    existingResource.PokemonName,
                    existingResource.ExpiresAt,
                    baseUrl);
            }
            
            var job = new Job
            {
                Id = Guid.NewGuid(),
                PokemonName = normalizedName,
                OwnerId = owner.OwnerId,
                Status = JobStatus.Pending,
                IpAddress = owner.IpAddress,
                UserAgent = owner.UserAgent,
                CreatedAt = DateTime.UtcNow
            };

            _db.Jobs.Add(job);
            await _db.SaveChangesAsync();
            await _queue.EnqueueAsync(job.Id);
            return CreatePokemonResponse.NewJob(job.Id);
        }
        public async Task<ShortLinkResponse?> GetByShortCodeAsync(string shortCode)
        {
            var resource = await _db.PokemonResources
                                    .FirstOrDefaultAsync(r => r.ShortCode == shortCode);
            
            if (resource == null)
                return null;
            
            if (resource.ExpiresAt < DateTime.UtcNow)
                throw new ResourceExpiredException(shortCode);
            
            return new ShortLinkResponse
            {
                Pokemon = new PokemonInfo
                {
                    Name = resource.PokemonName,
                    Image = resource.PokemonImage,
                    Description = resource.Description
                },
                Owner = new OwnerInfo
                {
                    OwnerId = resource.OwnerId
                },
                Metadata = new RequestMetadata
                {
                    IpAddress = resource.IpAddress,
                    UserAgent = resource.UserAgent,
                    CreatedAt = resource.CreatedAt,
                    ExpiresAt = resource.ExpiresAt
                }
            };
        }
        public async Task<BasePaginatedList<ResourceListResponse>> ListResourcesAsync(ResourceListRequest param, string baseUrl)
        {
            var query = _db.PokemonResources.AsQueryable();

            if (!string.IsNullOrWhiteSpace(param.Keyword))
            {
                var lowerKeyword = param.Keyword.ToLower();
                query = query.Where(r => r.PokemonName.ToLower().Contains(lowerKeyword) || 
                                         r.ShortCode.ToLower().Contains(lowerKeyword));
            }

            if (!string.IsNullOrWhiteSpace(param.OwnerId))
            {
                query = query.Where(r => r.OwnerId == param.OwnerId);
            }

            if (param.IsActive.HasValue)
            {
                var now = DateTime.UtcNow;
                if (param.IsActive.Value)
                    query = query.Where(r => r.ExpiresAt > now);
                else
                    query = query.Where(r => r.ExpiresAt <= now);
            }

            query = param.IsDescending 
                ? query.OrderByDescending(r => r.CreatedAt) 
                : query.OrderBy(r => r.CreatedAt);

            var projectedQuery = query.Select(r => new ResourceListResponse
            {
                PokemonName = r.PokemonName,
                ShortCode = r.ShortCode,
                ShortLink = $"{baseUrl}/s/{r.ShortCode}",
                Status = r.ExpiresAt > DateTime.UtcNow ? "Active" : "Expired",
                CreatedAt = r.CreatedAt,
                ExpiresAt = r.ExpiresAt
            });

            return await projectedQuery.ToPagedListAsync(param.PageIndex, param.PageSize);
        }
    }

}
