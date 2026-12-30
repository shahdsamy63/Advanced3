using Microsoft.VisualBasic;
using System.Collections;
using System.Drawing;
using System.Reflection.Metadata;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Assignment3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Exercise 1
            List<int> grades = new List<int> { 85, 92, 78, 95, 88, 70, 100, 65 };

            Console.Write("grades >>>> ");
            foreach (int idx in grades) { Console.Write($"{idx} "); }
            Console.WriteLine();
            Console.WriteLine($"Count : {grades.Count}");
            Console.WriteLine($"First Grade : {grades[0]}");
            Console.WriteLine($"Last Grade :  {grades[(grades.Count) - 1]}");

            grades.Sort();
            Console.Write("Grades After Sorting >>>> ");
            foreach (int idx in grades) { Console.Write($"{idx} "); }
            Console.WriteLine();

            Console.WriteLine($"First Grade above 90 : {grades.Find(x => x > 90)}");

            List<int> failingGrades = grades.FindAll(x => x < 75);
            Console.Write($"Failing Grades >>>> ");
            foreach (int idx in failingGrades) { Console.Write($"{idx} "); }
            Console.WriteLine();

            grades.RemoveAll(x => x < 75);
            Console.Write("Grades After Removing Failing Grades >>>> ");
            foreach (int idx in grades) { Console.Write($"{idx} "); }
            Console.WriteLine();

            Console.WriteLine($"Any grade equals 100 : {grades.Contains(100)}");

            List<string> grades2 = new List<string>();
            for (int i = 0; i < grades.Count; i++)
            {
                grades2.Add("Grade : " + grades[i]);
            }
            Console.Write("grades2 >>>> ");
            foreach (string idx in grades2) { Console.Write($"{idx} "); }
            Console.WriteLine();
            Console.WriteLine("==============================================================");
            #endregion

            #region Exercise 2
            SortedDictionary<int, string> leaderboard = new SortedDictionary<int, string>();
            leaderboard.Add(500, "Ahmed");
            leaderboard.Add(200, "Sara");
            leaderboard.Add(800, "Ali");
            leaderboard.Add(350, "Mona");

            foreach (KeyValuePair<int, string> item in leaderboard)
            {
                Console.WriteLine($"Key : {item.Key}, Value : {item.Value}");
            }

            Console.WriteLine($"First Key : {leaderboard[200]}");
            Console.WriteLine($"score 500 exists? : {leaderboard.ContainsKey(500)}");

            leaderboard.TryGetValue(999, out string value);
            value = (string.IsNullOrEmpty(value)) ? "not found" : value;
            Console.WriteLine($"player with score 999 : {value}");

            leaderboard.Remove(200);
            foreach (KeyValuePair<int, string> item in leaderboard)
            {
                Console.WriteLine($"Key : {item.Key}, Value : {item.Value}");
            }

            Console.WriteLine("==============================================================");
            #endregion

            #region Exercise 3
            Dictionary<string, string> contacts = new()
            {
                {"yassin","012345"},
                {"ahmed","123456" },
                {"jana","023456" },
                {"hala","789546" }

            };
            contacts["shahd"] = "759654";

            try
            {
                contacts.Add("shahd", "456321");

            }
            catch (Exception ex) { Console.WriteLine($"exception : {ex.Message}"); }
            Console.WriteLine($"Adding with TryAdd {contacts.TryAdd("shahd", "456321")}");

            contacts.TryGetValue("rashwan", out value);
            value = (string.IsNullOrEmpty(value)) ? "not found" : value;
            Console.WriteLine($"search for a contact that doesn’t exist : {value}");

            contacts.TryGetValue("jj", out value);
            value = (string.IsNullOrEmpty(value)) ? "not found" : value;
            Console.WriteLine($"Get a contact with a fallback of Not Found: {value}");

            Console.Write("Contact Keys ");
            foreach (string contactKey in contacts.Keys)
            {
                Console.Write($"{contactKey} ");
            }
            Console.WriteLine();

            Console.Write("Contact Values ");
            foreach (string contactValue in contacts.Values)
            {
                Console.Write($"{contactValue} ");
            }

            Console.WriteLine();
            Console.WriteLine("==============================================================");
            #endregion

            #region Exercise 4
            HashSet<string> UniqueEmailValidator = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            UniqueEmailValidator.Add("ahmed@test.com");
            UniqueEmailValidator.Add("AHMED@test.com");
            UniqueEmailValidator.Add("sara@test.com");
            UniqueEmailValidator.Add("Sara@Test.Com");

            //2 because StringComparer.OrdinalIgnoreCase ignore case
            Console.WriteLine($"Count is {UniqueEmailValidator.Count}");

            HashSet<int> A = new() { 1,2,3,4,5};
            HashSet<int> B = new() { 4,5,6,7,8 };

            A.UnionWith(B);
            Console.Write($"UnionWith >>> ");
            foreach (int x in A) Console.Write($"{x},");

            //A.IntersectWith(B);
            //Console.Write($"IntersectWith >>> ");
            //foreach (int x in A) Console.Write($"{x},");

            //A.ExceptWith(B);
            //Console.Write($"ExceptWith >>> ");
            //foreach (int x in A) Console.Write($"{x},");

            Console.WriteLine();

            HashSet<int> C = new() { 1, 2 };
            Console.WriteLine($"IsSubsetOf : {C.IsSubsetOf(A)}");

            Console.WriteLine();
            Console.WriteLine("==============================================================");
            #endregion

            #region Exercise 5
            Queue<string> documents = new();
            documents.Enqueue("Report.pdf");
            documents.Enqueue("Invoice.pdf");
            documents.Enqueue("Letter.docx");
            documents.Enqueue("Resume.pdf");
            documents.Enqueue("Photo.jpg");

            Console.Write($"documents >>> ");
            foreach (string x in documents) Console.Write($"{x},");
            Console.WriteLine();

            Console.WriteLine($"Count is {documents.Count}");
            Console.WriteLine($"Front Item is {documents.Peek()}");

            while(documents.Count > 0)
            {
                string document = documents.Dequeue();
                Console.Write($"Printing: {document},");
            }
            Console.WriteLine();

            //it will return false instead of throwing
            bool flag =documents.TryDequeue(out value);
            Console.WriteLine(flag);
            Console.WriteLine(value);

            Console.WriteLine();
            Console.WriteLine("==============================================================");
            #endregion

            #region Exercise 6
            Stack<string> browser = new();
            browser.Push("google.com");
            browser.Push("github.com");
            browser.Push("stackoverflow.com");
            browser.Push("youtube.com");
            browser.Push("claude.ai");

            Console.WriteLine($"current page is {browser.Peek()}");

            Console.WriteLine($"back : {browser.Pop()}");
            Console.WriteLine($"back : {browser.Pop()}");
            Console.WriteLine($"back : {browser.Pop()}");

            Console.WriteLine($"current page is {browser.Peek()}");
            Console.WriteLine($"back : {browser.Pop()}");
            Console.WriteLine($"back : {browser.Pop()}");

            //it will return false instead of throwing
            flag = browser.TryPop(out value);
            Console.WriteLine(flag);
            Console.WriteLine(value);

            Console.WriteLine();
            Console.WriteLine("==============================================================");
            #endregion







        }
    }
}
