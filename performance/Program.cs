

using System.Collections.Concurrent;

var numbers = new ConcurrentBag<int>();

Parallel.For(0, 10000, i =>
{
    numbers.Add(i);
});

Console.WriteLine($"Total ajouté : {numbers.Count}");