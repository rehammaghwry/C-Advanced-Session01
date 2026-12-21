using System;
using System.Collections.Generic;
using System.Text;

namespace C__Advanced_Session01
{
    internal class utility
    {
        public static void Swap<T>(ref T a, ref T b)
        {
            T temp = a;
            a = b;
            b = temp;
        }
        public static T FindMax<T>(T[] arr) where T : IComparable<T>
        {
            T max = arr[0];

            for (int i = 1; i < arr.Length; i++)
            {
                if (arr[i].CompareTo(max) > 0)
                    max = arr[i];
            }


            return max;
        }
    }
}

