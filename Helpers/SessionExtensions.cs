using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;

namespace WW2QuizWebApp.Helpers
{
    // Extension methods to help store and retrieve objects in session
    public static class SessionExtensions
    {
        // Save any object into session as JSON string
        public static void SetObjectAsJson(this ISession session, string key, object value)
        {
            // Convert object to JSON and save it in session under the given key
            session.SetString(key, JsonConvert.SerializeObject(value));
        }

        // Retrieve an object from session that was saved as JSON
        public static T GetObjectFromJson<T>(this ISession session, string key)
        {
            // Get JSON string from session
            var value = session.GetString(key);

            // If nothing exists for that key, return default value for the type
            // Otherwise, convert JSON back into the object
            return value == null ? default(T) : JsonConvert.DeserializeObject<T>(value);
        }
    }
}
