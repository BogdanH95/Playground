using FluentValidation;
using FluentValidation.Results;
using Library.API.Auth;
using Library.API.Endpoints.Internal;
using Library.API.Models;
using Library.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;

namespace Library.API.Endpoints;

public class LibraryEndpoints : IEndpoints
{
    public static void AddServices( IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton<IBookService, BookService>();
    }

    public static void DefineEndpoints( IEndpointRouteBuilder app)
    {
        app.MapPost("/books", CreateBookHandler)
            .WithName("CreateBook")
            .Accepts<Book>("application/json")
            .Produces<Book>(StatusCodes.Status201Created)
            .Produces<IEnumerable<ValidationFailure>>(StatusCodes.Status400BadRequest)
            .WithTags("Book");
 
        app.MapGet("books", GetBooksHandler)
            .WithName("GetBooks")
            .Produces<IEnumerable<Book>>(StatusCodes.Status200OK)
            .WithTags("Book");

        app.MapGet("books/{isbn}", GetBooksByIsbnHandler).WithName("GetBookByIsbn")
            .Produces<Book>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound)
            .WithTags("Book");


        app.MapPut("/books/{isbn}", UpdateBookHandler).WithName("UpdateBook")
            .Accepts<Book>("application/json")
            .Produces<Book>(StatusCodes.Status200OK)
            .Produces<IEnumerable<ValidationFailure>>(StatusCodes.Status400BadRequest)
            .WithTags("Book");
        

        app.MapDelete("books/{isbn}", DeleteBookHandler).WithName("DeleteBook")
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status404NotFound)
            .WithTags("Book but it's red");
    }


    private static async Task<IResult> DeleteBookHandler(string isbn, IBookService bookService, CancellationToken ct)
    {
        var deleted = await bookService.DeleteAsync(isbn, ct);
        return deleted ? Results.NoContent() : Results.NotFound();
    }

    private static async Task<IResult> UpdateBookHandler(string isbn, Book book, IBookService bookService,
        IValidator<Book> validator,
        CancellationToken ct)
    {
        book.Isbn = isbn;
        var validationResult = await validator.ValidateAsync(book, ct);
        if (!validationResult.IsValid)
        {
            return Results.BadRequest(validationResult.Errors);
        }

        var updated = await bookService.UpdateAsync(book, ct);
        return updated ? Results.Ok(book) : Results.NotFound();
    }

    private static async Task<IResult> GetBooksByIsbnHandler(string isbn, IBookService service, CancellationToken ct)
    {
        var book = await service.GetByIsbnAsync(isbn, ct);
        return book is not null ? Results.Ok(book) : Results.NotFound();
    }

    private static async Task<IResult> GetBooksHandler(IBookService service, string? searchTerm, CancellationToken ct)
    {
        {
            if (searchTerm is not null && !string.IsNullOrWhiteSpace(searchTerm))
            {
                var matchedBooks = await service.SearchByTitleAsync(searchTerm, ct);
                return Results.Ok(matchedBooks);
            }

            var books = await service.GetAllAsync(ct);
            return Results.Ok(books);
        }
    }

    [EnableCors(PolicyName = "AnyOrigin")]
    // [Authorize(AuthenticationSchemes = ApiKeySchemeConstants.SchemeName)]
    private static async Task<IResult> CreateBookHandler(Book book, IBookService service, IValidator<Book> validator,
        LinkGenerator linker, HttpContext httpContext, CancellationToken ct)
    {
        var validationResult = await validator.ValidateAsync(book, ct);
        if (!validationResult.IsValid)
        {
            return Results.BadRequest(validationResult.Errors);
        }

        var created = await service.CreateAsync(book, ct);
        if (!created)
            return Results.BadRequest(new List<ValidationFailure>
            {
                new("Isbn", "A book with this ISBN-13 already exists!")
            });
        var path = linker.GetPathByName("GetBookByIsbn", new { isbn = book.Isbn });

        var locationUri = linker.GetUriByName(httpContext, "GetBookByIsbn", new { isbn = book.Isbn });
        return Results.Created(locationUri, book);
        // return Results.CreatedAtRoute("GetBookByIsbn", new { isbn = book.Isbn });
    }
}