namespace CSharpTutorial;

public class Lists
{
    public void ListsExample1()
    {
        // C# List can hold primitive types
        List<int> listNumbers = new List<int>();
        listNumbers.Add(1);
        listNumbers.Add(2);
        listNumbers.Add(3);

        List<int> listNumbers2 = new List<int>()
        {
            7,8,9
        };

    }
}
