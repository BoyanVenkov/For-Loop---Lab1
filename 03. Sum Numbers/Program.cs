int input = int.Parse(Console.ReadLine());

double total = 0;

for (int i = 1; i <= input; i++)
{
    double input2 = double.Parse(Console.ReadLine());
    total += input2;

}
Console.WriteLine(total);