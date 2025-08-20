using System.Collections.Generic;

namespace SNS.AUD.WS.Model
{
    public class ErrorModel
    {
        public string Title { get; set; }
        public List<string> Message { get; set; }
    }
}