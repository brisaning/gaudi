using log4net;
using SNS.Utils.Encryption;
using System;
using System.Globalization;
using System.Text;

namespace SNS.SSO.BLL
{
    public class Tokenizer
    {
        protected static readonly ILog log = LogManager.GetLogger(typeof(Tokenizer));

        private static readonly string Format = "ddMMyyHHmm";
        public static string GetToken(string userId, string userName, string resource)
        {
            try
            {
                string Token = userId;
                Token += "|" + userName;
                Token += "|" + DateTime.Now.ToString(Format);
                Token += "|" + resource;
                return RijndaelEncript.Encrypt(Token);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw new Exception("No se puede generar el token");
            }
        }
        public static TokenStatus ValidateToken(string token, string resource)
        {
            try
            {
                if (string.IsNullOrEmpty(token))
                    return TokenStatus.unauthorized_client;

                token = RijndaelEncript.Decrypt(token);
                string[] TokenArray = token.Split('|');

                if (TokenArray.Length != 4)
                    return TokenStatus.invalid_request;

                Guid UserId = new Guid();
                if (!Guid.TryParse(TokenArray[0], out UserId))
                    return TokenStatus.invalid_request;

                DateTime dateTime = new DateTime();
                if (!DateTime.TryParseExact(TokenArray[2], Format, CultureInfo.InvariantCulture, DateTimeStyles.None, out dateTime))
                    return TokenStatus.invalid_request;

                if (1 < (DateTime.Now - dateTime).Hours)
                    return TokenStatus.invalid_scope;

                string TokenResource = Encoding.UTF8.GetString(Convert.FromBase64String(TokenArray[3]));
                if (resource.ToUpper() != TokenResource.ToUpper())
                    return TokenStatus.invalid_grant;

                return TokenStatus.ok;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw new Exception("No se puede validar el token");
            }
        }
        public static string GetUserId(string token)
        {
            try
            {
                if (string.IsNullOrEmpty(token))
                    return null;

                token = RijndaelEncript.Decrypt(token);
                string[] TokenArray = token.Split('|');

                return TokenArray[0];
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw new Exception("No se puede obtener UserId");
            }
        }
        public static string GetUserName(string token)
        {
            try
            {
                if (string.IsNullOrEmpty(token))
                    return null;

                token = RijndaelEncript.Decrypt(token);
                string[] TokenArray = token.Split('|');

                return TokenArray[1];
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw new Exception("No se puede obtener UserName");
            }
        }
    }

    public enum TokenStatus
    {
        ok = 0,
        invalid_request = 1,
        invalid_client = 2,
        invalid_grant = 3,
        invalid_scope = 4,
        unauthorized_client = 5,
        unsupported_grant_type = 6
    }
}
