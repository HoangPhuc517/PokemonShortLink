namespace PokemonShortLink.Services.Interfaces
{
    public interface IPokemonService
    {
        Task<CreatePokemonResponse> CreateAsync(CreatePokemonRequest request, OwnerContext owner, string baseUrl);
        
        Task<ShortLinkResponse?> GetByShortCodeAsync(string shortCode);
        
        Task<BasePaginatedList<ResourceListResponse>> ListResourcesAsync(ResourceListRequest param, string baseUrl);
    }
}
