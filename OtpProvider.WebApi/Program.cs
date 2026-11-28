using OtpProvider.WebApi.OtpSender;
using Scalar.AspNetCore;
using WebApi.Practice.Factory;
using WebApi.Practice.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers().ConfigureApiBehaviorOptions(options =>
{
    options.SuppressModelStateInvalidFilter = false;
});
builder.Services.AddTransient<GmailEmailService>();
builder.Services.AddTransient<SendGridEmailService>();
builder.Services.AddTransient<SmsOtpSender>();

builder.Services.AddSingleton<EmailServiceFactory>();
builder.Services.AddSingleton<OtpSenderFactory>();
builder.Services.AddSwaggerGen();


// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
