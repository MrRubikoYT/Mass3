Console.WriteLine("Сколько вы хотете элементов в масиве: ");
int d = Convert.ToInt32(Console.ReadLine());
int[] a = new int[d];
int n = 0;
int min = -1;
int max = 1;
Random r = new Random();
for (int i = 0; i < d; i++)
{
    a[i] = r.Next(-200, 200);
    if (a[i] < min)
    {
        min = a[i];
    }
    else if (a[i] > max)
    {
        max = a[i];
    }
}
Console.WriteLine("Минимальное число в массиве - " + min);
Console.WriteLine("Максимальное число в массиве - " + max);