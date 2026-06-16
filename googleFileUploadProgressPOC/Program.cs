using BusinessLogic;
using BusinessLogic.Interfaces;
using Core.Interfaces;
using Core.Services;
using Infrastructure.Services;
using Infrastructure.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//Dependencies
builder.Services.AddScoped<IUploadDataProvider, UploadDataProvider>();
builder.Services.AddScoped<IUploadDataService, UploadDataService>();
builder.Services.AddSingleton<ProgressStore>();
builder.Services.AddScoped<IGoogleDriveService, GoogleDriveService>();


// cors configuration
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy
        .AllowAnyOrigin()
        .AllowAnyHeader()
        .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseCors("AllowAll");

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
