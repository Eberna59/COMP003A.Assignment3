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




        }
    }
}
