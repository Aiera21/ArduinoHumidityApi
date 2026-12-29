using Microsoft.EntityFrameworkCore;
using Models;
using Data;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<GardenDbContext>(
    options => options.UseSqlite("Data Source=garden.db")
);
var app = builder.Build();

app.UseStaticFiles();


//Инициализация базы данных
using (var scope = app.Services.CreateScope()) {
    var db = scope.ServiceProvider.GetRequiredService<GardenDbContext>();

    //Создание начальных датчиков, если база данных пуста
    if (!db.HumiditySensors.Any())
    {
        HumiditySensor humiditySensor2 = new HumiditySensor();
        humiditySensor2.Name = "sigma2";
        humiditySensor2.CurrentValue = 29;
        humiditySensor2.CheckStatus();

        HumiditySensor humiditySensor3 = new HumiditySensor();
        humiditySensor3.Name = "sigma3";
        humiditySensor3.CurrentValue = 71;
        humiditySensor3.CheckStatus();

        db.HumiditySensors.AddRange(humiditySensor2, humiditySensor3);
        await db.SaveChangesAsync();
    }
}

//Пересылка к местоположению файла html
app.MapGet("/", () => Results.Redirect("/html/index.html"));

//Получение всех датчиков
app.MapGet("/garden", async (GardenDbContext db) =>
{    
    return Results.Ok(await db.HumiditySensors.ToListAsync());
});

//Получение датчика по имени
app.MapGet("/garden/{name}", async (string name, GardenDbContext db) =>
{    
    HumiditySensor? sensor = await db.HumiditySensors.FirstOrDefaultAsync(s => s.Name == name);

    if (sensor == null)
        return Results.NotFound("Сенсор не найден");

    return Results.Ok(sensor);
});

//Добавление нового датчика
app.MapPost("/garden", async (CreateSensorRequest request, GardenDbContext db) =>
{
    if (string.IsNullOrWhiteSpace(request.Name))
    {
        return Results.BadRequest("Имя сенсора не может быть пустым");
    }
    if (db.HumiditySensors.FirstOrDefault(s => s.Name == request.Name) != null)
    {
        return Results.Conflict("Сенсор с таким именем уже существует");
    }
    if (request.CurrentValue < 0 || request.CurrentValue > 100)
    {
        return Results.BadRequest("Значение влажности должно быть в диапазоне от 0 до 100");
    }
    HumiditySensor newSensor = new HumiditySensor();
    newSensor.Name = request.Name;
    newSensor.CurrentValue = request.CurrentValue;
    newSensor.CheckStatus();
    db.HumiditySensors.Add(newSensor);
    await db.SaveChangesAsync();
    return Results.Ok(newSensor);
});

//Обновление показаний влажности датчика
app.MapPut("/garden/{name}", async (string name, UpdateSensorRequest request, GardenDbContext db) =>
{
    if (request.CurrentValue < 0 || request.CurrentValue > 100)
    {
        return Results.BadRequest("Значение влажности должно быть в диапазоне от 0 до 100");
    }
    HumiditySensor? sensor = await db.HumiditySensors.FirstOrDefaultAsync(s => s.Name == name);
    if (sensor == null)
        return Results.NotFound("Сенсор не найден");
    if (sensor.IsActive == false)
        return Results.BadRequest("Обновление показаний неактивного сенсора запрещено");
    if (sensor.CurrentValue == request.CurrentValue)
        return Results.BadRequest("Сенсору уже установлено данное значение");

    sensor.CurrentValue = request.CurrentValue;
    sensor.CheckStatus();
    await db.SaveChangesAsync();
    return Results.Ok(sensor);
});

//Обновление статуса датчика
app.MapPatch("/garden/{name}/status", async (string name, UpdateStatusRequest request, GardenDbContext db) =>
{
    HumiditySensor? sensor = await db.HumiditySensors.FirstOrDefaultAsync(s => s.Name == name);
    if (sensor == null)
        return Results.NotFound("Сенсор не найден");
    if (sensor.IsActive == request.IsActive)
        return Results.BadRequest("Сенсор уже находится в " + (request.IsActive ? "активном" : "неактивном") + " состоянии");
    sensor.IsActive = request.IsActive;
    await db.SaveChangesAsync();
    return Results.Ok(sensor);
});

//Перемещение датчика в архив
app.MapDelete("/garden/{name}", async (string name, GardenDbContext db) =>
{
    HumiditySensor? sensor = await db.HumiditySensors.FirstOrDefaultAsync(s => s.Name == name);

    if (sensor == null)
        return Results.NotFound("Сенсор не найден");
    
    sensor.IsActive = false;
    sensor.IsPumpRequired = false;
    db.HumiditySensors.Remove(sensor);
    var archived = new ArchivedSensor {
        Name = sensor.Name,
        LastCurrentValue = sensor.CurrentValue
    };

    db.ArchivedSensors.Add(archived);
    await db.SaveChangesAsync();
    return Results.Ok($"Сенсор {name} был перенесен в архив");
});

//Получение датчиков из архива
app.MapGet("/archive", async (GardenDbContext db) =>
{
    return Results.Ok(await db.ArchivedSensors.ToListAsync());
});

app.Run();


record CreateSensorRequest(string Name, double CurrentValue);
record UpdateSensorRequest(double CurrentValue);
record UpdateStatusRequest(bool IsActive);