#region Purpose
// Times one measured operation and counts its allocated bytes, and prints the results as markdown rows.
#endregion

#region Design
// Each sample warms up, then runs the operation Iterations times. Time is the median and the minimum
// over the iterations; allocation is GC.GetTotalAllocatedBytes(precise) around one iteration, which
// counts every thread, so a concurrent driver cannot hide work. "per op" divides by the operation
// count the caller passes (usings, parameters, trees), so rows with different sizes compare.
#endregion

namespace TimeWarp.SourceGenerators.HotPaths;

internal sealed record Sample(string Name, int Operations, double MedianMs, double MinMs, long AllocatedBytes)
{
  public double NanosecondsPerOperation => MedianMs * 1_000_000 / Math.Max(1, Operations);

  public double BytesPerOperation => (double)AllocatedBytes / Math.Max(1, Operations);
}

internal static class Measurement
{
  public static int Iterations { get; set; } = 15;

  public static int WarmUps { get; set; } = 3;

  public static Sample Run(string name, int operations, Action body)
  {
    for (int warmUp = 0; warmUp < WarmUps; warmUp++) body();

    double[] times = new double[Iterations];
    long allocated = long.MaxValue;
    for (int iteration = 0; iteration < Iterations; iteration++)
    {
      long before = GC.GetTotalAllocatedBytes(precise: true);
      long start = Stopwatch.GetTimestamp();
      body();
      times[iteration] = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
      long after = GC.GetTotalAllocatedBytes(precise: true);
      allocated = Math.Min(allocated, after - before);
    }

    Array.Sort(times);
    return new Sample(name, operations, times[times.Length / 2], times[0], allocated);
  }

  public static void Table(string title, IEnumerable<Sample> samples)
  {
    Output.WriteLine($"\n#### {title}\n");
    Output.WriteLine("| Case | Ops | Median ms | Min ms | Allocated | ns/op | B/op |");
    Output.WriteLine("|---|---:|---:|---:|---:|---:|---:|");
    foreach (Sample sample in samples)
    {
      Output.WriteLine(string.Create(
        CultureInfo.InvariantCulture,
        $"| {sample.Name} | {sample.Operations} | {sample.MedianMs:F3} | {sample.MinMs:F3} | {sample.AllocatedBytes:N0} | {sample.NanosecondsPerOperation:F0} | {sample.BytesPerOperation:F0} |"));
    }
  }

  public static void Line(string text) => Output.WriteLine(text);
}
