using FluentValidation;
using Home_API;
using Home_API.Contracts.Models.Devices;
using Home_API.Data;
using Home_API.Data.Repo;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using Home_API.Contracts.Validation;
using SharpGrip.FluentValidation.AutoValidation.Mvc.Extensions;
using Home_API.Configuration;

var builder = WebApplication.CreateBuilder(args);

var configuration = new ConfigurationBuilder();

// конфигурайций из Json файлов
builder.Configuration.AddJsonFile("appsettings.json")
    .AddJsonFile("appsettings.Development.json")
    .AddJsonFile("HomeOptions.json");

// Automapper
builder.Services.AddAutoMapper(cfg => cfg.AddProfile<MappingProfile>());

// подключаем зависимости репозиторий
builder.Services.AddSingleton<IDeviceRepository, DeviceRepository>();
builder.Services.AddSingleton<IRoomRepository, RoomRepository>();

// Подключаем DbContext
string connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<HomeApiContext>(option => option.UseSqlServer(connectionString), ServiceLifetime.Singleton);

builder.Services.AddValidatorsFromAssemblyContaining<AddDeviceRequestValidator>();
builder.Services.AddFluentValidationAutoValidation();

// Добавляем новый сервис
builder.Services.Configure<HomeOptions>(builder.Configuration);
// Загружаем только адресс (вложенный Json-объект))
builder.Services.Configure<Address>(builder.Configuration.GetSection("Address"));

// Нам не нужны представления, но в MVC бы здесь стояло AddControllersWithViews()
builder.Services.AddControllers();
builder.Services.AddOpenApiDocument();

// Add services to the container.
var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    // Add OpenAPI 3.0 document serving middleware
    // Available at: http://localhost:<port>/swagger/v1/swagger.json
    app.UseOpenApi();

    // Add web UIs to interact with the document
    // Available at: http://localhost:<port>/swagger
    app.UseSwaggerUi(); // UseSwaggerUI Protected by if (env.IsDevelopment())
}

app.UseHttpsRedirection();
app.UseAuthorization();

// Сопоставляем маршруты с контроллерами
app.MapControllers();

// Configure the HTTP request pipeline.
app.Run();