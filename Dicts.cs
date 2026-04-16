using System.Runtime.InteropServices;

namespace CSharpTutorial;

public class Dicts
{
    public void DictsExample()
    {
        Dictionary<int, string> names = new Dictionary<int, string>();
        names.Add(1, "Bob");
        names.Add(2, "Briana");
        names.Add(3, "Buddy");

        // Going to cause error if the same key is added twice
        // names.Add(2, "Roger");

        // This is like Java's put(), which can replace the value with the same key
        names[2] = "Roger";

        var nameList = names.Values.ToList();
        for (int i = 0; i < nameList.Count; i++)
        {
            System.Console.WriteLine(nameList[i]);
        }
        
        // like steam forEach in Java
        nameList.ForEach(n => System.Console.WriteLine(n));

        // Select is like map()
        var newNameList = nameList.Select(x => $"Name: {x}").ToList();
        for (int i = 0; i < newNameList.Count; i++)
        {
            System.Console.WriteLine(newNameList[i]);
        }

        
        Dictionary<int, string> names2 = new Dictionary<int, string>()
        {
            {4, "Tom"},
            {5, "Tony"},
            {6, "Tim"},
            {7, "Todd"}
        };

        System.Console.WriteLine(names2[4]);

        // instead of returning a null, this would throw an exception
        // var bad = names2[99];
        string notUsed;
        bool isFound = names2.TryGetValue(99, out notUsed);
        if (isFound)
        {
            System.Console.WriteLine("key 99 found");
        }
        else
        {
            System.Console.WriteLine("key 99 NOT found");
        }


        isFound = names2.TryGetValue(4, out string nameFound);
        if (isFound)
        {
            System.Console.WriteLine("key 4 found:" + nameFound);
        }
        else
        {
            System.Console.WriteLine("key 4 NOT found");
        }
    }
}
