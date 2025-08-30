namespace Cin7
{
    public static class ObjectExtensions
    {
        public static string Serialize<T>(this T Object)
        {
            return new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(Object);
        }
    }
}