
using System;

namespace SeniorLearnWebApi.Data.Models;


public class Payments
{

   public enum PaymentMethod
   {
       Cash, EFT, Cheque, CreditCard
   }
   public int Id { get; set; }
   public int MemberId { get; set; }
   public decimal Amount { get; set; }
   public PaymentMethod Method { get; set; }
   public DateTime PaymentDate { get; set; }

}