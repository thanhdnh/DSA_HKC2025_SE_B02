using System.Collections;
internal class Program
{
    private static void Main(string[] args)
    {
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
            new int[2] { 3, 3 },//mảng 1c, độ dài 3x2
            new int[2] { 1, 1 }//chỉ số đầu mỗi chiều từ 1
        );

        for (int i = ar4.GetLowerBound(0);
                    i <= ar4.GetUpperBound(0); i++)
        {
            for (int j = ar5.GetLowerBound(1);
                    j <= ar5.GetUpperBound(1); j++)
            {
                int sum = 0;
                for (int k = ar4.GetLowerBound(0);
                    k <= ar4.GetUpperBound(1); k++)
                {
                    sum += (int)ar4.GetValue(i, k) *
                                (int)ar5.GetValue(k, j);
                }
                Result.SetValue(sum, i, j);
            }
        }

        Console.Clear();
        Array ar44 = Array.CreateInstance(typeof(int), 2, 2);
        for(int i=ar44.GetLowerBound(0); 
                    i<=ar44.GetUpperBound(0); i++)
            for(int j=ar44.GetLowerBound(1); 
                    j<=ar44.GetUpperBound(1); j++)
            {
                if (i <= j)
                    ar44.SetValue((int)ar4.GetValue(i, j), i, j);
                else
                    ar44.SetValue(0, i, j);
            }
            
    }
}