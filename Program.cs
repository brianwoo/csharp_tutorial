namespace CSharpTutorial;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");

        int age = 23;
        System.Console.WriteLine(age);
        int age2;
        bool sucess = int.TryParse("23.3", out age2);
        System.Console.WriteLine(sucess);
        System.Console.WriteLine(age2);

        // string interpolation
        var user = "popeye";
        string path = $"c:\\Users\\aaaa\\{user}\\cccc";
        System.Console.WriteLine(path);

        user = "Goku";
        System.Console.WriteLine("c:\\Users\\aaaa\\{0}\\cccc", user);

        // verbatim string
        string path1 = @"c:\Users\aaaa\bbbb\cccc";
        System.Console.WriteLine(path1);

        if (!string.IsNullOrEmpty(path1))
        {
            System.Console.WriteLine("path1 is not null or empty!");
        }

        Arrays arrays = new Arrays();
        arrays.ArrayExample1();

        Lists lists = new Lists();
        lists.ListsExample1();

        Dicts dicts = new Dicts();
        dicts.DictsExample();

        FunctionParameters fp = new FunctionParameters();
        fp.OptionalParamsExample();

        ExceptionHandling exceptionHandling = new ExceptionHandling();
        exceptionHandling.ExceptionHandlingExample();

        Structure structure = new Structure();
        structure.StructureExample();

        ClassPerson classPerson = new ClassPerson();
        classPerson.Age = 30;
        classPerson.Name = "John Doe";
        classPerson.Address = "123 Main St";
        // System.Console.WriteLine($"Class Person: Name: {classPerson.Name}, Age: {classPerson.Age}, Address: {classPerson.Address}");
        System.Console.WriteLine($"Class Person ToString: {classPerson}");

        ClassPerson classPerson2 = new ClassPerson("John Doe", 30);
        System.Console.WriteLine($"Person and Person2 the same? {classPerson.Equals(classPerson2)}");
    }
}
