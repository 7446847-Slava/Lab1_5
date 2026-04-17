#nullable disable
using System;
using System.Collections.Generic;

namespace Lab1_5
{
    public class Student
    {
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public int Course { get; set; }
        public string Group { get; set; }
        public string City { get; set; }

        public Student(string lastName, string firstName, int course, string group, string city)
        {
            LastName = lastName;
            FirstName = firstName;
            Course = course;
            Group = group;
            City = city;
        }

        public void PrintRow()
        {
            Console.WriteLine(string.Format("{0,-15} | {1,-10} | {2,-4} | {3,-8} | {4,-15}", LastName, FirstName, Course, Group, City));
        }
    }

    public class TreeNode
    {
        public Student Data { get; set; }
        public TreeNode Left { get; set; }
        public TreeNode Right { get; set; }
        public int Size { get; set; } 

        public TreeNode(Student data)
        {
            Data = data;
            Left = null;
            Right = null;
            Size = 1;
        }
    }

    class Program
    {
        static Random rnd = new Random();

        static void PrintArray(Student[] arr, int count)
        {
            Console.WriteLine(new string('-', 62));
            Console.WriteLine(string.Format("{0,-15} | {1,-10} | {2,-4} | {3,-8} | {4,-15}", "Прізвище", "Ім'я", "Курс", "Група", "Місто"));
            Console.WriteLine(new string('-', 62));
            for (int i = 0; i < count; i++)
            {
                arr[i].PrintRow();
            }
            Console.WriteLine(new string('-', 62));
        }

        static void SortByLastName(Student[] arr, int count)
        {
            for (int i = 0; i < count - 1; i++)
            {
                for (int j = 0; j < count - i - 1; j++)
                {
                    if (string.Compare(arr[j].LastName, arr[j + 1].LastName, StringComparison.OrdinalIgnoreCase) > 0)
                    {
                        Student temp = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = temp;
                    }
                }
            }
        }

        static Student BinarySearch(Student[] arr, int count, string targetLastName)
        {
            int left = 0;
            int right = count - 1;

            while (left <= right)
            {
                int mid = left + (right - left) / 2;
                int cmp = string.Compare(arr[mid].LastName, targetLastName, StringComparison.OrdinalIgnoreCase);

                if (cmp == 0) return arr[mid];
                if (cmp < 0) left = mid + 1;
                else right = mid - 1;
            }
            return null;
        }

        static int DeleteStudent(Student[] arr, int count, Student target)
        {
            int indexToDelete = -1;
            for (int i = 0; i < count; i++)
            {
                if (arr[i] == target)
                {
                    indexToDelete = i;
                    break;
                }
            }

            if (indexToDelete != -1)
            {
                for (int i = indexToDelete; i < count - 1; i++)
                {
                    arr[i] = arr[i + 1];
                }
                arr[count - 1] = null;
                return count - 1;
            }
            return count;
        }

        static int GetSize(TreeNode node) => node == null ? 0 : node.Size;

        static void FixSize(TreeNode node)
        {
            if (node != null)
                node.Size = GetSize(node.Left) + GetSize(node.Right) + 1;
        }

        static TreeNode RotateRight(TreeNode p)
        {
            TreeNode q = p.Left;
            p.Left = q.Right;
            q.Right = p;
            FixSize(p);
            FixSize(q);
            return q;
        }

        static TreeNode RotateLeft(TreeNode q)
        {
            TreeNode p = q.Right;
            q.Right = p.Left;
            p.Left = q;
            FixSize(q);
            FixSize(p);
            return p;
        }

        static TreeNode InsertRoot(TreeNode node, Student data)
        {
            if (node == null) return new TreeNode(data);

            if (string.Compare(data.City, node.Data.City, StringComparison.OrdinalIgnoreCase) < 0)
            {
                node.Left = InsertRoot(node.Left, data);
                node = RotateRight(node);
            }
            else
            {
                node.Right = InsertRoot(node.Right, data);
                node = RotateLeft(node);
            }
            return node;
        }

        static TreeNode InsertRandomized(TreeNode node, Student data)
        {
            if (node == null) return new TreeNode(data);

            if (rnd.Next(GetSize(node) + 1) == 0)
            {
                return InsertRoot(node, data);
            }

            if (string.Compare(data.City, node.Data.City, StringComparison.OrdinalIgnoreCase) < 0)
                node.Left = InsertRandomized(node.Left, data);
            else
                node.Right = InsertRandomized(node.Right, data);

            FixSize(node);
            return node;
        }

        static TreeNode SearchBST(TreeNode node, string targetCity)
        {
            if (node == null) return null;

            int cmp = string.Compare(targetCity, node.Data.City, StringComparison.OrdinalIgnoreCase);
            if (cmp == 0) return node;
            if (cmp < 0) return SearchBST(node.Left, targetCity);
            return SearchBST(node.Right, targetCity);
        }

