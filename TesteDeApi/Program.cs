using Microsoft.EntityFrameworkCore;
using TesteDeApi.Data;
using TesteDeApi.Services.Author;
using TesteDeApi.Services.Livros;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// comunicação entre interface e serviço
builder.Services.AddScoped<AuthorInterface, AuthorService>();

builder.Services.AddScoped<LivrosInterface, LivroService>();

// pegamos a informação de conexão com o banco de dados
// estamos informando que queremos especificamente a default connection
builder.Services.AddDbContext<AppDbContext>(options=>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
