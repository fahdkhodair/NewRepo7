namespace task_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> numbers = new List<int>();
            char choose;
            do
            {
                Console.WriteLine("\np - Print numbers");
                Console.WriteLine("A - Add a number");
                Console.WriteLine("M - Display mean of the numbers");
                Console.WriteLine("S - Display the smallest number");
                Console.WriteLine("L - Display the largest number");
                Console.WriteLine("F - Search for a number in the list and if found display the index");
                Console.WriteLine("C - Clear the list");
                Console.WriteLine("Q - Quit");
                Console.WriteLine("\nEnter your choice: ");
                choose = Convert.ToChar(Console.ReadLine().ToUpper());
                switch (choose) {
                    case 'P':
                        if (numbers.Count == 0)
                        {
                            Console.WriteLine("[] - the list is empty");
                        }
                        else
                        {
                            Console.WriteLine("[ " + string.Join(", ", numbers) + " ]");
                        }
                        break;
                    case 'A':
                        Console.WriteLine("Enter an integer to add to the list: ");
                        int numToAdd = Convert.ToInt32(Console.ReadLine());
                        numbers.Add(numToAdd);
                        Console.WriteLine($"{numToAdd} added");
                        break;
                    case 'M':
                        if (numbers.Count == 0)
                        {
                            Console.WriteLine("Unable to calculate the mean - no data");
                        }
                        else
                        {
                            double mean = numbers.Average();
                            Console.WriteLine($"The mean is: {mean}");
                        }
                        break;
                    case 'S':
                        if (numbers.Count == 0)
                        {
                            Console.WriteLine("Unable to determine the smallest number - list is empty");
                        }
                        else
                        {
                            int smallest = numbers.Min();
                            Console.WriteLine($"The smallest number is: {smallest}");
                        }
                        break;
                    case 'L':
                        if (numbers.Count == 0)
                        {
                            Console.WriteLine("Unable to determine the largest number - list is empty");
                        }
                        else
                        {
                            int largest = numbers.Max();
                            Console.WriteLine($"The largest number is: {largest}");
                        }
                        break;
                    case 'F':
                        Console.WriteLine("Enter the number to search for: ");
                        int numToFind = Convert.ToInt32(Console.ReadLine());
                        int index = numbers.IndexOf(numToFind);
                        if (index != -1)
                        {
                            Console.WriteLine($"{numToFind} found at index {index}");
                        }
                        else
                        {
                            Console.WriteLine($"{numToFind} not found in the list");
                        }
                        break;
                    case 'C':
                        numbers.Clear();
                        Console.WriteLine("List cleared");
                        break;
                    case 'Q':
                        Console.WriteLine("Goodbye!");
                        break;
                }
            }while (choose != 'Q') ;
        }
    }
}
