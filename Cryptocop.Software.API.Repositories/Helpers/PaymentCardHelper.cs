using System.Text.RegularExpressions;

namespace Cryptocop.Software.API.Repositories.Helpers;

public class PaymentCardHelper
{
    public static string MaskPaymentCard(string paymentCardNumber)
    {
        paymentCardNumber = paymentCardNumber.Replace(" ", "").Replace("-", "");

        string paymentCardNumberLastDigits = paymentCardNumber.Substring(4, paymentCardNumber.Length - 4);
        string pattern = @"\d+";
        string replacement = string.Concat(Enumerable.Repeat("*", paymentCardNumberLastDigits.Length));

        var maskedPaymentCardNumber = paymentCardNumber.Substring(0, 4) + Regex.Replace(paymentCardNumberLastDigits, pattern, replacement);
        
        return maskedPaymentCardNumber;
    }
}