class Program
{
    static void Main(string[] args)
    {
        SimpleDataBase<int> sdb = new SimpleDataBase<int>();

        sdb.AddNewData(10);
        sdb.AddNewData(30);
        sdb.AddNewData(22);

        sdb.PrintAllData();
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