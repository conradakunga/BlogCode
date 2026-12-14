using Bogus;
using Microsoft.AspNetCore.Http.HttpResults;
using Scalar.AspNetCore;
using Serilog;

Log.Logger = new LoggerConfiguration().WriteTo.Console().CreateLogger();

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSerilog();
builder.Services.AddOpenApi();

var app = builder.Build();

// Add OpenAPI support, but only for development
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(); // Use default URL - /scalar 
}

app.MapGet("/Typed", Results<Ok<Person>, NotFound> () =>

{
    var num = Random.Shared.Next();
    if (num % 2 == 0)
        return TypedResults.Ok(GetPerson());
    return TypedResults.NotFound();
});


await app.RunAsync();
return;

Person GetPerson()
{
    var faker = new Faker<Person>()
        .RuleFor(person => person.FirstName, faker => faker.Person.FirstName)
        .RuleFor(person => person.LastName, faker => faker.Person.LastName);
    return faker.Generate();
}