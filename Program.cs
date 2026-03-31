class Program
{
    static void Main(string[] args)
    {
        PemrosesData getMax = new PemrosesData();

        long n1 = 10;
        long n2 = 30;
        float n3 = 22.0f;

        getMax.DapatkanNilaiBesar<float>(n1, n2, n3);

        SimpleDataBase<int> sdb = new SimpleDataBase<int>();

        sdb.AddNewData(10);
        sdb.AddNewData(30);
        sdb.AddNewData(22);

        sdb.PrintAllData();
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

class SimpleDataBase<T>
{
    List<T> storageDate = new List<T>();
    List<DateTime> inputDates = new List<DateTime>();

    public SimpleDataBase()
    {
        storageDate = new List<T>();
    }

    public void AddNewData(T data)
    {
        storageDate.Add(data);
        inputDates.Add(DateTime.Now);
    }

    public void PrintAllData()
    {
        for (int i = 0; i < storageDate.Count; i++)
        {
            Console.WriteLine($"Data {i + 1} berisi: {storageDate[i]}, yang di simpan pada waktu UTS: {inputDates[i]}");
        }
    }
}