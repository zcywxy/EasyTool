using System.Net;

namespace EasyTool
{
    /// <summary>
    /// </summary>
    public static class UrlTool
    {
        /// <summary>
        /// 对字符进行UrlEncode编码
        /// string转Encoding格式
        /// </summary>
        /// <param name="text"></param>
        /// <param name="encod">编码格式</param>
        /// <param name="cap">是否输出大写字母</param>
        /// <returns></returns>
        public static string UrlEncode(string text)
        {
            return WebUtility.UrlEncode(text);
        }

        /// <summary>
        /// 对字符进行UrlDecode解码
        /// Encoding转string格式
        /// </summary>
        /// <param name="encodString"></param>
        /// <param name="encod">编码格式</param>
        /// <returns></returns>
        public static string UrlDecode(string encodString)
        {
            return WebUtility.UrlDecode(encodString);
        }
    }
}
