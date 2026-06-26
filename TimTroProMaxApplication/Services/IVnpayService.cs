using System.Collections.Generic;

namespace TimTroProMaxApplication.Services
{
    public interface IVnpayService
    {
        string BuildPaymentUrl(IDictionary<string, string> parameters);
        bool VerifySignature(IDictionary<string, string> queryCollection, string secureHash);
    }
}


