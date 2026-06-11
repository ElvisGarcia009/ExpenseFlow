using ExpenseFlow.Core.DB;
using ExpenseFlow.Core.DB.Contexto_Categoria;
using ExpenseFlow.Core.DB.Contexto_Transaccion;
using ExpenseFlow.Core.Extraction;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddScoped<ITransaccionContext, TransaccionContext>();
builder.Services.AddScoped<IExtractorTransacciones, ExtractorBancoPopular>();
builder.Services.AddScoped<ICategoriaContext, CategoriaContext>();

builder.Services.AddDbContext<ExpenseFlowDB>(option => option.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
