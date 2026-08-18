using System.Text.Json;

namespace HelloASP.Controllers
{
    public static class SessionExtensions
    {
        //직렬화하여 Json을 얻는다.
        public static void Set<T>(this ISession session, string key, T value)
        {
            session.SetString(key, JsonSerializer.Serialize(value));
        }

        //세션에서 Json을 얻어 역직렬화하여 객체를 얻는다.
        public static T? Get<T>(this ISession session, string key)
        {
            var value = session.GetString(key);
            return value == null ? default : JsonSerializer.Deserialize<T>(value);
        }
    }
}
