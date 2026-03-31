class Program
{
    static void Main(string[] args)
    {
        PemrosesData getMax = new PemrosesData();

        long n1 = 10;
        long n2 = 30;
        float n3 = 22.0f;

        getMax.DapatkanNilaiBesar<float>(n1, n2, n3);
    }
}

public class PemrosesData
{
    public void DapatkanNilaiBesar<T>(T nilai1, T nilai2, T nilai3)
    {
        dynamic n1 = nilai1;
        dynamic n2 = nilai2;
        dynamic n3 = nilai3;
        dynamic largest = n1;

        if (n1 > n2 && n1 > n3)
        {
            largest = n1;
        }
        if (n2 > n1 && n2 > n3)
        {
            largest = n2;
        }
        if (n3 > n1 && n3 > n2)
        {
            largest = n3;
        }

        Console.WriteLine($"Nilai Terbesar {largest}");
    }
}