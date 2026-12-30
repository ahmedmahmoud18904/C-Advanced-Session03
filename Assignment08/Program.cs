using System;
using System.Collections.Generic;

namespace Assignment08
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Exercise 1

            Console.WriteLine("===== Exercise 1: Student Grade Manager =====");

            List<int> grades = new List<int>() { 85, 92, 78, 95, 88, 70, 100, 65 };

            Console.WriteLine($"Grades: {string.Join(", ", grades)}");
            Console.WriteLine($"Count: {grades.Count}");
            Console.WriteLine($"First Grade: {grades[0]}");
            Console.WriteLine($"Last Grade: {grades[grades.Count - 1]}");

            grades.Sort();
            Console.WriteLine($"Sorted Grades: {string.Join(", ", grades)}");

            int firstAbove90 = grades.Find(g => g > 90);
            Console.WriteLine($"First Grade Above 90: {firstAbove90}");

            List<int> failingGrades = grades.FindAll(g => g < 75);
            Console.WriteLine($"Failing Grades: {string.Join(", ", failingGrades)}");

            foreach (int grade in failingGrades)
                grades.Remove(grade);
            Console.WriteLine($"After Removing Failing Grades: {string.Join(", ", grades)}");

            bool has100 = grades.Contains(100);
            Console.WriteLine($"Any Grade Equals 100: {has100}");

            List<string> gradeLabels = new List<string>();
            foreach (int grade in grades)
                gradeLabels.Add($"Grade: {grade}");
            foreach (string label in gradeLabels)
                Console.WriteLine(label);

            #endregion

            #region Exercise 2

            Console.WriteLine();
            Console.WriteLine("===== Exercise 2: Leaderboard =====");

            SortedDictionary<int, string> leaderboard = new SortedDictionary<int, string>();
            leaderboard.Add(500, "Ahmed");
            leaderboard.Add(200, "Sara");
            leaderboard.Add(800, "Ali");
            leaderboard.Add(350, "Mona");

            foreach (KeyValuePair<int, string> entry in leaderboard)
                Console.WriteLine($"{entry.Key} = {entry.Value}");

            foreach (KeyValuePair<int, string> entry in leaderboard)
            {
                Console.WriteLine($"First Key: {entry.Key}, First Value: {entry.Value}");
                break;
            }

            Console.WriteLine($"Score 500 Exists: {leaderboard.ContainsKey(500)}");

            if (leaderboard.TryGetValue(999, out string? player))
                Console.WriteLine($"Player With Score 999: {player}");
            else
                Console.WriteLine("Score 999 Not Found");

            leaderboard.Remove(200);
            Console.WriteLine("After Removing Score 200:");
            foreach (KeyValuePair<int, string> entry in leaderboard)
                Console.WriteLine($"{entry.Key} = {entry.Value}");

            #endregion

            #region Exercise 3

            Console.WriteLine();
            Console.WriteLine("===== Exercise 3: Phone Book =====");

            Dictionary<string, string> phoneBook = new Dictionary<string, string>()
            {
                { "Ahmed", "01012345678" },
                { "Sara", "01123456789" },
                { "Omar", "01234567890" },
                { "Mona", "01545678901" }
            };

            phoneBook["Ali"] = "01098765432";
            Console.WriteLine($"Added Ali: {phoneBook["Ali"]}");

            try
            {
                phoneBook.Add("Ahmed", "01000000000");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

            bool added = phoneBook.TryAdd("Sara", "01100000000");
            Console.WriteLine($"TryAdd Sara Succeeded: {added}");

            if (phoneBook.TryGetValue("Khaled", out string? phone))
                Console.WriteLine($"Khaled: {phone}");
            else
                Console.WriteLine("Khaled Not Found In Phone Book");

            string contact = phoneBook.GetValueOrDefault("Youssef", "Not Found");
            Console.WriteLine($"Youssef: {contact}");

            Console.WriteLine($"Keys: {string.Join(", ", phoneBook.Keys)}");
            Console.WriteLine($"Values: {string.Join(", ", phoneBook.Values)}");

            #endregion

            #region Exercise 4

            Console.WriteLine();
            Console.WriteLine("===== Exercise 4: Unique Email Validator =====");

            HashSet<string> emails = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            emails.Add("ahmed@test.com");
            emails.Add("AHMED@test.com");
            emails.Add("sara@test.com");
            emails.Add("Sara@Test.Com");

            Console.WriteLine($"Emails Count: {emails.Count}");
            Console.WriteLine("Only 2 are stored because the comparer is case-insensitive,");
            Console.WriteLine("so \"AHMED@test.com\" and \"Sara@Test.Com\" are considered duplicates and ignored.");

            HashSet<int> setA = new HashSet<int>() { 1, 2, 3, 4, 5 };
            HashSet<int> setB = new HashSet<int>() { 4, 5, 6, 7, 8 };

            HashSet<int> union = new HashSet<int>(setA);
            union.UnionWith(setB);
            Console.WriteLine($"UnionWith: {string.Join(", ", union)}");

            HashSet<int> intersect = new HashSet<int>(setA);
            intersect.IntersectWith(setB);
            Console.WriteLine($"IntersectWith: {string.Join(", ", intersect)}");

            HashSet<int> except = new HashSet<int>(setA);
            except.ExceptWith(setB);
            Console.WriteLine($"ExceptWith: {string.Join(", ", except)}");

            HashSet<int> subset = new HashSet<int>() { 1, 2 };
            Console.WriteLine($"{{1, 2}} Is Subset Of Set A: {subset.IsSubsetOf(setA)}");

            #endregion

            #region Exercise 5

            Console.WriteLine();
            Console.WriteLine("===== Exercise 5: Print Queue Simulator =====");

            Queue<string> printQueue = new Queue<string>();
            printQueue.Enqueue("Report.pdf");
            printQueue.Enqueue("Invoice.pdf");
            printQueue.Enqueue("Letter.docx");
            printQueue.Enqueue("Resume.pdf");
            printQueue.Enqueue("Photo.jpg");

            Console.WriteLine($"Queue: {string.Join(", ", printQueue)}");
            Console.WriteLine($"Count: {printQueue.Count}");

            Console.WriteLine($"Next To Print: {printQueue.Peek()}");

            while (printQueue.Count > 0)
            {
                string document = printQueue.Dequeue();
                Console.WriteLine($"Printing: {document}");
            }

            if (printQueue.TryDequeue(out string? nextDocument))
                Console.WriteLine($"Printing: {nextDocument}");
            else
                Console.WriteLine("TryDequeue returned false: the queue is empty, no exception thrown");

            #endregion

            #region Exercise 6

            Console.WriteLine();
            Console.WriteLine("===== Exercise 6: Browser History (Undo) =====");

            Stack<string> history = new Stack<string>();
            history.Push("google.com");
            history.Push("github.com");
            history.Push("stackoverflow.com");
            history.Push("youtube.com");
            history.Push("claude.ai");

            Console.WriteLine($"Current Page: {history.Peek()}");

            for (int i = 0; i < 3; i++)
            {
                string leftPage = history.Pop();
                Console.WriteLine($"Back: Leaving {leftPage}");
            }

            Console.WriteLine($"Current Page After Going Back: {history.Peek()}");

            history.Clear();
            if (history.TryPop(out string? page))
                Console.WriteLine($"Popped: {page}");
            else
                Console.WriteLine("TryPop returned false: the stack is empty, no exception thrown");

            #endregion
        }
    }
}
