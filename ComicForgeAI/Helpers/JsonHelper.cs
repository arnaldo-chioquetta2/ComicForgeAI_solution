using Newtonsoft.Json;

namespace ComicForgeAI.Helpers
{
    public static class JsonHelper
    {
        public static string Pretty(object value) => JsonConvert.SerializeObject(value, Formatting.Indented);
    }
}
