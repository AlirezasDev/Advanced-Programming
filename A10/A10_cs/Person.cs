namespace A10_cs
{
    public class Person
    {
        public string name;
        public Gender gender;

        public Person(string name, Gender gender)
        {
            this.gender = gender;
            this.name = (gender == Gender.Male ? "Mr." : "Ms.") + name;
        }

        public virtual string Print() => name;
    }
}
