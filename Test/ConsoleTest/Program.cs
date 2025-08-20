using SNS.Utils;
using System;
using System.Collections.Generic;

namespace ConsoleTest
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Dictionary<string, CMToken> Params = new Dictionary<string, CMToken>();
                CMParser parser = new CMParser();
                CMFestivos.Fechas = new List<DateTime>() { new DateTime(2018, 1, 2), new DateTime(2018, 1, 3) };

                Params.Add("Col1", new CMToken(ECMTokenType.DATE, "31/12/2017", ECMDataType.DATE, 0, ""));
                Params.Add("Col2", new CMToken(ECMTokenType.DATE, "10/01/2018", ECMDataType.DATE, 0, ""));

                parser.NewScript("(Col2-Col1)-(Col2^Col1)", Params);
                string RetValue = "";
                CMToken Token = null;
                if (parser.RunScript())
                {
                    Token = parser.ResultToken();
                    RetValue = Token.text;
                }
                else
                {
                    RetValue = parser.ResultToken().text;
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }
    }
}
