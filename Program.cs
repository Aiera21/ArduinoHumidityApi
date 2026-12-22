var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

HumiditySensor humiditySensor2 = new HumiditySensor();
humiditySensor2.Name = "sigma2";
humiditySensor2.CurrentValue = 29;

HumiditySensor humiditySensor3 = new HumiditySensor();
humiditySensor3.Name = "sigma3";
humiditySensor3.CurrentValue = 71;

List<HumiditySensor> sensorList = new List<HumiditySensor>();
sensorList.Add(humiditySensor2);
sensorList.Add(humiditySensor3);

List<HumiditySensor> archiveList = new List<HumiditySensor>();

foreach(HumiditySensor alfa in sensorList)
{
    alfa.CheckStatus();
}

app.MapGet("/garden", () =>
{    
    return Results.Ok(sensorList);
});

app.MapGet("/garden/{name}", (string name) =>
{    
    HumiditySensor? sensor = FindSensor(name);

    if (sensor == null)
        return Results.NotFound("Сенсор не найден");

    return Results.Ok(sensor);
});

app.MapPost("/garden", (CreateSensorRequest request) =>
{
    if (string.IsNullOrWhiteSpace(request.Name))
    {
        return Results.BadRequest("Имя сенсора не может быть пустым");
    }
    if (FindSensor(request.Name) != null)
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
    sensorList.Add(newSensor);
    return Results.Ok(newSensor);
});

app.MapPut("/garden/{name}", (string name, UpdateSensorRequest request) =>
{
    if (request.CurrentValue < 0 || request.CurrentValue > 100)
    {
        return Results.BadRequest("Значение влажности должно быть в диапазоне от 0 до 100");
    }
    HumiditySensor? sensor = FindSensor(name);
    if (sensor == null)
        return Results.NotFound("Сенсор не найден");
    if (sensor.IsActive == false)
        return Results.BadRequest("Обновление показаний неактивного сенсора запрещено");
    if (sensor.CurrentValue == request.CurrentValue)
        return Results.BadRequest("Сенсору уже установлено данное значение");

    sensor.CurrentValue = request.CurrentValue;
    sensor.CheckStatus();
    return Results.Ok(sensor);
});

app.MapPatch("/garden/{name}/status", (string name, UpdateStatusRequest request) => 
{
    HumiditySensor? sensor = FindSensor(name);
    if (sensor == null)
        return Results.NotFound("Сенсор не найден");
    if (sensor.IsActive == request.IsActive)
        return Results.BadRequest("Сенсор уже находится в " + (request.IsActive ? "активном" : "неактивном") + " состоянии");
    sensor.IsActive = request.IsActive;
    return Results.Ok(sensor);
});

app.MapDelete("/garden/{name}", (string name) =>
{
    HumiditySensor? sensor = FindSensor(name);
    if (sensor == null)
        return Results.NotFound("Сенсор не найден");
    
    sensor.IsActive = false;
    sensor.IsPumpRequired = false;
    sensorList.Remove(sensor);
    archiveList.Add(sensor);
    return Results.Ok($"Сенсор {name} был перенесен в архив");
});

app.MapGet("/archive", () =>
{
    return Results.Ok(archiveList);
});

app.Run();





HumiditySensor? FindSensor(string name)
{
    foreach (HumiditySensor a in sensorList)
    {
        if (a.Name == name)
        {
            return a;
        }
    }
    return null;
}

class HumiditySensor
{
    public string Name { get; set; } = "";
    public double CurrentValue { get; set; }
    public bool IsPumpRequired { get; set; }
    public bool IsActive { get; set; } = true;

    public void CheckStatus()
    {
        if (CurrentValue < 0 || CurrentValue > 100)
        {
            Console.WriteLine("Ошибка датчика");  
        } 
        else if (CurrentValue < 30)
        {
            Console.WriteLine("Включить полив");
            IsPumpRequired = true;
        }
        else if (CurrentValue <=70)
        {
            Console.WriteLine("Влажность в норме");
            IsPumpRequired = false;
        }
        else if (CurrentValue >=90)
        {
            Console.WriteLine("ВНИМАНИЕ! Опасность затопления!");
            IsPumpRequired = false;
        }
        else 
        {
            Console.WriteLine("Слишком влажно");
            IsPumpRequired = false;
        }
    }
}

record CreateSensorRequest(string Name, double CurrentValue);
record UpdateSensorRequest(double CurrentValue);
record UpdateStatusRequest(bool IsActive);