using System;
using System.Text;
using CSharpDP02.Ariel.CSharp.DP._02;
using CSharpDP02.Exceptions;

namespace CSharpDP02.Persons
{
    public class Person2
    {
        /// <summary>
        /// Att
        /// </summary>
        private long ID { get; }

        public string FullName { get; set; } = "Shlomi LoLo";

        private int age;

        /// <summary>
        /// Ctor
        /// </summary>
        public Person2()
        {
            this.ID = ++StamClass.m_StaticID;
        }

        /// <summary>
        /// Property
        /// </summary>
        public int Age
        {
            get { return age; }
            //get => m_Age;
            set
            {
                if (value <= 100 & value >= 0)
                {
                    this.age = value;
                }
                else
                {
                    // Console.WriteLine("Age is not a valid number.the age sets to default : 0");
                    // m_Age = 0;
                    throw new InvalidAgeException(value);
                }
            }
        }

        public override string ToString()
        {
            
            StringBuilder strBuilder = new StringBuilder();
            strBuilder.Append("Person with the ID :" + this.ID + "\n" +
                              "Name :" + this.FullName + "\n" +
                              "Person with the Age :" + this.age + "\n");
            return strBuilder.ToString();
        }


    }
}
