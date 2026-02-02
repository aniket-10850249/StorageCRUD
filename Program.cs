using Azure.Storage.Blobs;
using StorageCrud.Services;

var builder = WebApplication.CreateBuilder(args);

// Configuration
var cfg = builder.Configuration;
var connStr = cfg["AzureStorage:ConnectionString"];

builder.Services.AddSingleton(new BlobServiceClient(connStr));
builder.Services.AddSingleton<BlobStorageService>();

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddControllers();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.MapControllers();
app.Run();
