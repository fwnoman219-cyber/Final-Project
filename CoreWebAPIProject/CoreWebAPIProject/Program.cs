using CoreWebAPIProject.DataContext;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.NewtonsoftJson;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// --- 1. DEFINE CORS POLICY ---
builder.Services.AddCors(options =>
{
    // Define a policy named "AllowSpecificOrigin"
    options.AddPolicy("AllowSpecificOrigin",
        policy =>
        {
            // IMPORTANT: Replace this with the exact origin/URL where your HTML client is running.
            // Based on your error, this is likely http://127.0.0.1:5500
            policy.WithOrigins("http://127.0.0.1:5500", "http://localhost:5500")
                  .AllowAnyHeader()
                  .AllowAnyMethod(); // Allows GET, POST, PUT, DELETE, etc.
        });
});

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi


builder.Services.AddOpenApi();
builder.Services.AddDbContext<AppDBContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Json serializer. Each api must have to serialize data.
builder.Services.AddControllers().AddNewtonsoftJson(Options =>
{
    Options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore;
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// --- 2. USE CORS MIDDLEWARE ---
// Apply the defined policy. This must be placed before app.UseAuthorization() and app.MapControllers().
app.UseCors("AllowSpecificOrigin");

app.UseAuthorization();

app.MapControllers();

app.Run();