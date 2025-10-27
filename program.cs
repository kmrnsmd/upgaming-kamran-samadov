using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();


var authors = BookStore.Authors;
var books = BookStore.Books;


app.MapGet("/api/books", () =>
{
    var bookDtos = from book in books
                   join author in authors on book.AuthorID equals author.ID
                   select new BookDto
                   {
                       ID = book.ID,
                       Title = book.Title,
                       AuthorName = author.Name,
                       PublicationYear = book.PublicationYear
                   };
    return Results.Ok(bookDtos);
});

// get book
app.MapGet("/api/authors/{id}/books", (int id) =>
{
    var author = authors.FirstOrDefault(a => a.ID == id);
    if (author == null)
        return Results.NotFound($"Author with ID {id} not found.");

    var authorBooks = books
        .Where(b => b.AuthorID == id)
        .Select(b => new BookDto
        {
            ID = b.ID,
            Title = b.Title,
            AuthorName = author.Name,
            PublicationYear = b.PublicationYear
        });

    return Results.Ok(authorBooks);
});

// add new book 
app.MapPost("/api/books", (Book newBook) =>
{
    if (string.IsNullOrWhiteSpace(newBook.Title))
        return Results.BadRequest("Title cannot be empty.");

    if (newBook.PublicationYear > DateTime.Now.Year)
        return Results.BadRequest("Publication year cannot be in the future.");

    var authorExists = authors.Any(a => a.ID == newBook.AuthorID);
    if (!authorExists)
        return Results.BadRequest("AuthorID is invalid.");

    newBook.ID = books.Max(b => b.ID) + 1;
    books.Add(newBook);

    return Results.Created($"/api/books/{newBook.ID}", newBook);
});

app.Run();
