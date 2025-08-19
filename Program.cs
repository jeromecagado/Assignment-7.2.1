namespace Assignment_7._2._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            int[] myArray = { 3, 5, 8, 9, 6, 2 };
            Console.WriteLine("Original Array: " + string.Join(", ", myArray));
            Console.WriteLine("Sorted Array: " + string.Join(", ", ShellSort(myArray)));
        }

        static int[] ShellSort(int[] array)
        {
            int gap = array.Length / 2;
            int i, j;
            while (gap > 0)
            {
                i = gap;
                while (i < array.Length)
                {
                    int temp = array[i]; // Element to be placed in the correct position. 
                    j = i - gap; // Index of the element to be compared with the temp element.
                    while (j >= 0 && array[j] > temp)
                    {
                        array[j + gap] = array[j]; // Shift the larger element to the right. 
                        j -= gap; // Move to the next element in the gap sequence. 
                    }
                    array[j + gap] = temp; // Place the temp element in its correct position.
                    i++; // Move to the next element in the array.
                }
                gap /= 2; // Reduce the gap for the next iteration.
            }
            return array; // Return the sorted array.

        }
    }
}
