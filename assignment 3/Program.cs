using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

class Program
{
    static int ReadInt()
    {
        string? s = Console.ReadLine();
        while (!int.TryParse(s, out int value))
        {
            s = Console.ReadLine();
        }
        return int.Parse(s);
    }

    static void Main()
    {
        Console.Write("Total number of values: ");
        int n = ReadInt();

        List<int> numbers = new List<int>();

        for (int i = 0; i < n; i++)
        {
            numbers.Add(ReadInt());
        }

        Console.Write("Enter number to search: ");
        int numToSearch = ReadInt();

        Task<double> meanTask = Task.Run(() =>
        {
            return numbers.Average();
        });

        Task<List<int>> sortTask = Task.Run(() =>
        {
            return numbers.OrderByDescending(x => x).ToList();
        });

        Task<int> countTask = meanTask.ContinueWith(task =>
        {
            double mean = task.Result;
            return numbers.Count(x => x <= mean);
        });

        Task<int> maxTask = sortTask.ContinueWith(task =>
        {
            return task.Result[0];
        });

        Task<int> minTask = sortTask.ContinueWith(task =>
        {
            return task.Result[task.Result.Count - 1];
        });

        Task<int> searchTask = sortTask.ContinueWith(task =>
        {
            return task.Result.IndexOf(numToSearch);
        });

        Task.WaitAll(meanTask, sortTask, countTask, maxTask, minTask, searchTask);

        List<int> sorted = sortTask.Result;

        Console.WriteLine("SortedArray: " + string.Join(" ", sorted));
        Console.WriteLine("Max: " + maxTask.Result);
        Console.WriteLine("Min: " + minTask.Result);
        Console.WriteLine();
        Console.WriteLine("Number of values less than mean: " + countTask.Result);
        Console.WriteLine("Index of " + numToSearch + " is : " + searchTask.Result + ".");
    }
}