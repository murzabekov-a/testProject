using backend.Data;
using backend.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<AppDbContext>(opt => opt.UseInMemoryDatabase("testdb"));
builder.Services.AddScoped<IAttachmentStorage, AttachmentStorage>();
builder.Configuration["AttachmentRoot"] = Path.Combine(AppContext.BaseDirectory, "attachments");

// CORS for dev (allow local Vite dev host)
builder.Services.AddCors(o => o.AddPolicy("dev", pb =>
{
    pb.AllowAnyHeader().AllowAnyMethod().AllowCredentials().WithOrigins("http://localhost:5173");
}));

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseAuthorization();
app.UseSwagger();
app.UseSwaggerUI();
app.UseCors("dev");
app.UseStaticFiles();

app.MapControllers();

app.Run();
