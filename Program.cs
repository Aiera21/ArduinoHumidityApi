var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/sensor", () =>
{
    HumiditySensor humiditySensor1 = new HumiditySensor();
    humiditySensor1.Name = "sigma1";
    humiditySensor1.CurrentValue = 101;
    humiditySensor1.CheckStatus();
    return humiditySensor1;
});

app.MapGet("/garden", () =>
{
    HumiditySensor humiditySensor2 = new HumiditySensor();
    humiditySensor2.Name = "sigma2";
    humiditySensor2.CurrentValue = 29;

    HumiditySensor humiditySensor3 = new HumiditySensor();
    humiditySensor3.Name = "sigma3";
    humiditySensor3.CurrentValue = 71;
    
    List<HumiditySensor> sensorList = new List<HumiditySensor>();
    sensorList.Add(humiditySensor2);
    sensorList.Add(humiditySensor3);

    foreach(HumiditySensor alfa in sensorList)
    {
        alfa.CheckStatus();
    }
    
    return sensorList;
});


app.Run();



class HumiditySensor
{
    public string Name { get; set; } = "";
    public double CurrentValue { get; set; }
    public bool IsPumpRequired { get; set; }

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