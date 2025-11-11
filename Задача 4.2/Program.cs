
Console.Write("Введите число: ");
double y = Convert.ToDouble(Console.ReadLine());

double t;
t = Math.Pow(Math.Sin(y), 2);
double z = Math.Round(t, 2);
double p;
p = 1 - 2 * Math.Sin(Math.Pow(y, 2));
double k = Math.Round(p, 2);

if (y > 0)
{
    Console.WriteLine($"{z}.");
}
else
{
    Console.WriteLine($"{k}.");
}