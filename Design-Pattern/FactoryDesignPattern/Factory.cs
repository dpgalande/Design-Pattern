using System;
using System.Collections.Generic;
using System.Text;

namespace FactoryDesignPattern
{
    public interface IFactory
    {
        IPaymentMethod paymentMethod(string paymentType);  
    }
    public class Factory(Cash cash, CreditCard creditCard, UPI upi, NetBanking netBanking, Wallet wallet, Cheque cheque, BankTransfer bankTransfer, MobilePayment mobilePayment, DebitCard debitCard): IFactory
    {
        public IPaymentMethod paymentMethod(string paymentType)
        {
            return paymentType switch
            {
                "Cash" => cash,
                "CreditCard" => creditCard,
                "UPI" => upi,
                "NetBanking" => netBanking,
                "Wallet" => wallet,
                "Cheque" => cheque,
                "BankTransfer" => bankTransfer,
                "MobilePayment" => mobilePayment,
                "DebitCard" => debitCard,
                _ => throw new Exception("Invalid Payment Type"),
            };       
        }
    }
}
