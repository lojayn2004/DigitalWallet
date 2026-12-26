using DigitalWallet.Application.Contracts;
using DigitalWallet.Infrastructure;
using DigitalWallet.Application;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
//builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();

builder.Services.RegisterInfraStructureServices(builder.Configuration);
builder.Services.RegisterApplicationServices();

builder.Services.AddScoped<ITransactionParser>(serviceProvider =>
{
    var httpContextAccessor = serviceProvider.GetRequiredService<IHttpContextAccessor>();
    var path = httpContextAccessor.HttpContext?.Request.Path.Value ?? "";

    var last = path.Split("/").Last();

    return serviceProvider.GetRequiredKeyedService<ITransactionParser>(last);
});




var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    //app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
    await app.Services.SeedDataAsync(CancellationToken.None);
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
