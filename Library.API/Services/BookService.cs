using Dapper;
using Library.API.Data.Connections;
using Library.API.Models;

namespace Library.API.Services;

public class BookService(IDbConnectionFactory connectionFactory) : IBookService
{
    public async Task<bool> CreateAsync(Book book, CancellationToken ct)
    {
        var existingBook = await GetByIsbnAsync(book.Isbn, ct);
        if (existingBook != null)
        {
            return false;
        }

        using var connection = await connectionFactory.CreateConnectionAsync(ct);

        var result = await connection.ExecuteAsync(
            @"INSERT INTO Books (Isbn, Title, Author, ShortDescription, PageCount, ReleaseDate) 
                VALUES ( @Isbn, @Title, @Author, @ShortDescription, @PageCount, @ReleaseDate )", book);

        return result > 0;
    }

    public async Task<Book?> GetByIsbnAsync(string isbn, CancellationToken ct = default)
    {
        using var connection = await connectionFactory.CreateConnectionAsync(ct);
        return await connection.QuerySingleOrDefaultAsync<Book>("SELECT * FROM Books WHERE Isbn=@Isbn LIMIT 1",
            new { Isbn = isbn });
    }

    public async Task<IEnumerable<Book>> GetAllAsync(CancellationToken ct = default)
    {
        using var connection = await connectionFactory.CreateConnectionAsync(ct);
        return await connection.QueryAsync<Book>(@"SELECT * FROM Books");
    }

    public async Task<IEnumerable<Book>> SearchByTitleAsync(string searchTerm, CancellationToken ct = default)
    {
        using var connection = await connectionFactory.CreateConnectionAsync(ct);
        return await connection.QueryAsync<Book>("SELECT  * FROM Books WHERE Title like '%' || @SearchTerm || '%' ",
            new { SearchTerm = searchTerm });
    }

    public async Task<bool> UpdateAsync(Book book, CancellationToken ct = default)
    {
        var existingBook = await GetByIsbnAsync(book.Isbn, ct);
        if (existingBook == null)
        {
            return false;
        }

        using var connection = await connectionFactory.CreateConnectionAsync(ct);
        var result = await connection.ExecuteAsync(
            @"UPDATE Books SET Title=@Title, Author=@Author, ShortDescription=@ShortDescription,  PageCount=@PageCount, ReleaseDate=@ReleaseDate
                WHERE Isbn=@Isbn", book);
        return result > 0;
    }

    public async Task<bool> DeleteAsync(string isbn, CancellationToken ct = default)
    {
        using var connection =  await connectionFactory.CreateConnectionAsync(ct);
        var result = await connection.ExecuteAsync(@"Delete from Books where Isbn=@Isbn", new { Isbn = isbn });
        return result > 0;
    }
}