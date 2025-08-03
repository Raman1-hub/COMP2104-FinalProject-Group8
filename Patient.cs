using System;

namespace CSProjectGroup8
{
    public class Patient
    {
        // Private fields
        private string firstName;
        private string lastName;
        private double weight; // in kg
        private double height; // in cm

        // Public properties (PascalCase)
        public string FirstName { get => firstName; set => firstName = value; }
        public string LastName { get => lastName; set => lastName = value; }
        public double Weight { get => weight; set => weight = value; }
        public double Height { get => height; set => height = value; }

        // Constructor with 4 parameters
        public Patient(string firstName, string lastName, double weight, double height)
        {
            this.firstName = firstName ?? throw new ArgumentNullException(nameof(firstName));
            this.lastName = lastName ?? throw new ArgumentNullException(nameof(lastName));
            this.weight = weight;
            this.height = height;
        }

        // Public method to get blood pressure status
        public string GetBloodPressureStatus(int systolic, int diastolic)
        {
            if (systolic < 120 && diastolic < 80)
                return "NORMAL";
            else if (systolic >= 120 && systolic < 130 && diastolic < 80)
                return "ELEVATED";
            else if ((systolic >= 130 && systolic < 140) || (diastolic >= 80 && diastolic < 90))
                return "HIGH BLOOD PRESSURE (HYPERTENSION) STAGE 1";
            else if ((systolic >= 140 && systolic < 180) || (diastolic >= 90 && diastolic < 120))
                return "HIGH BLOOD PRESSURE (HYPERTENSION) STAGE 2";
            else if (systolic >= 180 || diastolic >= 120)
                return "HYPERTENSIVE CRISIS (consult your doctor immediately)";
            else
                return "Invalid blood pressure readings";
        }

        // Private method to calculate BMI
        private double CalculateBMI()
        {
            double heightInMeters = height / 100.0;
            return weight / (heightInMeters * heightInMeters);
        }

        // Public method to print patient info
        public void PrintPatientInfo(int systolic, int diastolic)
        {
            Console.WriteLine("------ Patient Information ------");
            Console.WriteLine($"Full Name: {FirstName} {LastName}");
            Console.WriteLine($"Weight: {Weight} kg");
            Console.WriteLine($"Height: {Height} cm");

            string bpStatus = GetBloodPressureStatus(systolic, diastolic);
            Console.WriteLine($"Blood Pressure Status: {bpStatus}");

            double bmi = CalculateBMI();
            Console.WriteLine($"BMI: {bmi:F2}");

            if (bmi >= 25.0)
                Console.WriteLine("BMI Status: Overweight");
            else if (bmi >= 18.5 && bmi < 25.0)
                Console.WriteLine("BMI Status: Normal (Healthy Range)");
            else
                Console.WriteLine("BMI Status: Underweight");

            Console.WriteLine("-------------------------------");
        }
    }
}
