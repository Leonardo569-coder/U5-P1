
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace U5_P1
{
    class SortingExamples
    {
        // ---------------- INSERTION SORT ----------------
        static void InsertionSort(int[] arr)
        {
            for (int i = 1; i < arr.Length; i++)
            {
                int key = arr[i];
                int j = i - 1;

                while (j >= 0 && arr[j] > key)
                {
                    arr[j + 1] = arr[j];
                    j--;
                }
                arr[j + 1] = key;
            }
        }

        // ---------------- QUICK SORT ----------------
        static void QuickSort(int[] arr, int low, int high)
        {
            if (low < high)
            {
                int pi = Partition(arr, low, high);
                QuickSort(arr, low, pi - 1);
                QuickSort(arr, pi + 1, high);
            }
        }

        static int Partition(int[] arr, int low, int high)
        {
            int pivot = arr[high];
            int i = low - 1;

            for (int j = low; j < high; j++)
            {
                if (arr[j] < pivot)
                {
                    i++;
                    Swap(arr, i, j);
                }
            }
            Swap(arr, i + 1, high);
            return i + 1;
        }

        // ---------------- MERGE SORT ----------------
        static void MergeSort(int[] arr)
        {
            if (arr.Length <= 1)
                return;

            int mid = arr.Length / 2;
            int[] left = new int[mid];
            int[] right = new int[arr.Length - mid];

            Array.Copy(arr, 0, left, 0, mid);
            Array.Copy(arr, mid, right, 0, arr.Length - mid);

            MergeSort(left);
            MergeSort(right);
            Merge(arr, left, right);
        }

        static void Merge(int[] arr, int[] left, int[] right)
        {
            int i = 0, j = 0, k = 0;

            while (i < left.Length && j < right.Length)
            {
                if (left[i] < right[j])
                    arr[k++] = left[i++];
                else
                    arr[k++] = right[j++];
            }

            while (i < left.Length)
                arr[k++] = left[i++];

            while (j < right.Length)
                arr[k++] = right[j++];
        }

        // ---------------- UTILS ----------------
        static void Swap(int[] arr, int i, int j)
        {
            int temp = arr[i];
            arr[i] = arr[j];
            arr[j] = temp;
        }

        static void PrintArray(string title, int[] arr)
        {
            Console.WriteLine(title);
            foreach (int x in arr)
                Console.Write(x + " ");
            Console.WriteLine("\n");
        }
        static void Main(string[] args)
        {
            int[] grades = { 70, 85, 60, 90, 75 };
            int[] prices = { 450, 120, 780, 300, 250 };
            int[] records = { 45, 12, 89, 34, 67, 10 };

            // Insertion Sort
            PrintArray("Student Grades (Original):", grades);
            InsertionSort(grades);
            PrintArray("Student Grades (Insertion Sort):", grades);

            // Quick Sort
            PrintArray("Product Prices (Original):", prices);
            QuickSort(prices, 0, prices.Length - 1);
            PrintArray("Product Prices (Quick Sort):", prices);

            // Merge Sort
            PrintArray("Numeric Records (Original):", records);
            MergeSort(records);
            PrintArray("Numeric Records (Merge Sort):", records);

            Console.ReadKey();
        }
    }
}
