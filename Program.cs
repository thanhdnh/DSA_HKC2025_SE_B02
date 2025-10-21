using System.Collections;
using System;
using System.Diagnostics;
public class Timing
{
    // Wall-clock timer
    private readonly Stopwatch _sw = new Stopwatch();
    // CPU time at process level (sum of all threads)
    private TimeSpan _cpuStart;
    private TimeSpan _cpuDuration;
    public Timing()
    {
        _cpuStart = new TimeSpan(0);
        _cpuDuration = new TimeSpan(0);
    }
    public void StopTime()
    {
        _cpuDuration = Process.GetCurrentProcess().TotalProcessorTime - _cpuStart;
        _sw.Stop();
    }
    public void startTime()
    {
        GC.Collect();
        GC.WaitForPendingFinalizers();
        _cpuStart = Process.GetCurrentProcess().TotalProcessorTime;
        _sw.Restart();
    }
    public TimeSpan Result()
    {
        // Return wall-clock elapsed
        return _sw.Elapsed;
    }
    public TimeSpan CpuResult()
    {
        return _cpuDuration;
    }
}
internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine($"Stopwatch: IsHighResolution={Stopwatch.IsHighResolution}, Frequency={Stopwatch.Frequency} ticks/sec");
        /*
        int[] a = new int[3] { 4, 2, 8 };
        a[2] = 7;

        int[,] b = new int[2, 2];
        b[0, 0] = 1; b[0, 1] = 5;
        b[1, 0] = 6; b[1, 1] = 10;

        int[][] c = new int[3][];
        for (int i = 0; i < c.Length; i++)
            c[i] = new int[2];
        c[1][1] = 99;
        */

        //int[] ar = new int[10];
        Array ar = Array.CreateInstance(
            typeof(int),
            10
        );
        //int value5 = (int)ar.GetValue(4);
        ar.SetValue(99, 2);//1st - giá trị, 2nd - chỉ số

        //float[] ar2 = new float[3, 2]
        Array ar2 = Array.CreateInstance(
            typeof(float),
            3,
            2
        );
        //value5 = (int)ar2.GetValue(1, 1);//ar2[1, 1]
        ar2.SetValue(99, 2, 1); //1st - giá trị, còn lại - chỉ số

        Array ar3 = Array.CreateInstance(
            typeof(int),
            new int[1] { 5 },//mảng 1c, độ dài 5
            new int[1] { 2 }//mảng 1c, chỉ số từ 2
        );//Mảng ar3[2], ar3[3],..., ar3[6]
        /*
        for (int i = ar3.GetLowerBound(0);
                    i <= ar3.GetUpperBound(0); i++)
        {
            int x = (new Random()).Next(1, 9);
            ar3.SetValue(x, i);
        }
        for (int i = ar3.GetLowerBound(0);
                    i <= ar3.GetUpperBound(0); i++)
            Console.Write($"{ar3.GetValue(i)}, ");
        */

        Console.Clear();
        Array ar4 = Array.CreateInstance(
            typeof(int),
            new int[2] { 3, 2 },//mảng 1c, độ dài 3x2
            new int[2] { 1, 1 }//chỉ số đầu mỗi chiều từ 1
        );
        Array ar5 = Array.CreateInstance(
            typeof(int),
            new int[2] { 2, 3 },//mảng 1c, độ dài 3x2
            new int[2] { 1, 1 }//chỉ số đầu mỗi chiều từ 1
        );
        for (int i = ar4.GetLowerBound(0);
                    i <= ar4.GetUpperBound(0); i++)
            for (int j = ar4.GetLowerBound(1);
                    j <= ar4.GetUpperBound(1); j++)
            {
                int x = (new Random()).Next(1, 10);
                ar4.SetValue(x, i, j);
            }
        for (int i = ar5.GetLowerBound(0);
                    i <= ar5.GetUpperBound(0); i++)
            for (int j = ar5.GetLowerBound(1);
                    j <= ar5.GetUpperBound(1); j++)
            {
                int x = (new Random()).Next(1, 10);
                ar5.SetValue(x, i, j);
            }
        Array Result = Array.CreateInstance(
            typeof(int),
            new int[2] { 3, 3 },// ma trận 3x3
            new int[2] { 1, 1 }// chỉ số đầu mỗi chiều từ 1
        );

        // Simple demo multiply (respecting lower bounds on k)
        for (int i = ar4.GetLowerBound(0);
                    i <= ar4.GetUpperBound(0); i++)
        {
            for (int j = ar5.GetLowerBound(1);
                    j <= ar5.GetUpperBound(1); j++)
            {
                int sum = 0;
                int commonLen = ar4.GetLength(1); // columns of ar4 == rows of ar5
                int aColLB = ar4.GetLowerBound(1);
                int bRowLB = ar5.GetLowerBound(0);
                for (int offset = 0; offset < commonLen; offset++)
                {
                    int kA = aColLB + offset;
                    int kB = bRowLB + offset;
                    sum += (int)ar4.GetValue(i, kA) * (int)ar5.GetValue(kB, j);
                }
                Result.SetValue(sum, i, j);
            }
        }

        //gen data
        ar4 = genValue_A(ar4);
        ar5 = genValue_A(ar5);
        //multiply matrix
        Timing t1 = new Timing();
        t1.startTime();
        Array Res = MultiMatrix(ar4, ar5);
    t1.StopTime();
    Console.WriteLine($"multiply: wall {t1.Result().TotalMilliseconds:F3} ms ({t1.Result().TotalMilliseconds * 1000:F0} µs), cpu {t1.CpuResult().TotalMilliseconds:F3} ms");
        PrintMatrix(Res);
        Array res = Array.CreateInstance(
            typeof(int),
            10,
            10
        );
        res = genValue(res);
        Timing t2 = new Timing();
        t2.startTime();
        res = upperTriangularMatrix(res);
    t2.StopTime();
    Console.WriteLine($"upper triangular: wall {t2.Result().TotalMilliseconds:F3} ms ({t2.Result().TotalMilliseconds * 1000:F0} µs), cpu {t2.CpuResult().TotalMilliseconds:F3} ms");
        

        // genArray
        Array bigArray = genArray();
        // sort array
        Timing t = new Timing();
        t.startTime();
        quickSort(ref bigArray, 0, bigArray.Length - 1);
    t.StopTime();
    Console.WriteLine($"sort: wall {t.Result().TotalMilliseconds:F3} ms ({t.Result().TotalMilliseconds * 1000:F0} µs), cpu {t.CpuResult().TotalMilliseconds:F3} ms");


    }


    
    static List<T> genValue_L<T>(List<T> arr) where T : struct
    {
        Random rnd = new Random();
        for (int i = 0; i < arr.Count; i++)
        {
            
            if (typeof(T) == typeof(int))
            {
                arr[i] = (T)(object)rnd.Next(1, 9);
            }
            else if (typeof(T) == typeof(double))
            {
                arr[i] = (T)(object)(rnd.NextDouble() * 8 + 1);
            }
            else if (typeof(T) == typeof(float))
            {
                arr[i] = (T)(object)(float)(rnd.NextDouble() * 8 + 1);
            }
        }
        return arr;
    }
    static ArrayList genValue_AL(ArrayList arr){
        Random rnd = new Random();
        for (int i = 0; i < arr.Count; i++)
        {
            arr[i] = rnd.Next(1, 9);
        }
        return arr;
    }
    
    static Array genValue(Array arr){
        Random rnd = new Random();
        for (int i = arr.GetLowerBound(0);
                    i <= arr.GetUpperBound(0); i++)
        {
            for (int j = arr.GetLowerBound(1);
                    j <= arr.GetUpperBound(1); j++)
            {
                int x = rnd.Next(1, 9);
                arr.SetValue(x, i, j);
            }
        }
        return arr;
    }
    
    static Array genValue_A(Array arr){
        Random rnd = new Random();
        for (int i = arr.GetLowerBound(0);
                    i <= arr.GetUpperBound(0); i++)
        {
            for (int j = arr.GetLowerBound(1);
                    j <= arr.GetUpperBound(1); j++)
            {
                int x = rnd.Next(1, 9);
                arr.SetValue(x, i, j);
            }
        }
        return arr;
    }

    static Array MultiMatrix(Array a, Array b){


        // safety check 
        if (a.GetLength(1) != b.GetLength(0))
            throw new ArgumentException("wrong dim");

        Array result = Array.CreateInstance(
            typeof(int),
            new int[2] { a.GetLength(0), b.GetLength(1) },
            new int[2] { a.GetLowerBound(0), b.GetLowerBound(1) }
        );

        int aRowLB = a.GetLowerBound(0);
        int aRowUB = a.GetUpperBound(0);
        int bColLB = b.GetLowerBound(1);
        int bColUB = b.GetUpperBound(1);
        int aColLB = a.GetLowerBound(1);
        int bRowLB = b.GetLowerBound(0);
        int commonLen = a.GetLength(1); 

        for (int i = aRowLB; i <= aRowUB; i++)
        {
            for (int j = bColLB; j <= bColUB; j++)
            {
                int sum = 0;
                
                for (int offset = 0; offset < commonLen; offset++)
                {
                    int kA = aColLB + offset;
                    int kB = bRowLB + offset;
                    sum += (int)a.GetValue(i, kA) * (int)b.GetValue(kB, j);
                }
                result.SetValue(sum, i, j);
            }
        }
        return result;
    }

    static Array upperTriangularMatrix(Array arr){
        for (int i = arr.GetLowerBound(0);
                    i <= arr.GetUpperBound(0); i++)
        {
            for (int j = arr.GetLowerBound(1);
                    j <= arr.GetUpperBound(1); j++)
            {
                if (i > j)
                    arr.SetValue(0, i, j);
            }
        }
        return arr;
    }

    static void PrintArray(Array arr)
    {
        for (int i = arr.GetLowerBound(0);
                    i <= arr.GetUpperBound(0); i++)
        {
            Console.Write($"{arr.GetValue(i)}, ");
        }
        Console.WriteLine();
    }

