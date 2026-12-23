
using FactoryDesignPattern;
using Microsoft.Extensions.DependencyInjection;

public class Program
{
    public static void Main(string[] args)
    {

        // Without Dependency Injection

        /**
        IFactory factory = new Factory();
        string paymentType = "Cash";
        IPaymentMethod paymentMethod = factory.paymentMethod(paymentType);
        paymentMethod.Payment();
        **/

        // With Dependency Injection
        // Register services with the DI container
        var serviceProvider = new ServiceCollection()
            .AddSingleton<IFactory, Factory>()
            .AddSingleton<Cash>()
            .AddSingleton<CreditCard>()
            .AddSingleton<UPI>()
            .AddSingleton<NetBanking>()
            .AddSingleton<Wallet>()
            .AddSingleton<Cheque>()
            .AddSingleton<BankTransfer>()
            .AddSingleton<MobilePayment>()
            .AddSingleton<DebitCard>()
            .BuildServiceProvider();

        IFactory factory = serviceProvider.GetService<IFactory>();
        string paymentType = "CreditCard";
        IPaymentMethod paymentMethod = factory.paymentMethod(paymentType);
        paymentMethod.Payment();


    }
}
