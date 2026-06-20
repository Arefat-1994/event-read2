using System;
using System.IO;

public class Program
{
    public static void Main(string[] args)
    {
        string person = "Amir";   

        foreach (var line in File.ReadLines("log2.csv"))
        {
            
            if (line.StartsWith("Caller")) continue;

            string[] data = line.Split(',');

            string caller = data[0];
            string receiver = data[1];
            string date = data[2];
            string time = data[3];

            
            if (receiver.Equals(person, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine(
                    $"Caller: {caller} | Date: {date} | Time: {time}"
                );
            }
        }
    }
}
