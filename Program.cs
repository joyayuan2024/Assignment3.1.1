using System;
using System.Text;

class Program
{
    static void Main()
    {
        // return even number by using StringBuilder class
        string result = ReturnEvenNumbers();
        Console.WriteLine(result);
    }
    static string ReturnEvenNumbers()
    {
        StringBuilder sb = new StringBuilder();

        //start from 2 to 100 and increment by 2
        for (int i = 2; i < 100; i += 2)
        {
            sb.Append(i);

            if (i < 100)
            {
                sb.Append(" ");
            }
        }
        return sb.ToString();
    }
        
}
