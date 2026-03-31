using System;
using System.IO;

class Program
{
    static void Main()
    {

    /*
        Define the file path
        string filePath = @"E:\Documents\C#\file_handling\Text.txt";

        // Writing the the array or multiple lines inside the file
        string[] sentences = {
            "C# is a powerful programming language.",
            "File handling allows us to create and manage files.",
            "Arrays can store multiple values of the same type.",
            "This is a sample sentence inside the array.",
            "Learning C# step by step makes it easier."
        };

       // Check if the file exist or not 
        if (File.Exists(filePath))
        {
            // if exist  Write the or Add the Content
            File.WriteAllLines(filePath , sentences);
        }
        else
        {
            Console.Write("File was not Exist ");
        }



        // Reading the Content from the file 
        string[] lines = File.ReadAllLines(filePath);
        foreach(var a in lines)
        {
            Console.WriteLine(a + " ");
        }
*/

        // Notmal Text  Writing the file 
        string filePath1 = @"E:\Documents\C#\file_handling\Normal_Text.txt";
        // Writing  the Text inside the file
        File.WriteAllText(filePath1 , "Hello I'm from the Normal Text File");
        //Reading that
        string res_file_path1 = File.ReadAllText(filePath1);
        Console.WriteLine(res_file_path1);


// Over riding the file content 
        // File.WriteAllText(filePath1 , "Hello  Over riding the content here to FilePath1");
        // string res_file_path2 = File.ReadAllText(filePath1);
        // Console.WriteLine(res_file_path2);


// Addig the content without Deleting the old Content  - AppendAllText
        // File.AppendAllText(filePath1 , " + Hello I'm Adding the New Text");
        // string res_file_path3 = File.ReadAllText(filePath1);
        // Console.WriteLine(res_file_path3);


// Writing and reader using the StreamWriter and StreamReader
    using(StreamWriter sw = new StreamWriter("filePath1"))
        {
            sw.WriteLine("Hello Its 1st Line");
            sw.WriteLine("Hello Its 2st Line");
            sw.WriteLine("Hello Its 3st Line");
            sw.WriteLine("Hello Its 4st Line");
        }

    using(StreamReader sr = new StreamReader("filePath1"))
        {
            string content = sr.ReadToEnd();
            Console.Write(content);
            Console.Write($"Reading the {filePath1} completed ");

        }



    }
}