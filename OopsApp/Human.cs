using System;
namespace Oops
{
    class Human
    {
        public string name;
        public int age;

        public Human()
        {
            this.name ="Defaul";
            this.age = 0;
        }
        public Human(string name , int age)
        {
            this.name = name;
            this.age = age;
        }

        public void dis()
        {
            Console.WriteLine($" Human name : {name} and age : {age}");
        }


    }
}