using SingletonDesignPattern;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("NonSingleton Design Pattern Example!");
        NonSingletonDesignPattern object1 = new NonSingletonDesignPattern();
        object1.DisplayMessage("Object 1");
        NonSingletonDesignPattern object2 = new NonSingletonDesignPattern();
        object2.DisplayMessage("Object 2");
        Console.WriteLine("\n\n\n");

        // Singleton Design Pattern Example
        // Calling the Singleton class to get the only one instance of the class and calling the method via that instance.
        Console.WriteLine("Singleton Design Pattern Example!");

        Console.WriteLine("\n\n\nSingleton Design Pattern Example! : Calling One After Another");
        //Obj1(); 
        //Obj2();

        // called parallel to demonstrate that only one instance of the Singleton class is created even when called from multiple threads.
        Console.WriteLine("\n\n\nSingleton Design Pattern Example! Called Parallel");
        Parallel.Invoke(
            () => Obj1(),
            () => Obj2()
        );


        Console.WriteLine("\n\n\nSingleton Design Pattern Thread Safe Lazy Example! Called Parallel");
        Parallel.Invoke(
            () => Obj1("Lazy"),
            () => Obj2("Lazy")
        );


        Console.WriteLine("\n\n\n");
    }

    private static void Obj2()
    {
        SingletonDesignPatternClass obj2 = SingletonDesignPatternClass.GetInstance;
        obj2.DisplayMessage("Obj 2");
    }

    private static void Obj1()
    {
        SingletonDesignPatternClass obj1 = SingletonDesignPatternClass.GetInstance;
        obj1.DisplayMessage("Obj 1");
    }

    private static void Obj2(string objectName)
    {
        SingletonDesignPatternThreadSafeLazy obj2 = SingletonDesignPatternThreadSafeLazy.GetInstance;
        obj2.DisplayMessage("Obj 2 " + objectName);
    }

    private static void Obj1(string objectName)
    {
        SingletonDesignPatternThreadSafeLazy obj1 = SingletonDesignPatternThreadSafeLazy.GetInstance;
        obj1.DisplayMessage("Obj 1 " + objectName);
    }
}
