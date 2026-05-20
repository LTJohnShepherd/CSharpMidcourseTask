using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using CSharpDP02.Enums;
using CSharpDP02.Exceptions;
using CSharpDP02.Persons;
using CSharpDP02.Shapes;

namespace CSharpDP02.Ariel.CSharp.DP._02
{
    internal class Program
    {
        public static void Main(string[] i_Args)
        {
            //      C#  Concepts  -
            //          1. Aggregation
            //          1. Encapsulation
            //          2. Abstraction
            //          3. Inheritance     
            //          4. Polymorphism      

            // char      2 byte                The char type represents unsigned 16-bit integers with values from 0 to 65535, inclusive.
            //                                  The set of possible values for the char type corresponds to the Unicode character set.

            // short     2 bytes                 The short type represents signed 16-bit integers with values from -32768 to 32767, inclusive.
            // int       4 bytes                 The INTEGER data type stores whole numbers that range from -2,147,483,647 to 2,147,483,647 for 9 or 10 digits of precision.
            // float     8 bytes(in python)      The float type can represent values ranging from approximately 1.5 × 10⁻⁴⁵ to 3.4 × 10³⁸ with a precision of 7 digits.
            // double    8 bytes                 The double type can represent values ranging from approximately 5.0 × 10⁻³²⁴ to 1.7 × 10³⁰⁸ with a precision of 15-16 digits.
            // long      8 bytes/16 bytes        The long type represents signed 64-bit integers with values from -9223372036854775808 to 9223372036854775807, inclusive.
            // boolean   1 byte

            //---------------------------------------------------------------
            StringExample();

            // //---------------------------------------------------------------
            PrimitivesAndStringPoolExample();
            //
            //---------------------------------------------------------------
            PropertiesAndAutoProperties();

            //---------------------------------------------------------------
            AbstractAndInterfaces();

            //---------------------------------------------------------------
            EnumExample();

            //---------------------------------------------------------------
            CreateFile();

            //---------------------------------------------------------------
            ExceptionExample();


        }

        public static void StringExample()
        {
            string hello2 = "hello";
            String hello = "hello";
            hello2 = hello + "every one";
            hello = hello + "every one";
            Console.WriteLine(hello2);
            Console.WriteLine(hello);


            StringBuilder strBuild = new StringBuilder();
            strBuild.Append("hello");
            strBuild.Append("EveryOne");
            Console.WriteLine(hello);


            //string input = Console.ReadLine();
            //Console.WriteLine(input);

            PrintHello();
            Console.WriteLine("\nPress any key to continue.....");
            Console.ReadKey();
            Console.WriteLine("============================================================================================================");
        }
        //============================================================================================================
        public static void PrimitivesAndStringPoolExample()
        {
            //Res:Geeks for Geeks
            // Check the int is an primitive or not
            Console.WriteLine(typeof(int).IsPrimitive ? "int is Primitive data type" : "int is Not a primitive data type");

            // Check the float is an primitive or not
            Console.WriteLine(typeof(float).IsPrimitive ? "float is Primitive data type" : "float is Not a primitive data type");

            // Check the int is an primitive or not
            Console.WriteLine(typeof(double).IsPrimitive ? "double is Primitive data type" : "double is Not a primitive data type");
            //---------------------------------------------------------------

            //// In C# when Using String the operator "==" And Equals method are the same, both of them compering the string values
            string s1 = "Shlomi";
            string s2 = "Shlomi";
            if (s1 == s2)
            {
                Console.WriteLine("s1 == s2");
            }

            //string s3 = string.Empty();
            //s3 = "Shlomi";

            char[] shlomi = { 'S', 'h', 'l', 'o', 'm', 'i' };

            string s3 = new string(shlomi);


            if (s1 == s3 || s2 == s3)
            {
                Console.WriteLine("S1 or S2 is :  ==   to S3!!");
            }

            if (s1.Equals(s3) || s1.Equals(s3))
            {
                Console.WriteLine("S1 or S2   Equals   to S3!!");
            }

            //Res: Tutorialspoint
            string shlomi2 = "Shlomi";
            StringBuilder sb = new StringBuilder("Shlomi");
            object obj = sb.ToString();

            Console.WriteLine("The type is :" + obj.GetType());

            if (shlomi2 == obj.ToString())                           // false
                Console.WriteLine("Shlomi2 == obj");
            if (shlomi2 == sb.ToString())                // true
                Console.WriteLine("str == sb.ToString()");
            if (shlomi2.Equals(obj))                     // true
                Console.WriteLine("shlomi2.Equals(obj)");
            if (obj.Equals(shlomi2))                     // true
                Console.WriteLine("obj.Equals(str1)");


            object str = "hello";
            char[] values = { 'h', 'e', 'l', 'l', 'o' };
            object str2 = new string(values);
            Console.WriteLine("Using Equality operator: {0}", str == str2);
            Console.WriteLine("Using equals() method: {0}", str.Equals(str2));
            Console.WriteLine("\nPress any key to continue.....");
            Console.ReadKey();
            Console.WriteLine("============================================================================================================");
        }

