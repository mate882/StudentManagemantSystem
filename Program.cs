using System;
using System.Collections.Generic;

namespace MyFirstProgram
{
    class Program
    {   

        static Dictionary<string, object> Students = new Dictionary<string, object>();

        static void Main(string[] args)
        {   

            bool Continue = true;

            while (Continue)
            {   
                try{
                    Console.WriteLine("");
                    Console.WriteLine("");
                    Console.WriteLine("********************");
                    Console.WriteLine("1.Add a student");
                    Console.WriteLine("2.View all students and grades");
                    Console.WriteLine("3.Calculate average grade");
                    Console.WriteLine("4.Exit");
                    Console.WriteLine("********************");

                    int choice = Convert.ToInt32(Console.ReadLine());

                    switch (choice)
                    {
                        case 1:
                            AddStudent();
                            break;

                        case 2:
                            SeeDetails();
                            break;
                        
                        case 3:
                            CalculateAverege();
                            break;
                        
                        case 4:
                            Continue = false;
                            Console.WriteLine("GoodBye");
                            break;
                        
                    }
                }
                catch (Exception)
                {
                    Console.WriteLine("Something went wrong");
                }  
            }
            

            
            Console.ReadKey();
        }
        public static void AddStudent()
        {   
            try{
                var details = WriteDetails();

                string name = details.name;
                int Math = details.Math;
                int Literature = details.Literature;
                int Science = details.Science;
                int ForeignLanguage = details.ForeignLanguage;

                while (Math > 100 || Literature > 100 || Science > 100 && ForeignLanguage > 100)
                {
                    Console.WriteLine("Grades can't be higher than 100");

                    details = WriteDetails();

                    name = details.name;
                    Math = details.Math;
                    Literature = details.Literature;
                    Science = details.Science;
                    ForeignLanguage = details.ForeignLanguage;
                }

                Students.Add(name, new { Math = Math, Literature = Literature, Science = Science, ForeignLanguage = ForeignLanguage});
                Console.WriteLine($"{name} has been added");
                
            }
            catch (Exception)
            {
                Console.WriteLine("Something went wrong");
            }
        }

        public static (String name, int Math, int Literature, int Science, int ForeignLanguage) WriteDetails(){
            Console.WriteLine("Add student&Grades");
            String name = Console.ReadLine();

            Console.WriteLine("Math Grade: ");
            int Math = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Literature Grade: ");
            int Literature = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Science Grade: ");
            int Science = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Foreign Language Grade: ");
            int ForeignLanguage = Convert.ToInt32(Console.ReadLine());

            return (name, Math, Literature, Science, ForeignLanguage);
        }
        public static void SeeDetails()
        {
            if(Students == null){
                Console.WriteLine("THERE IS NO STUDENTS");
            }
            else
            {
                foreach (var student in Students)
                {
                    String studentname = student.Key;
                    dynamic grades = student.Value;

                    Console.WriteLine("***************");
                    Console.WriteLine($"Name: {studentname.ToUpper()}");
                    Console.WriteLine($"    Math: {grades.Math}");
                    Console.WriteLine($"    Literature: {grades.Literature}");
                    Console.WriteLine($"    Science: {grades.Science}");
                    Console.WriteLine($"    Foreign Language: {grades.ForeignLanguage}");
                    Console.WriteLine("***************");
                }
            }
        }

        public static void CalculateAverege()
        {
            Console.WriteLine("Write name of student: ");
            String NameOfStudent = Console.ReadLine();

            if (Students.TryGetValue(NameOfStudent, out object gradesObj))
{
                dynamic grades = gradesObj;  

                Console.WriteLine($"Student: {NameOfStudent}");
                Console.WriteLine($"Average    : {(grades.Math + grades.Literature + grades.Science + grades.ForeignLanguage) / 4.0:F1}");
            }
            else
            {
                Console.WriteLine($"Student '{NameOfStudent}' not found!");
            }
        }
    }
}