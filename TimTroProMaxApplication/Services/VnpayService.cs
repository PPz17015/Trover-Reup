using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Globalization;
using System.Net;
using System.Security.Cryptography;
using System.Text;

namespace TimTroProMaxApplication.Services
{
    public class VnpayService : IVnpayService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<VnpayService> _logger;
        private readonly SortedList<string, string> _requestData = new SortedList<string, string>(new VnPayCompare());
        private readonly SortedList<string, string> _responseData = new SortedList<string, string>(new VnPayCompare());

        public VnpayService(IConfiguration configuration, ILogger<VnpayService> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        public string BuildPaymentUrl(IDictionary<string, string> parameters)
        {
            var section = _configuration.GetSection("Vnpay");
            var baseUrl = GetRequiredSetting(section, "BaseUrl");
            var hashSecret = GetRequiredSetting(section, "HashSecret");

            _requestData.Clear();

            foreach (var param in parameters)
            {
                if (!string.IsNullOrEmpty(param.Value))
                {
                    _requestData.Add(param.Key, param.Value);
                }
            }

            var paymentUrl = CreateRequestUrl(baseUrl, hashSecret);
            _logger.LogDebug("VNPAY payment URL generated.");

            return paymentUrl;
        }

        private static string GetRequiredSetting(IConfiguration section, string key)
        {
            var value = section[key];
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new InvalidOperationException($"VNPAY setting is not configured (Vnpay:{key}).");
            }

            return value;
        }

        private string CreateRequestUrl(string baseUrl, string vnpHashSecret)
        {
            var data = new StringBuilder();

            foreach (var (key, value) in _requestData.Where(kv => !string.IsNullOrEmpty(kv.Value)))
            {
                data.Append(WebUtility.UrlEncode(key) + "=" + WebUtility.UrlEncode(value) + "&");
            }

            var querystring = data.ToString();
            var signData = querystring;
            if (signData.Length > 0)
            {
                signData = signData.Remove(data.Length - 1, 1);
            }

            var vnpSecureHash = HmacSha512(vnpHashSecret, signData);
            var finalUrl = baseUrl + "?" + querystring + "vnp_SecureHash=" + vnpSecureHash;

            return finalUrl;
        }

        public bool VerifySignature(IDictionary<string, string> queryCollection, string secureHash)
        {
            var section = _configuration.GetSection("Vnpay");
            var hashSecret = GetRequiredSetting(section, "HashSecret");

            _responseData.Clear();
            foreach (var kv in queryCollection)
            {
                if (!string.IsNullOrEmpty(kv.Key) && kv.Key.StartsWith("vnp_"))
                {
                    AddResponseData(kv.Key, kv.Value);
                }
            }

            var rspRaw = GetResponseData();
            var myChecksum = HmacSha512(hashSecret, rspRaw);
            var isValid = myChecksum.Equals(secureHash, StringComparison.InvariantCultureIgnoreCase);

            if (!isValid)
            {
                _logger.LogWarning("Invalid VNPAY signature.");
            }

            return isValid;
        }

        private void AddResponseData(string key, string value)
        {
            if (!string.IsNullOrEmpty(value))
            {
                _responseData.Add(key, value);
            }
        }

        private string GetResponseData()
        {
            var data = new StringBuilder();
            if (_responseData.ContainsKey("vnp_SecureHashType"))
            {
                _responseData.Remove("vnp_SecureHashType");
            }

            if (_responseData.ContainsKey("vnp_SecureHash"))
            {
                _responseData.Remove("vnp_SecureHash");
            }

            foreach (var (key, value) in _responseData.Where(kv => !string.IsNullOrEmpty(kv.Value)))
            {
                data.Append(WebUtility.UrlEncode(key) + "=" + WebUtility.UrlEncode(value) + "&");
            }

            if (data.Length > 0)
            {
                data.Remove(data.Length - 1, 1);
            }

            return data.ToString();
        }

        private static string HmacSha512(string key, string data)
        {
            using var hmac = new HMACSHA512(Encoding.UTF8.GetBytes(key));
            var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(data));
            return string.Concat(hash.Select(b => b.ToString("x2")));
        }
    }

    public class VnPayCompare : IComparer<string>
    {
        public int Compare(string? x, string? y)
        {
            if (x == y) return 0;
            if (x == null) return -1;
            if (y == null) return 1;
            var vnpCompare = CompareInfo.GetCompareInfo("en-US");
            return vnpCompare.Compare(x, y, CompareOptions.Ordinal);
        }
    }
}
