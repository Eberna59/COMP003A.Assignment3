using System.Security.Cryptography.X509Certificates;

namespace COMP003A.Assignment3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Academic & Personal Readiness Evaluator ===");

            int currentYear = DateTime.Now.Year;
            Console.WriteLine("Current Year: " + currentYear);

            Console.Write("Enter your birth year: ");
            int birthYear = int.Parse(Console.ReadLine());

            int age = currentYear - birthYear;
            Console.WriteLine("\nCalculated Age: " + age);

            string ageCategory;

            if (age <  18)
            {
                ageCategory = "Child";
            }
            else if (age <= 67)
            {
                ageCategory = "Adult";
            }
            else
            {
                ageCategory = "Senior";
            }

            Console.WriteLine("Readiness Category: " + ageCategory + "\n");


            Console.Write("Do you have a valid ID? (yes/no): ");
            bool hasID = Console.ReadLine().ToLower() == "yes";

            Console.Write("Have you completed orientation? (yes/no): ");
            bool copletedOrientation = Console.ReadLine().ToLower() == "yes";

            string readinessStatus;


            if ((ageCategory == "Adult" || ageCategory == "Senior") && hasID)
            {
                if (copletedOrientation)
                {
                    readinessStatus = "Ready";
                }
                else
                {
                    readinessStatus = "Conditionally Ready";
                }
            }
            else
            {
                readinessStatus = "Not Ready";
            }

            Console.WriteLine("\nReadiness Status: " + readinessStatus + "\n");


            Console.WriteLine("Select a Guidance Option:");
            Console.WriteLine("1: Academic Planning");
            Console.WriteLine("2: Personal Planning");
            Console.WriteLine("3: Career Planning");
            Console.Write("Enter Choice: ");

            string choice = Console.ReadLine();

            Console.WriteLine("\nGuidance");

            switch (choice)
            {
                case "1":
                    Console.WriteLine("Schedule a metting with guidance counsler to plan classes.");
                    break;

                case "2": 
                    Console.WriteLine("Create a planner and manage time.");
                    break;

                case"3":
                    Console.WriteLine("Explore all career options and interships.");
                    break;

                default:
                    Console.WriteLine("Invalid Option. Please try again.");
                    break;
            }
           
            


        }
    }
}
