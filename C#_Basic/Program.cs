using System;

/// <summary>
/// 1.  using System - import the all the lib 
/// 2. class Program - is the class 
/// 3. Main - starting of the program 
/// </summary>
class Program 
{
    static void Main(string[] args)
    {   
        // Write() -- Line will not chnage 
        Console.Write("Hello, World!");

        // WriteLine() -  Print on the diff Line 
        Console.WriteLine("Hello Not Change ");

        // Varibles 
        Variables();
    }


    static void Variables()
    {
        // Varibales are the refference type reffering to the data stored in heap memory 

        /// Types of varibales 
        ///  1. Local  - Have Acces  inside the class  only 
        ///  2. Global -  Have A cces Outside the class  also 
        ///  3. Instance varibale  -
        ///  4. static varibales -
        ///  ** Type Interfence ( Imp) - Var ( c# Automaticaly fetch their Type of data) ** 
    
/*        
        int age = 21;
        string name = "Shree";
        double height = 5.9;
        bool isStudent = true;

        Console.WriteLine( "Type : " + age.GetType()  + " " + "Age : " +   age);
        Console.WriteLine( "Type : " + name.GetType() + " " + "Name : " +   name); 
        Console.WriteLine("Type :" +  height.GetType() + " " + "Height :" + height);
        Console.WriteLine("Type :" +  isStudent.GetType() + " " + "IsStudent :" + isStudent);
*/

        // var is the type Interferance - autoconvertion of type 
        var Student = "Rahul";
        var RollNu = 1234;
        var IsPass = true;
        var Percentage = 55.8;

        Console.WriteLine( "Type : " + Student.GetType()  + " , " + "Name : " +   Student );
        Console.WriteLine( "Type : " + RollNu.GetType() + "  , " + "Rool Num : " +   RollNu); 
        Console.WriteLine("Type :" +  IsPass.GetType() + " ,  " + "He is Pass :" + IsPass);
        Console.WriteLine("Type :" +  Percentage.GetType() + "  , " + "Percentage  :" + Percentage);

        // Type : System.String , Name : Rahul
        // Type : System.Int32  , Rool Num : 1234
        // Type :System.Boolean ,  He is Pass :True
        // Type :System.Double  , Percentage  :55.8

        

    }








}