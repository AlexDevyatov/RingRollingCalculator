using WebApplication1.Api;
using WebApplication1.Application.Services;

var builder = WebApplication.CreateBuilder(args);
var contentRootPath = builder.Environment.ContentRootPath;
var parameterTables = ParameterTableLoader.Load(contentRootPath);

builder.Services.AddControllers();
builder.Services.AddSingleton(parameterTables);
builder.Services.AddSingleton<ITableLookupService, JsonTableLookupService>();
builder.Services.AddSingleton<ICalculationService, CalculationService>();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapControllers();
app.MapFallbackToFile("index.html");

app.Run();

public partial class Program;
