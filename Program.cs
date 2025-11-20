namespace firstconsoleapp
{
    internal class Program
    {
        static List<string> tasks = new List<string>();
        static void Main(string[] args)
        {
            while (true)
            {
                ShowMenu();
                string menu_number = Console.ReadLine()!;
                switch (menu_number)
                {
                    case "1": Add_Tasks(); break;
                    case "2": View_Task(); break;
                    case "3": Delete_Task(); break;
                    case "4": return;
                    default: Console.WriteLine("Invalid choice"); break;
                }

            }
        }
        static void ShowMenu()
        {
            Console.WriteLine("Enter the menu you want to select(1, 2, 3, 4:)");
            Console.WriteLine("1. Add task");
            Console.WriteLine("2. View tasks");
            Console.WriteLine("3. Delete tasks");
            Console.WriteLine("4. Exit");
        }
        static void Add_Tasks()
        {
            Console.WriteLine("Enter your task");
            // let the task be string or null
            string? task = Console.ReadLine();
            if (task == null)
            {
                Console.WriteLine("No task was added");
            }
            else
            {
                // Adding a task to the list
                tasks.Add(task);
                Console.WriteLine("Task added successfully");
            }
        }
        static void View_Task()
        {
            Console.WriteLine("----------------All task---------------");
            if (tasks.Count == 0)
            {
                Console.WriteLine("No task is available");
            }
            else
            {
                for (int i = 0; i < tasks.Count; i++)
                {
                    // $ is usedb for string interpolation
                    Console.WriteLine($"{i + 1}. {tasks[i]}");

                }
            }
        }
        static void Delete_Task()
        {
            View_Task();
            Console.WriteLine("Enter the number you want to delete:");
            Console.WriteLine("If you want to delete all enter 0");

            //this part takes the input string which converts it to integer
            int choice = int.Parse(Console.ReadLine()!);
            if (choice <= tasks.Count && choice >= 1)
            {
                //deleting the applied task
                tasks.RemoveAt(choice - 1);
                Console.WriteLine("Task deleted successfully");
            }
            else if (choice == 0)
            {
                // for deleting all the task
                tasks.Clear();
                Console.WriteLine("All the task were deleted");
            }
            else
            {
                Console.WriteLine("The folling index doesnt exist");
            }

        }
    }
}
