using log4net;
using SNS.SSO.BLL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;
using System.Web.Http.ModelBinding;

namespace SNS.AUD.WS.Api
{
    public class MasterApi : ApiController
    {
        protected static readonly ILog log = LogManager.GetLogger(typeof(MasterApi));

        private string _Token = null;
        public string Token { get { return _Token ?? (_Token = Request.Headers.GetValues("Authorization").FirstOrDefault()); } }
        protected string UserName { get { return Tokenizer.GetUserName(Token); } }
        public Task ThrowExceptionAsync(string message, Exception e)
        {
            HttpResponseMessage httpResponseMessage = new HttpResponseMessage(HttpStatusCode.InternalServerError);
            if (e.GetType() == typeof(InvalidOperationException))
                httpResponseMessage.Content = new StringContent(e.Message);
            else
                httpResponseMessage.Content = new StringContent(message);
            throw new HttpResponseException(httpResponseMessage);
        }
        public Task ShowErrors()
        {
            List<string> Errors = new List<string>();
            foreach (ModelState modelState in ModelState.Values)
                foreach (ModelError error in modelState.Errors)
                {
                    if (!string.IsNullOrEmpty(error.ErrorMessage))
                        Errors.Add(error.ErrorMessage);
                    if (error.Exception != null)
                        Errors.Add(error.Exception.Message);
                }


            HttpResponseMessage httpResponseMessage = new HttpResponseMessage(HttpStatusCode.PreconditionFailed);
            httpResponseMessage.Content = new StringContent(String.Join("<br/>", Errors));
            throw new HttpResponseException(httpResponseMessage);
        }
    }

    public class AuthorizationFilter : ActionFilterAttribute
    {
        protected static readonly ILog log = LogManager.GetLogger(typeof(AuthorizationFilter));
        public override void OnActionExecuting(HttpActionContext actionContext)
        {
            IEnumerable<string> headerValues = actionContext.Request.Headers.GetValues("Authorization");
            string Token = headerValues.FirstOrDefault();

            if (Token == null || Tokenizer.ValidateToken(Token, actionContext.Request.RequestUri.AbsolutePath) != TokenStatus.ok)
            {
                HttpResponseMessage httpResponseMessage = new HttpResponseMessage(HttpStatusCode.Unauthorized);
                httpResponseMessage.Content = new StringContent("Token inválido");
                throw new HttpResponseException(httpResponseMessage);
            }

            log.Info(string.Format("Acceso Api: {0}|{1}", Tokenizer.GetUserName(Token), actionContext.Request.RequestUri.AbsolutePath));
        }

        public override void OnActionExecuted(HttpActionExecutedContext actionExecutedContext)
        {

        }
    }
}