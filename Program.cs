using System;

class Program
{
    static void Main(String[] args)
    {
        Console.Write("Enter Your Name : ");
        String name = Console.ReadLine()!;

        Console.Write("Enter Your Age : ");
        int Age = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter Your Gender : ");
        String Gender = Console.ReadLine()!;

        Console.Write("Enter Your Weight : ");
        Double Weight = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter Your Height : ");
        Double Height = Convert.ToDouble(Console.ReadLine());


        String state;
        if (Age < 18)
        {
            state = "Minor";
        }
        else
        {
            state = "Adult";
        }

        Double bmi = (Weight)/((Height/100)*(Height/100));
        String category;
        
        if(bmi < 18.5)
        {
            category = "UnderWeight";
        }else if(bmi < 24.9)
        {
            category = "Healthy";
        }else if(bmi < 29.9)
        {
            category = "OverWeight";
        }else
        {
            category = "In Obesity";
        }
        double finalbmi = Math.Round(bmi, 2); 
        Console.WriteLine("Hello " + name + ", You are an " + state + ", Also analyzing you given Height and Weight tells that your BMI is " + finalbmi + " and you falls under " + category + " category.");

    }
}