using System.Text;

namespace CSharpDP02.Persons
{
    public class Person1
    {
        private readonly long m_ID;
        private string m_FullName;
        private int m_Age;

        public Person1(long i_ID, string i_FullName, int i_Age)
        {
            this.m_ID = i_ID;
            this.m_FullName = i_FullName;
            this.m_Age = i_Age;
        }

        public long GetID()
        {
            return this.m_ID;
        }

        public string GetFullName()
        {
            return this.m_FullName;
        }

        public void SetFullName(string i_FullName)
        {
            this.m_FullName = i_FullName;
        }

        public int GetAge()
        {
            return this.m_Age;
        }

        public void SetAge(int i_Age)
        {
            this.m_Age = i_Age;
        }

        public override string ToString()
        {
            StringBuilder strBuilder = new StringBuilder();
            strBuilder.Append("Person1 with the ID :" + this.m_ID + "\n" +
                              "Name :" + this.m_FullName + "\n" +
                              "Person1 with the ID :" + this.m_Age + "\n");
            return strBuilder.ToString();
        }
    }
}
