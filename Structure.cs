namespace CSharpTutorial;

public class Structure
{
    struct Person
    {
        public string name;
        public int age;

        public Person(string name, int age)
        {
            this.name = name;
            this.age = age;
        }
    }

    public void StructureExample()
    {
        Person person1 = new Person("John Doe", 30);
        Person person2 = new Person("Jane Smith", 25);

        System.Console.WriteLine($"Person 1: Name: {person1.name}, Age: {person1.age}");
        System.Console.WriteLine($"Person 2: Name: {person2.name}, Age: {person2.age}");

        // using default constructor
        var p = new Person();
        p.age = 40;
        p.name = "Default Person";

        System.Console.WriteLine($"Default Person: Name: {p.name}, Age: {p.age}");

        Person person3 = makePerson("Tony Stark", 65);
        System.Console.WriteLine($"Person 3: Name: {person3.name}, Age: {person3.age}");

        // struct is value type, so it will be passed by value, meaning a copy of the struct will be created and passed to the method.
        modifyPerson(ref person3);
        System.Console.WriteLine($"After modifyPerson, Person 3: Name: {person3.name}, Age: {person3.age}");

    }

    Person makePerson(string name, int age)
    {
        Person person = new Person();
        person.name = name;
        person.age = age;
        return person;
    }

    void modifyPerson(ref Person person)
    {
        person.name = "Modified Name";
        person.age = 99;
    }
}
