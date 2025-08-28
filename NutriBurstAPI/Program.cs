using Microsoft.EntityFrameworkCore;
using NutriBurstAPI.BLL;
using NutriBurstAPI.DAL;
using NutriBurstAPI.DAL.DBContext;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers()
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle

.AddJsonOptions(options =>
 {
     options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
 });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<NutriBurstDBContext>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("NutriBurst")));

builder.Services.AddScoped<InsertPatientNbBLL>();
builder.Services.AddScoped<EditPatientNbBLL>();

// Configuring CORS module
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(
        builder =>
        {
            builder.AllowAnyOrigin();
            builder.AllowAnyHeader();
            builder.AllowAnyMethod();
        });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
