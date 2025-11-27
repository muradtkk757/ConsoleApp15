namespace ConsoleApp15
{
    internal class Program
    {
        private static Student[] students = new Student[11];
        private static int _count = 0;

        static void Main(string[] args)
        {
            string command;

            Console.WriteLine("--- Student Management System ---");

            do
            {
                PrintMenu();
                Console.Write("Choose (1-5): ");
                command = Console.ReadLine();

                if (command == "1")
                {
                    AddStudent();
                }
                else if (command == "2")
                {
                    ViewAllStudents();
                }
                else if (command == "3")
                {
                    UpdateStudent();
                }
                else if (command == "4")
                {
                    DeleteStudent();
                }
                else if (command == "5")
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Choose between 1-5!");
                }

                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();

            } while (true);

            Console.WriteLine("Exiting...");
        }

        private static void AddStudent()
        {
            if (_count >= students.Length)
            {
                Console.WriteLine("Max student limit reached!");
                return;
            }

            Console.Write("Enter student name: ");
            var name = Console.ReadLine();

            Console.Write("Enter student age: ");
            if (!int.TryParse(Console.ReadLine(), out int age))
            {
                Console.WriteLine("Invalid age!");
                return;
            }

            Console.Write("Enter student grade (A, B, C...): ");
            if (!char.TryParse(Console.ReadLine(), out char grade))
            {
                Console.WriteLine("Invalid grade!");
                return;
            }

            students[_count] = new Student(name, age, grade);
            _count++;

            Console.WriteLine($"{name} added successfully.");
        }

        private static void ViewAllStudents()
        {
            Console.WriteLine("---- All Students ----");

            if (_count == 0)
            {
                Console.WriteLine("No students found.");
                return;
            }

            for (int i = 0; i < _count; i++)
            {
                Console.WriteLine($"ID: {i + 1} | {students[i]}");
            }
        }

        private static void UpdateStudent()
        {
            Console.WriteLine("---- Update Student ----");
            Console.Write("Enter ID (1-99): ");

            if (int.TryParse(Console.ReadLine(), out int id) && id > 0 && id <= _count)
            {
                int index = id - 1;

                Console.WriteLine($"Current info: {students[index]}");

                Console.Write("New name (leave empty to skip): ");
                var newName = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(newName))
                {
                    students[index].Name = newName;
                }

                Console.Write("New age (leave empty to skip): ");
                var newAgeStr = Console.ReadLine();
                if (int.TryParse(newAgeStr, out int newAge))
                {
                    students[index].Age = newAge;
                }

                Console.Write("New grade (leave empty to skip): ");
                var newGradeStr = Console.ReadLine();
                if (char.TryParse(newGradeStr, out char newGrade))
                {
                    students[index].Grade = newGrade;
                }

                Console.WriteLine($"Student {id} updated.");
            }
            else
            {
                Console.WriteLine("Invalid ID!");
            }
        }

        private static void DeleteStudent()
        {
            Console.WriteLine("---- Delete Student ----");
            Console.Write("Enter ID: ");

            if (int.TryParse(Console.ReadLine(), out int id) && id > 0 && id <= _count)
            {
                int index = id - 1;

                Console.WriteLine($"Deleting: {students[index]}");

                for (int i = index; i < _count - 1; i++)
                {
                    students[i] = students[i + 1];
                }

                students[_count - 1] = null;
                _count--;

                Console.WriteLine($"Student {id} deleted.");
            }
            else
            {
                Console.WriteLine("Invalid ID!");
            }
        }

        private static void PrintMenu()
        {
            Console.WriteLine("1.Add Student");
            Console.WriteLine("2.View All Students");
            Console.WriteLine("3.Update Student");
            Console.WriteLine("4.Delete Student");
            Console.WriteLine("5.Exit");
        }
    }
}
