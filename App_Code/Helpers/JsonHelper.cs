using System.Web.Script.Serialization;

namespace PaymentGatewayDemo.Helpers
{
    public static class JsonHelper
    {
        private static readonly JavaScriptSerializer Serializer = new JavaScriptSerializer();

        public static string Serialize(object value)
        {
            return Serializer.Serialize(value);
        }

        public static dynamic DeserializeObject(string json)
        {
            return Serializer.DeserializeObject(json);
        }
    }
}
