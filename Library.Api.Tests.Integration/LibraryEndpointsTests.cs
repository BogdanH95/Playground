using System.Net;
using FluentAssertions;
using Library.API.Models;

namespace Library.Api.Tests.Integration;

public class LibraryEndpointsTests(LibraryApiFactory factory)
    : IClassFixture<LibraryApiFactory>, IAsyncLifetime
{
    private readonly List<string> _createdIsbns = [];
    
    [Fact]
    public async Task CreateBook_CreatesBook_WhenDataIsCorrect()
    {
        //Arrange
        var httpClient = factory.CreateClient();
        var book = GenerateBook();
        
        //Act
        var result = await httpClient.PostAsJsonAsync("/books", book);
        _createdIsbns.Add(book.Isbn);
        var createdBook = await result.Content.ReadFromJsonAsync<Book>();
        
        //Assert
        result.EnsureSuccessStatusCode();
        result.StatusCode.Should().Be(HttpStatusCode.Created);
        createdBook.Should().BeEquivalentTo(book);
        result.Headers.Location.Should().BeOfType(typeof(Uri));
        result.Headers.Location.Should().Be($"http://localhost/books/{book.Isbn}");
    }

    [Fact]
    public async Task CreateBook_Fails_WhenIsbnIsInvalid()
    {
        //Arrange
        var httpClient = factory.CreateClient();
        var book = GenerateBook();
        book.Isbn = "invalid Isbn";
        
        //Act
        var result = await httpClient.PostAsJsonAsync("/books", book);
        var failures = await result.Content.ReadFromJsonAsync<IEnumerable<ValidationError>>();
        var validationFailures = failures!.Single();
        
        //Assert
        result.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        
        validationFailures.ErrorMessage.Should().Be("Value was not a valid ISBN-13.");
        validationFailures.PropertyName.Should().Be("Isbn");
    }
    
    [Fact]
    public async Task CreateBook_Fails_WhenBookExists()
    {
        //Arrange
        var httpClient = factory.CreateClient();
        var book = GenerateBook();
        
        //Act
        await httpClient.PostAsJsonAsync("/books", book); 
        _createdIsbns.Add(book.Isbn);
        var result = await httpClient.PostAsJsonAsync("/books", book);
        var failures = await result.Content.ReadFromJsonAsync<IEnumerable<ValidationError>>();
        var validationFailures = failures!.Single();
        
        //Assert
        result.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        
        validationFailures.ErrorMessage.Should().Be("A book with this ISBN-13 already exists!");
        validationFailures.PropertyName.Should().Be("Isbn");
    }

    [Fact]
    public async Task GetBook_ReturnsBook_WhenBookExists()
    {   
        //Arrange
        var httpClient = factory.CreateClient();
        var book = GenerateBook();   
        await httpClient.PostAsJsonAsync("/books", book); 
        _createdIsbns.Add(book.Isbn);
        
        //Act
        var result = await httpClient.GetAsync($"books/{book.Isbn}");
        var existingBook = await result.Content.ReadFromJsonAsync<Book>();

        //Assert 
        result.StatusCode.Should().Be(HttpStatusCode.OK); 
        existingBook.Should().BeEquivalentTo(book);
    }
    
    [Fact]
    public async Task GetBook_ReturnsNotFound_WhenBookDoesNotExists()
    {   
        //Arrange
        var httpClient = factory.CreateClient();
        var book = GenerateBook();  
        
        //Act
        var result = await httpClient.GetAsync($"books/{book.Isbn}");

        //Assert 
        result.StatusCode.Should().Be(HttpStatusCode.NotFound); 
    }

    [Fact]
    public async Task GetAllBooks_ReturnsEmptyOk_WhenNoBooks()
    { 
        //Arrange
        var httpClient = factory.CreateClient();
        
        //Act
        var result = await httpClient.GetAsync($"books");
        var books = await result.Content.ReadFromJsonAsync<IEnumerable<Book>>();
        
        //Assert
        result.StatusCode.Should().Be(HttpStatusCode.OK);
        books!.Count().Should().Be(0);
    }
    
    [Fact]
    public async Task GetAllBooks_ReturnsAllBooks_WhenNoFilter()
    { 
        //Arrange
        var httpClient = factory.CreateClient();
        var book1 = GenerateBook();   
        await httpClient.PostAsJsonAsync("/books", book1); 
        _createdIsbns.Add(book1.Isbn);
        var book2 = GenerateBook();   
        await httpClient.PostAsJsonAsync("/books", book2); 
        _createdIsbns.Add(book2.Isbn);
        List<Book> expectedBooks = [book1,book2];
        
        //Act
        var result = await httpClient.GetAsync($"books");
        var books = await result.Content.ReadFromJsonAsync<IEnumerable<Book>>();
        

        //Assert
        result.StatusCode.Should().Be(HttpStatusCode.OK);
        books.Should().BeEquivalentTo(expectedBooks);
    }
    
    [Fact]
    public async Task GetAllBooks_ReturnsFilteredBooks_WhenFiltered()
    { 
        //Arrange
        var httpClient = factory.CreateClient();
        var book1 = GenerateBook("The Book 1");   
        await httpClient.PostAsJsonAsync("/books", book1); 
        _createdIsbns.Add(book1.Isbn);
        var filter = "CleanCode";
        var filterBook = GenerateBook(filter);   
        await httpClient.PostAsJsonAsync($"/books", filterBook);
        _createdIsbns.Add(filterBook.Isbn);
        List<Book> expectedBooks = [filterBook];
        //Act
        var result = await httpClient.GetAsync($"books?searchTerm={filter}");
        var books = await result.Content.ReadFromJsonAsync<IEnumerable<Book>>();

        //Assert
        result.StatusCode.Should().Be(HttpStatusCode.OK);
        books.Should().BeEquivalentTo(expectedBooks);
    }

    [Fact]
    public async Task UpdateBook_UpdatesBook_WhenDataIsCorrect()
    {
        //Arrange
        var httpClient = factory.CreateClient();
        var book = GenerateBook("The Book 1");   
        await httpClient.PostAsJsonAsync("/books", book); 
        _createdIsbns.Add(book.Isbn);
        book.Title = "The Uber Coder";
        
        //Act
        var result = await httpClient.PutAsJsonAsync($"books/{book.Isbn}", book);
        var updatedBook = await result.Content.ReadFromJsonAsync<Book>();
        //Assert
        result.StatusCode.Should().Be(HttpStatusCode.OK);
        updatedBook.Should().BeEquivalentTo(book);
    }
    
    [Fact]
    public async Task UpdateBook_ReturnsBadRequest_WhenDataIsIncorrect()
    {
        //Arrange
        var httpClient = factory.CreateClient();
        var book = GenerateBook();
        var isbn = book.Isbn;
        await httpClient.PostAsJsonAsync("/books", book); 
        _createdIsbns.Add(book.Isbn);
        book.Title = "";
        
        //Act
        var result = await httpClient.PutAsJsonAsync($"books/{isbn}", book);
        var errors = await result.Content.ReadFromJsonAsync<IEnumerable<ValidationError>>();
        var error = errors!.Single();
       
        //Assert
        result.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        error.PropertyName.Should().Be("Title");
        error.ErrorMessage.Should().Be("'Title' must not be empty.");
    }
    
    [Fact]
    public async Task UpdateBook_ReturnsNotFound_WhenBookDoesNotExists()
    {
        //Arrange
        var httpClient = factory.CreateClient();
        var book = GenerateBook();
        
        //Act
        var result = await httpClient.PutAsJsonAsync($"books/{book.Isbn}", book);
       
        //Assert
        result.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
    

    [Fact]
    public async Task DeleteBook_DeletesBook_WhenBookExists()
    {
        //Arrange
        var httpClient = factory.CreateClient();
        var book = GenerateBook();
        await httpClient.PostAsJsonAsync("/books", book); 
        _createdIsbns.Add(book.Isbn);
        
        //Act
        var result = await httpClient.DeleteAsync($"books/{book.Isbn}");
       
        //Assert
        result.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }
    
    [Fact]
    public async Task DeleteBook_ReturnsNotFound_WhenBookDoesNotExists()
    {
        //Arrange
        var httpClient = factory.CreateClient();
        var book = GenerateBook();
        
        //Act
        var result = await httpClient.DeleteAsync($"books/{book.Isbn}");
       
        //Assert
        result.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
    
    private Book GenerateBook(string title = "The Dirty Coder")
    {
        return new Book()
        {
            Isbn = GenerateIsbn(),
            Title = title,
            Author = "Bogdan Halmaghi",
            PageCount = 420,
            ShortDescription = "All my tricks in one book ",
            ReleaseDate = new DateTime(2026, 1, 1)
        };
    }

    private string GenerateIsbn()
    {
        return $"{Random.Shared.Next(100, 999)}-" +
               $"{Random.Shared.Next(1000000000, 2100999999)}";
    }

    public Task InitializeAsync() => Task.CompletedTask;

    public async Task DisposeAsync()
    {
        var client =  factory.CreateClient();
        foreach (var isbn in _createdIsbns)
        {
            await client.DeleteAsync($"books/{isbn}");
        }
    }
}
