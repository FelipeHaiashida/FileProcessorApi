using FileProcessorApi.Data;
using FileProcessorApi.Services;
using FileProcessorApi.Services.Parsers;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<CsvFileParser>();
builder.Services.AddScoped<JsonFileParser>();
builder.Services.AddScoped<ExcelFileParser>();
builder.Services.AddScoped<ParserFactory>();
builder.Services.AddScoped<IFileProcessingService, FileProcessingService>();

builder.Services.Configure<FormOptions>(o => o.MultipartBodyLengthLimit = 52_428_800);
builder.WebHost.ConfigureKestrel(o => o.Limits.MaxRequestBodySize = 52_428_800);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
    scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.EnsureCreated();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.MapControllers();
app.Run();