        static void PrintBFS(TreeNode root)
        {
            if (root == null)
            {
                Console.WriteLine("[Дерево порожнє]");
                return;
            }

            Queue<TreeNode> queue = new Queue<TreeNode>();
            queue.Enqueue(root);

            while (queue.Count > 0)
            {
                TreeNode current = queue.Dequeue();
                Console.Write($"[{current.Data.City} ({current.Data.LastName})] ");

                if (current.Left != null) queue.Enqueue(current.Left);
                if (current.Right != null) queue.Enqueue(current.Right);
            }
            Console.WriteLine();
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            int studentCount = 20;
            Student[] students = new Student[25]; 

            students[0] = new Student("Яковенко", "Іван", 1, "СЕ-101", "Київ");
            students[1] = new Student("Шевченко", "Марія", 2, "СЕ-201", "Львів");
            students[2] = new Student("Ткаченко", "Анна", 1, "СЕ-101", "Донецьк");
            students[3] = new Student("Сидорова", "Олена", 3, "СЕ-301", "Одеса");
            students[4] = new Student("Петров", "Олег", 2, "СЕ-201", "Донецьк");
            students[5] = new Student("Мельник", "Дмитро", 1, "СЕ-101", "Харків");
            students[6] = new Student("Коваленко", "Юлія", 4, "СЕ-401", "Дніпро");
            students[7] = new Student("Лисенко", "Дарина", 1, "СЕ-101", "Київ");
            students[8] = new Student("Кравченко", "Ігор", 2, "СЕ-201", "Львів");
            students[9] = new Student("Бойко", "Максим", 3, "СЕ-301", "Одеса");
            students[10] = new Student("Діхтяренко", "Вячеслав", 2, "СЕ-201", "Київ");
            students[11] = new Student("Олійник", "Віталій", 4, "СЕ-401", "Донецьк");
            students[12] = new Student("Павленко", "Оксана", 1, "СЕ-101", "Дніпро");
            students[13] = new Student("Поліщук", "Сергій", 2, "СЕ-201", "Харків");
            students[14] = new Student("Руденко", "Аліна", 3, "СЕ-301", "Київ");
            students[15] = new Student("Савченко", "Микола", 1, "СЕ-101", "Одеса");
            students[16] = new Student("Титаренко", "Тетяна", 2, "СЕ-201", "Львів");
            students[17] = new Student("Харченко", "Євген", 4, "СЕ-401", "Київ");
            students[18] = new Student("Хоменко", "Катерина", 3, "СЕ-301", "Дніпро");
            students[19] = new Student("Мороз", "Андрій", 1, "СЕ-101", "Харків");

            Console.WriteLine("=== РІВЕНЬ 1: Бінарний пошук та видалення ===");
            Console.WriteLine("Початковий (неупорядкований) масив:");
            PrintArray(students, studentCount);

            SortByLastName(students, studentCount);
            Console.WriteLine("\nВідсортований за прізвищем масив (для бінарного пошуку):");
            PrintArray(students, studentCount);

            string searchLastName = "Олійник"; 
            Console.WriteLine($"\nШукаємо студента з прізвищем '{searchLastName}'...");
            
            Student foundStudent = BinarySearch(students, studentCount, searchLastName);
            
            if (foundStudent != null)
            {
                Console.WriteLine($"Студента знайдено: {foundStudent.LastName}, місто: {foundStudent.City}");
                if (foundStudent.City == "Донецьк")
                {
                    Console.WriteLine("Умова виконується (місто Донецьк). Видаляємо...");
                    studentCount = DeleteStudent(students, studentCount, foundStudent);
                }
                else
                {
                    Console.WriteLine("Студент не проживає у Донецьку. Видалення скасовано.");
                }
            }
            else
            {
                Console.WriteLine("Студента не знайдено.");
            }

            Console.WriteLine("\nМасив після операції видалення:");
            PrintArray(students, studentCount);

            Console.WriteLine("\n\n=== РІВЕНЬ 2: BST-дерево (Вставка в корінь + ротації) ===");
            TreeNode rootLvl2 = null;
            
            for (int i = 0; i < 6; i++)
            {
                Console.WriteLine($"Додаємо: {students[i].City} ({students[i].LastName})");
                rootLvl2 = InsertRoot(rootLvl2, students[i]);
                Console.Write("Обхід у ширину (BFS): ");
                PrintBFS(rootLvl2);
            }

            string searchCity = "Київ";
            Console.WriteLine($"\nПошук вузла за ключем (місто '{searchCity}'):");
            TreeNode foundLvl2 = SearchBST(rootLvl2, searchCity);
            if (foundLvl2 != null) Console.WriteLine($"Знайдено: {foundLvl2.Data.LastName} з міста {foundLvl2.Data.City}");
            else Console.WriteLine("Не знайдено.");

            Console.WriteLine("\n\n=== РІВЕНЬ 3: BST-дерево (Рандомізація балансування) ===");
            TreeNode rootLvl3 = null;
            for (int i = 0; i < 6; i++)
            {
                Console.WriteLine($"Додаємо: {students[i].City} ({students[i].LastName})");
                rootLvl3 = InsertRandomized(rootLvl3, students[i]);
                Console.Write("Обхід у ширину (BFS): ");
                PrintBFS(rootLvl3);
            }

            Console.WriteLine($"\nПошук вузла за ключем (місто '{searchCity}'):");
            TreeNode foundLvl3 = SearchBST(rootLvl3, searchCity);
            if (foundLvl3 != null) Console.WriteLine($"Знайдено: {foundLvl3.Data.LastName} з міста {foundLvl3.Data.City}");
            else Console.WriteLine("Не знайдено.");
        }
    }
}