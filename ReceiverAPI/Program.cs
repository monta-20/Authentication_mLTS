using ReceiverAPI.Configuration;
using ReceiverAPI.Endpoints;
using ReceiverAPI.Middleware;

var builder = WebApplication.CreateBuilder(args);

//  Security & Auth configuration
builder.ConfigureKestrelWithMTls();
builder.ConfigureAuthentication();

//  Services
builder.Services.AddAuthorization();
builder.Services.AddOpenApi();
builder.Logging.AddConsole();

var app = builder.Build();

//  Diagnostics middleware
app.UseClientCertificateLogging();

//  Security pipeline
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

//  Endpoints
app.MapAuthEndpoints();
app.MapPaymentEndpoints();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.Run();
