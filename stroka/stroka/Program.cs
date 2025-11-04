using System;
class Program
{
    static void Main()
    {
        string a = "abc";
        string b = "ABC";
        string c = "abc";
        Console.WriteLine(string.Compare(a, b));     
        Console.WriteLine(a.Equals(b));              
        Console.WriteLine(string.CompareOrdinal(a, b)); 
        Console.WriteLine(a.IndexOf("b"));           
        Console.WriteLine(a.Contains("bc"));         
        Console.WriteLine(a == c);                   
        Console.WriteLine(a != b);                   
    }
}