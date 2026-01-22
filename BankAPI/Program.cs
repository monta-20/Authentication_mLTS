using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using BankAPI.Services; 
var builder = WebApplication.CreateBuilder(args);

// ---------------------------
// Add essential services
// ---------------------------
builder.Services.AddControllers();  
builder.Services.AddOpenApi();     
builder.Services.AddHttpClient();   

// Register JWT service that handles mTLS and token retrieval
builder.Services.AddSingleton<JwtClientService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();  // Enables Swagger UI in development
}

app.UseHttpsRedirection(); 
app.UseAuthorization();    
app.MapControllers();     

// Run the app
app.Run();
