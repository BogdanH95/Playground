using Library.API.Models;
using Microsoft.AspNetCore.Mvc.TagHelpers.Cache;

namespace Library.API.Services;

public interface IBookService
{
    public Task<bool> CreateAsync(Book book, CancellationToken ct = default);
    public Task<Book?> GetByIsbnAsync(string isbn, CancellationToken ct = default);
    public Task<IEnumerable<Book>> GetAllAsync(CancellationToken ct = default);
    public Task<IEnumerable<Book>> SearchByTitleAsync(string searchTerm, CancellationToken ct = default);
    public Task<bool> UpdateAsync(Book book, CancellationToken ct = default);
    public Task<bool> DeleteAsync(string isbn, CancellationToken ct = default);
}