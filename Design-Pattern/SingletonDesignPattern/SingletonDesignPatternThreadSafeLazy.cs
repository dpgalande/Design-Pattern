using System;
using System.Collections.Generic;
using System.Text;

namespace SingletonDesignPattern
{
    public sealed class SingletonDesignPatternThreadSafeLazy
    {
        static int counter = 0;
        // Lazy<T> is a thread-safe way to create a singleton instance. It ensures that the instance is created only when it is needed and that it is created only once, even in a multi-threaded environment.
        public static readonly Lazy<SingletonDesignPatternThreadSafeLazy> instance = new Lazy<SingletonDesignPatternThreadSafeLazy>(() => new SingletonDesignPatternThreadSafeLazy());
        private SingletonDesignPatternThreadSafeLazy()
        {
            counter++;
            Console.WriteLine("Singleton instance created. Instance count: " + counter);
        }
        public static SingletonDesignPatternThreadSafeLazy GetInstance
        {
            // The Value property of the Lazy<T> instance is used to get the singleton instance. The first time the Value property is accessed, the singleton instance is created. Subsequent accesses to the Value property return the same instance.
            get { return instance.Value; }
        }
        public void DisplayMessage(string objectName)
        {
            Console.WriteLine("This is a Singleton Design Pattern." + objectName);
        }
    }
}
