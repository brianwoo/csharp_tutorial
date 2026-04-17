using System.Runtime.InteropServices;

namespace CSharpTutorial;

public class FunctionParameters
{
    public void OptionalParamsExample()
    {
        System.Console.WriteLine("===");

        System.Console.WriteLine(Add(5, 10));
        System.Console.WriteLine(Add(5));

        System.Console.WriteLine(Add2(5, 10));
        System.Console.WriteLine(Add2(5));

        // name parameters
        PrintDetails(name: "Tony Stark", age: 65);
        PrintDetails(age: 44, name: "Steve Rogers");

        // out parameter
        int myNum = 10;
        bool isSuccess = TestOutParam(out myNum);
        System.Console.WriteLine($"isSuccess: {isSuccess}, myNum: {myNum}");

        // reference parameter
        int myNum2 = 99;
        Assign(ref myNum2);
        System.Console.WriteLine($"After Assign ref, myNum: {myNum}");
    }

    // Optional Parameter
    int Add(int a, int b=50)
    {
        return a + b;
    }

    // Optional Parameter using Optional
    int Add2(int a, [Optional] int b)
    {
        return a + b;
    }

    void PrintDetails(string name, int age)
    {
        System.Console.WriteLine($"Name: {name}, Age: {age}");
    }

    bool TestOutParam(out int num)
    {
        // var myNum = num;
        // System.Console.WriteLine($"input number was: {num}");
        num = 5;
        return true;
    }


    static void Assign(ref int num)
    {
        System.Console.WriteLine($"input number was: {num}");
        num = 20;
    }

}
