using Microsoft.EntityFrameworkCore;
using TrumpApi.Contexts;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder .Services.AddDbContext<TrumpContext>(
    options => options.UseSqlite("Data Source=Database/TrumpDb.db")
);

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseCors("AllowAnyOrigin");
app.UseCors(policy =>
    policy.WithOrigins("http://localhost:5174")
        .AllowAnyMethod()
        .AllowAnyHeader()

);

app.UseStaticFiles();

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
