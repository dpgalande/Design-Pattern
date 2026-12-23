using System;
using System.Collections.Generic;
using System.Text;

namespace FactoryDesignPattern
{
    public interface IPaymentMethod
    {
        void Payment();
    }
    public class Cash : IPaymentMethod
    { 
        public void Payment()
        {
            Console.WriteLine("Pay Via Cash");
        }
    }
    public class CreditCard : IPaymentMethod
    {
        public void Payment()
        {
            Console.WriteLine("Pay Via Credit Card");
        }
    }
    public class UPI : IPaymentMethod
    {
        public void Payment()
        {
            Console.WriteLine("Pay Via UPI");
        }
    }
    public class NetBanking : IPaymentMethod
    {
        public void Payment()
        {
            Console.WriteLine("Pay Via Net Banking");
        }
    }
    public class Wallet : IPaymentMethod
    {
        public void Payment()
        {
            Console.WriteLine("Pay Via Wallet");
        }
    }
    public class Cheque : IPaymentMethod
    {
        public void Payment()
        {
            Console.WriteLine("Pay Via Cheque");
        }
    }
    public class BankTransfer : IPaymentMethod
    {
        public void Payment()
        {
            Console.WriteLine("Pay Via Bank Transfer");
        }
    }
    public class MobilePayment : IPaymentMethod
    {
        public void Payment()
        {
            Console.WriteLine("Pay Via Mobile Payment");
        }
    }
    public class DebitCard : IPaymentMethod
    {
        public void Payment()
        {
            Console.WriteLine("Pay Via Debit Card");
        }
    }
}
