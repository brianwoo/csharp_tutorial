namespace CSharpTutorial;

public class Arrays
{
    public void ArrayExample1()
    {
        int[] numbers = new int[3];
        numbers[0] = 88;
        numbers[1] = 77;
        numbers[2] = 99;

        for (int i = 0; i < numbers.Length; i++)
        {
            System.Console.WriteLine(numbers[i]);
        }

        int[] numbers2 = new int[]
        {
            5, 3, 1,2,3, 7,4,5
        };

        Array.Sort(numbers2);
        for (int i = 0; i < numbers2.Length; i++)
        {
            System.Console.WriteLine(numbers2[i]);
        }
        System.Console.WriteLine("===");

        Array.Reverse(numbers2);
        for (int i = 0; i < numbers2.Length; i++)
        {
            System.Console.WriteLine(numbers2[i]);
        }
    }
}
