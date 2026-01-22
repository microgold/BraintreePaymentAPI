using BraintreePaymentAPI.Configuration;
using BraintreePaymentAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container

// Configure Braintree settings from configuration
builder.Services.Configure<BraintreeSettings>(
    builder.Configuration.GetSection("Braintree"));

// Register the Braintree service as a singleton
// Singleton is appropriate here because the gateway instance is thread-safe
// and we want to reuse it across requests
builder.Services.AddSingleton<IBraintreeService, BraintreeService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();