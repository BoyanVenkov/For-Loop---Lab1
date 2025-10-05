int num = int.Parse(Console.ReadLine());

int sum = 0;

for (int i = 1; i <= num; i++)
{
    if (i == num)
    {
        sum += i;
        Console.Write($"{i}");
        break;
    }
    sum += i;
    Console.Write($"{i}+");
}
Console.Write($"={sum}");