        public static void PrintHello()
        {
            Console.WriteLine("Hello");
        }
        //============================================================================================================

        public static void PropertiesAndAutoProperties()
        {
            Person1 person = new Person1(123L, "Avi Ben", 100);
            Console.WriteLine(person + "\n");


            Person2 person2 = new Person2() { FullName = "Avi abutbul", Age = 100 };
            //Person2 person2 = new Person2() { FullName = "Avi abutbul", Age = 10000 };

            

            Console.WriteLine(person2.Age);

            Console.WriteLine(person2 + "\n");



            List<string> stringList = new List<string>() { "hii", " my name is ", "Shahar" };
            foreach (string str in stringList)
                Console.Write(str);
            Console.WriteLine();


            List<Person2> person2List = new List<Person2>() { new Person2() { FullName = "Avi Abutbul", Age = 20 } };
            foreach (Person2 person2Obj in person2List)
                //Console.Write(person2Obj.ToString());
                Console.Write(person2Obj);
            Console.WriteLine();
            Console.WriteLine("\nPress any key to continue.....");
            Console.ReadKey();
            Console.WriteLine("============================================================================================================");
        }
        //============================================================================================================

        public static void AbstractAndInterfaces()
        {
            Point pointOne = new Point("Point One", 2, 2);
            Point pointTwo = new Point("Point Two", 4, 4);
            Point pointThree = new Point("Point Three", 3, 3);
            Point pointFour = new Point("Point Four", 5, 5);
            Console.WriteLine(pointOne + "\n" + "\n");
            Console.WriteLine(pointTwo + "\n" + "\n");
            //---------------------------------------------------------------
            Line line = new Line("Line1", pointOne, pointTwo);
            Line line2 = new Line("Line2", pointOne, pointTwo);
            Console.WriteLine(line + "\n" + "\n");
            Console.WriteLine($"is {pointOne.Name} inside Line : {line.Name} : {line.IsInside(pointOne) } \n\n");
            Console.WriteLine($"is {pointTwo.Name} inside Line : {line.Name} : {line.IsInside(pointTwo) } \n\n");
            Console.WriteLine($"is {pointThree.Name} inside Line : {line.Name} : {line.IsInside(pointThree) } \n\n");
            Console.WriteLine($"is {pointFour.Name} inside Line : {line.Name} : {line.IsInside(pointFour) } \n\n");
            Console.WriteLine($"is {line2.Name} inside Line : {line.Name} : {line.IsInside(line2) } \n\n");
            Console.WriteLine("\nPress any key to continue.....");
            Console.ReadKey();
            Console.WriteLine("============================================================================================================");
        }
        //============================================================================================================

        public static void EnumExample()
        {
            EEngine elecEngine = EEngine.ElectricEngine;
            EEngine Fuelengine = EEngine.FuelEngine;
            EEngine Solarengine = EEngine.SolarEngine;
            Console.WriteLine(elecEngine.ToString());
            Console.WriteLine((int)elecEngine);
            Console.WriteLine(Solarengine.ToString());
            Console.WriteLine("\nPress any key to continue.....");
            Console.ReadKey();
            Console.WriteLine("============================================================================================================");
        }
        //============================================================================================================

        public static void CreateFile()
        {
            // resource - https://docs.microsoft.com/en-us/dotnet/api/system.io.file?view=net-6.0
            string path = "myNewFile.txt";
            if (!File.Exists(path))
            {
                // Create a file to write to.
                using (StreamWriter sw = File.CreateText(path))
                {
                    Console.WriteLine("File has created adding to the file");
                    sw.Write("Adding");
                    sw.WriteLine("String");
                    sw.Write("Into The File");
                }
            }

            // Open the file to read from.
            using (StreamReader sr = File.OpenText(path))
            {
                string s;
                Console.WriteLine("Trying reading from file");
                while ((s = sr.ReadLine()) != null)
                {
                    Console.WriteLine(s);
                }
            }
            Console.WriteLine("\nPress any key to continue.....");
            Console.ReadKey();
            Console.WriteLine("============================================================================================================");
        }
        //============================================================================================================

        public static void ExceptionExample()
        {
            try
            {
                Console.WriteLine("Enter an human age -> that is lower then 120 and over 0  : ");
                string stringInput = Console.ReadLine();
                int numberConvertTry = int.Parse(stringInput);

                new Person2() {FullName = "Shlomi hagever", Age = numberConvertTry };
                //new Person2() {FullName = "Shlomi hagever", Age = 1000};
                Console.WriteLine($"Try succeeded: {numberConvertTry}");
            }
            catch (FormatException e)
            {
                Console.WriteLine("In catch");
                Console.WriteLine(e.Message);
            }
            catch (InvalidAgeException e)
            {
                Console.WriteLine("In catch");
                Console.WriteLine(e.Message);
            }
            Console.WriteLine("\nPress any key to continue.....");
            Console.ReadKey();
            Console.WriteLine("============================================================================================================");
        }
    }

    class StamClass
    {
        public static long m_StaticID = 0;
    }
}