static void PrintMatrix(Array arr)
    {
        for (int i = arr.GetLowerBound(0);
                    i <= arr.GetUpperBound(0); i++)
        {
            for (int j = arr.GetLowerBound(1);
                    j <= arr.GetUpperBound(1); j++)
            {
                Console.Write($"{arr.GetValue(i, j)}\t");
            }
            Console.WriteLine();
        }
    }
static Array genArray(){
        Array ar = Array.CreateInstance(
            typeof(int),
            10000
        );
        Random rnd = new Random();
        for (int i = 0; i < 10000; i++)
            ar.SetValue(rnd.Next(-1000, 10000), i);
            
        return ar;
    }

    //  sort array (quick sort)

static void quickSort(ref Array arr, int left, int right)
    {
        int i = left, j = right;
        int pivot = (int)arr.GetValue((left + right) / 2);

        while (i <= j)
        {
            while ((int)arr.GetValue(i) < pivot)
                i++;
            while ((int)arr.GetValue(j) > pivot)
                j--;
            if (i <= j)
            {
                // swap
                int tmp = (int)arr.GetValue(i);
                arr.SetValue(arr.GetValue(j), i);
                arr.SetValue(tmp, j);

                i++;
                j--;
            }
        }

        // recursion
        if (left < j)
            quickSort(ref arr, left, j);
        if (i < right)
            quickSort(ref arr, i, right);
    }
