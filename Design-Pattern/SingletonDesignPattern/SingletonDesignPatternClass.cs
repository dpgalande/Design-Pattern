using System;
using System.Collections.Generic;
using System.Text;

namespace SingletonDesignPattern
{
    // Sealed class to prevent inheritance
    // if we can not make the class sealed then we can make the constructor private to prevent inheritance.
    // but when we created nested class then we can not make the constructor private because nested class can access the private members of outer class.
    // So, to prevent inheritance we can make the class sealed.
    public sealed class SingletonDesignPatternClass
    {
        static int counter = 0;
        private static SingletonDesignPatternClass instance = null;

        // Object to lock the thread when multiple threads are trying to access the Singleton class at the same time.
        private static readonly object padlock = new object();

        // Private constructor ensure that object is not instantiation from other or outer class.
        private SingletonDesignPatternClass()
        {
            counter++;
            Console.WriteLine("Singleton instance created. Instance count: " + counter);
        }
        // Public static method to use to return the only one instance of the Singleton class
        public static SingletonDesignPatternClass GetInstance
        {
            get
            {  // lock is very expensive operation and it will slow down the performance of the application if we use lock every time when we call the GetInstance() method.
                if (instance == null)
                {
                    // Double check locking to ensure that only one instance of the Singleton class is created even when multiple threads are trying to access the Singleton class at the same time.
                    lock (padlock)
                    {
                        // Check again if the instance is null then create the instance of the Singleton class.
                        if (instance == null)
                        {
                            instance = new SingletonDesignPatternClass();
                        }
                    }
                }
                return instance;
            }
        }
        // Method called via singleton instance to display message
        public void DisplayMessage(string objectName)
        {
            Console.WriteLine("This is a Singleton Design Pattern." + objectName);
        }
    }
}
