using System;

namespace Oops
{
        class MainMethod
    {
        public static void Main(string[] args)
        {
        //    Animal ani = new Animal(); // instance method
        //    ani.display();

        //    Animal.eat();  // static method


    // Human class 
        Human Men = new Human();
        Human Women = new Human();
        Men.name = "rahul";
        Men.age = 44;
        Women.name = "Rajeshwari";
        Women.age = 42;

        Men.dis();
        Women.dis();







        }
    }
}
