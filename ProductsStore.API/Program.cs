using Microsoft.AspNetCore.Http;
using ProductsStore.API.Data;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseUrls("http://+:8080");
// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddCors((options) =>
{
    options.AddPolicy(
        "AllowAllApps", builder => builder.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()
            );
});



builder.Services.AddProblemDetails(o=>o.CustomizeProblemDetails = (p) => { 
    p.ProblemDetails.Extensions.Add("AdditionalInfo", "Additional Detail");
    p.ProblemDetails.Extensions.Add("Machine", Environment.MachineName);
});

builder.Services.AddSingleton<IProductRepository,ProductRepository>();

var app = builder.Build();

app.UseCors("AllowAllApps");

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
