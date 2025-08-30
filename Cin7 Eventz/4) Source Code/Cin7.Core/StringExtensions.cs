namespace Cin7
{
    public static class StringExtensions
    {
        public static string Pluralize(this string Name)
        {
            switch (Name.Substring(Name.Length - 1).ToLower())
            {
                case "y":
                    return $"{Name.Substring(0, Name.Length - 1)}ies"; 

                case "x":
                case "s":
                    return $"{Name}es"; 

                default:
                    return $"{Name}s"; 
            }
        }

        public static T Deserialize<T>(this string Json)
        {
            return new System.Web.Script.Serialization.JavaScriptSerializer().Deserialize<T>(Json);
        }
    }
}