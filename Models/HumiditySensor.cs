namespace Models;

public class HumiditySensor
{
    public int Id { get; set; }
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