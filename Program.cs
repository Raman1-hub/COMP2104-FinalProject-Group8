using System;

namespace CSProjectGroup8
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter patient details below:");

            Console.Write("First Name: ");
            string firstName = Console.ReadLine();

            Console.Write("Last Name: ");
            string lastName = Console.ReadLine();

            Console.Write("Weight in kilograms (e.g. 70.5): ");
            double weight;
            while (!double.TryParse(Console.ReadLine(), out weight) || weight <= 0)
            {
                Console.WriteLine("Invalid input. Please enter a positive numeric value for weight.");
                Console.Write("Weight in kilograms: ");
            }

            Console.Write("Height in centimeters (e.g. 175): ");
            double height;
            while (!double.TryParse(Console.ReadLine(), out height) || height <= 0)
            {
                Console.WriteLine("Invalid input. Please enter a positive numeric value for height.");
                Console.Write("Height in centimeters: ");
            }

            Console.Write("Systolic blood pressure (upper number, e.g. 120): ");
            int systolic;
            while (!int.TryParse(Console.ReadLine(), out systolic) || systolic <= 0)
            {
                Console.WriteLine("Invalid input. Please enter a positive integer for systolic pressure.");
                Console.Write("Systolic blood pressure: ");
            }

            Console.Write("Diastolic blood pressure (lower number, e.g. 80): ");
            int diastolic;
            while (!int.TryParse(Console.ReadLine(), out diastolic) || diastolic <= 0)
            {
                Console.WriteLine("Invalid input. Please enter a positive integer for diastolic pressure.");
                Console.Write("Diastolic blood pressure: ");
            }

            // Create Patient object using inputs
            Patient patient = new Patient(firstName, lastName, weight, height);

            Console.WriteLine("\nPatient health report:\n");

            // Call method to print patient info
            patient.PrintPatientInfo(systolic, diastolic);

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}
