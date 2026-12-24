using System;
using System.Collections.Generic;
using System.Text;

namespace SingletonDesignPattern
{
    public class NonSingletonDesignPattern
    {
        static int counter = 0;
        public NonSingletonDesignPattern()
        {
            counter++;
            Console.WriteLine("Non-Singleton instance created. Instance count: " + counter);
        }
        public void DisplayMessage(string objectName)
        {
            Console.WriteLine("This is a Non-Singleton Design Pattern." + objectName);
        }
    }
}
