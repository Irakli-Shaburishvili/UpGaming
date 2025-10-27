using Library.Data;
using Library.Models.Requests;
using Library.Models.DataModels;
using Library.Models.DTO;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;


var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddValidatorsFromAssembly(typeof(BookCreateRequestValidator).Assembly);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/", ()=> Results.Redirect("/swagger")).WithMetadata(new ExcludeFromDescriptionAttribute());

app.MapGet("/api/books", ([AsParameters]GetBookRequest request) =>
{

    var books = DataStore.Books
        .Select(b =>
        {
            var author = DataStore.Authors.FirstOrDefault(a => a.ID == b.AuthorID);
            return new BookDto
            {
                ID = b.ID,
                Title = b.Title,
                AuthorName = author?.Name ?? "Unknown",
                PublicationYear = b.PublicationYear
            };
        })
        .ToList();
    
    if (request.PublicationYear.HasValue)
    {
        books = books
            .Where(b => b.PublicationYear == request.PublicationYear.Value)
            .ToList();
    }
    if (!string.IsNullOrEmpty(request.SortBy))
    {
        books = request.SortBy.ToLower() switch
        {
            "title" => books.OrderBy(b => b.Title).ToList(),
            "publicationyear" => books.OrderBy(b => b.PublicationYear).ToList(),
            "authorname" => books.OrderBy(b => b.AuthorName).ToList(),
            _ => books
        };
    }

    return Results.Ok(books);
});

app.MapGet("/api/authors/{id:int}/books", (int id) =>
{
    var author = DataStore.Authors.FirstOrDefault(a => a.ID == id);
    if (author == null)
        return Results.NotFound(new { Message = $"Author with ID {id} not found." });

    var books = DataStore.Books
        .Where(b => b.AuthorID == id)
        .Select(b => new BookDto
        {
            ID = b.ID,
            Title = b.Title,
            AuthorName = author.Name,
            PublicationYear = b.PublicationYear
        })
        .ToList();

    return Results.Ok(books);
});

app.MapPost("/api/books", async (BookCreateRequest newBookRequest, IValidator<BookCreateRequest> validator) =>
{
    var validationResult = await validator.ValidateAsync(newBookRequest);
    if (!validationResult.IsValid)
    {
        var errors = validationResult.Errors
            .Select(e => new { e.PropertyName, e.ErrorMessage })
            .ToList();
        return Results.BadRequest(new { Errors = errors });
    }
    var author = DataStore.Authors.FirstOrDefault(a => a.ID == newBookRequest.AuthorID);

    var newId = DataStore.Books.Any() ? DataStore.Books.Max(b => b.ID) + 1 : 1;
    var book = new Book
    {
        ID = newId,
        Title = newBookRequest.Title,
        AuthorID = newBookRequest.AuthorID,
        PublicationYear = newBookRequest.PublicationYear
    };

    DataStore.Books.Add(book);

    var dto = new BookDto
    {
        ID = book.ID,
        Title = book.Title,
        AuthorName = author.Name,
        PublicationYear = book.PublicationYear
    };

    return Results.Created($"/api/books/{book.ID}", dto);
});

app.MapPut("/api/books/{id:int}", async (int id, UpdateBookRequest request, IValidator<UpdateBookRequest> validator) =>
{
    var validationResult = await validator.ValidateAsync(request);
    if (!validationResult.IsValid)
    {
        var errors = validationResult.Errors
            .Select(e => new { e.PropertyName, e.ErrorMessage })
            .ToList();
        return Results.BadRequest(new { Errors = errors });
    }

    var book = DataStore.Books.FirstOrDefault(x => x.ID == id);
    if (book == null)
    {
        return Results.NotFound();
    }
    book.AuthorID = request.AuthorID;
    book.Title = request.Title;
    book.PublicationYear = request.PublicationYear;
    return Results.NoContent();
});

app.MapGet("/api/authors/{id:int}", (int id) => 
{
    var author = DataStore.Authors.FirstOrDefault(x => x.ID == id);
    if (author == null)
    {
        return Results.NotFound();
    }
    var books = DataStore.Books.Where(x => x.AuthorID == id).ToList();
    var result = new AuthorDetailsDto
    {
        ID = id,
        Name = author.Name,
        Books = books
    };
    return Results.Ok(result);
});


app.Run();