using System.Text.Json;

namespace _2387701131_NguyenPhiPhuc_TH4.Helpers
{
    /// <summary>
    /// Extension methods cho ISession để lưu/đọc object dưới dạng JSON.
    /// </summary>
    public static class SessionExtensions
    {
        /// <summary>
        /// Serialize object thành JSON và lưu vào Session.
        /// </summary>
        public static void SetObjectAsJson(this ISession session, string key, object value)
        {
            session.SetString(key, JsonSerializer.Serialize(value));
        }

        /// <summary>
        /// Đọc chuỗi JSON từ Session và deserialize thành object kiểu T.
        /// </summary>
        public static T? GetObjectFromJson<T>(this ISession session, string key)
        {
            var value = session.GetString(key);
            return value == null ? default : JsonSerializer.Deserialize<T>(value);
        }
    }
}
