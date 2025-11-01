int[] array = { 2,9,5,10,3,4,1,7 };
int sum = 0, count = 0;

foreach (int n in array)
{
    sum += n;
    count++;
}

double average = (double)sum / count;

Console.WriteLine($"average of array is :{average}");
Console.WriteLine("the elements greater than the average are:");
foreach (int n in array)
{
    if (n > average)
        Console.WriteLine(n);
}