namespace CSharpTutorial;

public class ExceptionHandling
{
    public void ExceptionHandlingExample()
    {
        try
        {
            int a = 10;
            int b = 0;
            int c = a / b;
        }
        catch (DivideByZeroException ex)
        {
            System.Console.WriteLine("Cannot divide by zero!");
            System.Console.WriteLine(ex.Message);
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("An error occurred!");
            System.Console.WriteLine(ex.Message);
        }
        finally
        {
            System.Console.WriteLine("This block will always execute.");
        }
    }
}
