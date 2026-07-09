using Microsoft.EntityFrameworkCore;
using MeuCrud.Api.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // ReferenceHandler.IgnoreCycles instrui o serializador JSON a
        // ignorar referências circulares em vez de lançar uma exceção.
        //
        // Quando detecta um ciclo (Produto → Categoria → Produtos → ...),
        // ele simplesmente para de serializar naquele ponto, colocando null.
        //
        // Resultado no JSON:
        // {
        //   "id": 1,
        //   "nome": "Notebook",
        //   "categoriaId": 1,
        //   "categoria": {
        //     "id": 1,
        //     "nome": "Eletrônicos",
        //     "produtos": null  ← parou aqui, evitando o loop
        //   }
        // }
        options.JsonSerializerOptions.ReferenceHandler =
            System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirTudo", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("PermitirTudo");

app.MapControllers();

app.Run();