static void quickSort(ref ArrayList arr, int left, int right)
    {
        int i = left, j = right;
        int pivot = (int)arr[(left + right) / 2]!;

        while (i <= j)
        {
            while ((int)arr[i]! < pivot)
                i++;
            while ((int)arr[j]! > pivot)
                j--;
            if (i <= j)
            {
                // swap
                object? tmp = arr[i];
                arr[i] = arr[j];
                arr[j] = tmp;

                i++;
                j--;
            }
        }

        // recursion
        if (left < j)
            quickSort(ref arr, left, j);
        if (i < right)
            quickSort(ref arr, i, right);
    }

static void quickSort<T>(ref List<T> arr, int left, int right) where T : IComparable<T>
    {
        int i = left, j = right;
        T pivot = arr[(left + right) / 2];

        while (i <= j)
        {
            while (arr[i].CompareTo(pivot) < 0)
                i++;
            while (arr[j].CompareTo(pivot) > 0)
                j--;
            if (i <= j)
            {
                // swap
                T tmp = arr[i];
                arr[i] = arr[j];
                arr[j] = tmp;

                i++;
                j--;
            }
        }

        // recursion
        if (left < j)
            quickSort(ref arr, left, j);
        if (i < right)
            quickSort(ref arr, i, right);
    }
}