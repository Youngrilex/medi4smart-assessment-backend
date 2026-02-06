using MediSmart.Api.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ----------------------
// Configure Services
// ----------------------

// Add DbContext with SQL Server
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add controllers
builder.Services.AddControllers();

// Add Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure CORS policy
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod());
});
// Register application services
builder.Services.AddScoped<MediSmart.Api.Service.IRegistrationService, MediSmart.Api.Service.RegistrationService>();

// ----------------------
// Build Application
// ----------------------
var app = builder.Build();

// ----------------------
// Configure Middleware
// ----------------------

// Swagger only in development
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Enable CORS
app.UseCors("AllowAngular");

// HTTPS redirection
app.UseHttpsRedirection();

// Authorization middleware
app.UseAuthorization();

// Map controller routes
app.MapControllers();

// Run the app
app.Run();
