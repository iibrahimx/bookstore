using BookStore.Api.Models.Publishers;

namespace BookStore.Api.Services.Publishers;

public interface IPublisherService
{
    Task<List<Publisher>> GetAllAsync();
    Task<Publisher?> GetByIdAsync(Guid id);
    Task<Publisher> AddAsync(Publisher publisher);
    Task<Publisher?> UpdateAsync(Guid id, UpdatePublisherField field);
    Task<bool> DeleteAsync(Guid id);
}
