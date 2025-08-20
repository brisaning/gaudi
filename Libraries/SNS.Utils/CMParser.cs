using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace SNS.Utils
{
    /// <summary>
    /// Clase para evaluar por medio de Token una cadena de texto (formulación) a partir de parametros establecidos
    /// </summary>
    #region Parser
    public class CMParser
    {
        #region variables
        //        private static readonly ILog log = LogManager.GetLogger(typeof(EvalParser));
        private StringBuilder entryText = new StringBuilder();
        private String undef = "UNDEFINED";
        private CMToken lastresult = new CMToken(ECMTokenType.UNKNOWN, "");
        Dictionary<string, CMToken> variables;
        private List<CMToken> tokens = new List<CMToken>();
        private List<String> mathsymbols = new List<String>();
        private List<String> compareymbols = new List<String>();
        private int currentChar;
        private NumberFormatInfo nfi;
        #endregion

        #region Métodos Privados y Protegidos
        protected void GetAllTokens()
        {
            CMToken t = GetNextToken();
            int tn = 0;
            while (t.type != ECMTokenType.EOF)
            {
                t.tokenNum = ++tn;
                tokens.Add(t);
                t = GetNextToken();
            }
            tokens.Add(t);
            //if (tokens.Count == 0 || tokens[tokens.Count - 1].type != ECMTokenType.EOF)
            //    tokens.Add(new CMToken(ECMTokenType.EOF, "", ECMDataType.NULL, tokens.Count + 1));
        }
        protected CMToken GetNextToken()
        {

            ECMTokenType ttp = ECMTokenType.UNKNOWN;
            ECMDataType ttd = ECMDataType.NULL;
            string tf = "";
            String ttx = "";
            bool foundminus = false;

            try
            {

                bool gotit = false;
                //Espacios en blanco
                while (currentChar < entryText.Length && Char.IsSeparator(entryText[currentChar])) currentChar++;
                if (currentChar >= entryText.Length) return new CMToken(ECMTokenType.EOF, "EOF", ECMDataType.NULL, 0);

                //Signo menos
                if (!gotit && entryText[currentChar] == '-')
                {
                    if (Char.IsNumber(entryText[currentChar + 1]) || entryText[currentChar + 1] == '$')
                    {
                        foundminus = true;
                        currentChar++;
                    }
                }

                //Identificador
                if (!gotit && Char.IsLetter(entryText[currentChar]))
                {
                    ttp = ECMTokenType.IDENTIFIER;
                    ttd = ECMDataType.VARIABLE;
                    while (currentChar < entryText.Length && Char.IsLetterOrDigit(entryText[currentChar]))
                    {
                        ttx += entryText[currentChar];
                        currentChar++;
                    }
                    gotit = true;
                }

                //Número
                if (!gotit && (Char.IsNumber(entryText[currentChar]) || entryText[currentChar] == '$'))
                {
                    bool foundecimal = false;
                    bool foundsign = false;
                    int decount = 0;
                    ttp = ECMTokenType.NUMBER;
                    ttd = ECMDataType.DECIMAL;

                    if (entryText[currentChar] == '$')
                    {
                        foundsign = true;
                        //ttx += entryText[currentChar];
                        currentChar++;
                    }

                    while (currentChar < entryText.Length &&
                        (Char.IsNumber(entryText[currentChar]) || entryText[currentChar] == ','
                        || entryText[currentChar] == '.'))
                    {
                        if (foundecimal) decount++;
                        if (entryText[currentChar] == ',')
                        {
                            if (foundecimal) throw new System.FormatException("Múltiple coma decimal.");
                            foundecimal = true;
                        }
                        if (entryText[currentChar] != '.') ttx += entryText[currentChar];
                        currentChar++;
                    }
                    gotit = true;
                    if (foundminus) ttx = "-" + ttx;
                    for (; currentChar < entryText.Length && Char.IsSeparator(entryText[currentChar]); currentChar++) ;
                    if (currentChar < entryText.Length && entryText[currentChar] == '%')
                    {
                        if (foundsign) throw new System.FormatException("Moneda no puede ser porcentual.");
                        //ttx = (Decimal.Parse(ttx) / 100).ToString();
                        //ttx += entryText[currentChar];
                        ttx = (Decimal.Parse(ttx, nfi) / 100).ToString(nfi);
                        tf = "P";
                        currentChar++;
                    }
                    else if (!foundsign)
                    {
                        tf = "N";
                    }
                    else
                    {
                        tf = "C";
                    }
                    tf += decount.ToString();

                }

                //Cadena
                char c;
                char.TryParse("'", out c);
                if (!gotit && (entryText[currentChar] == c || entryText[currentChar] == '"'))
                {
                    ttp = ECMTokenType.STRING;
                    ttd = ECMDataType.STRING;
                    currentChar++;
                    while (currentChar < entryText.Length &&
                        (entryText[currentChar] != c && entryText[currentChar] != '"'))
                    {
                        ttx += entryText[currentChar];
                        currentChar++;
                    }
                    currentChar++;
                    gotit = true;
                }

                //Simbolo Matemático
                if (!gotit && mathsymbols.Contains(entryText[currentChar].ToString()))
                {
                    ttd = ECMDataType.OPERATOR;
                    ttp = ECMTokenType.MATHSYMBOL;
                    ttx += entryText[currentChar];
                    currentChar++;
                    gotit = true;
                }

                //Símbolo de comparación
                if (!gotit)
                {
                    if (compareymbols.Contains(entryText[currentChar].ToString())
                        || (currentChar + 1 < entryText.Length &&
                        (compareymbols.Contains(entryText[currentChar].ToString() + entryText[currentChar + 1].ToString()))))
                    {
                        ttd = ECMDataType.OPERATOR;
                        ttp = ECMTokenType.COMPARESYMBOL;
                        ttx += entryText[currentChar];
                        currentChar++;

                        if (currentChar < entryText.Length &&
                            compareymbols.Contains(entryText[currentChar - 1].ToString() + entryText[currentChar].ToString()))
                        {
                            ttx += entryText[currentChar];
                            currentChar++;
                        }

                        gotit = true;
                    }
                }

                if (!gotit && entryText[currentChar] == '(')
                {
                    ttp = ECMTokenType.LPAREN;
                    ttd = ECMDataType.OPERATOR;
                    ttx += "(";
                    gotit = true;
                    currentChar++;
                }
                if (!gotit && entryText[currentChar] == ')')
                {
                    ttp = ECMTokenType.RPAREN;
                    ttd = ECMDataType.OPERATOR;
                    ttx += ")";
                    gotit = true;
                    currentChar++;
                }

                //Identificador horizontal - En este momento como una variable con fórmula
                if (!gotit && entryText[currentChar] == '[')
                {
                    ttp = ECMTokenType.IDENTIFIER;
                    ttd = ECMDataType.FORMULA;
                    currentChar++;
                    while (entryText[currentChar] != ']')
                    {
                        if (!Char.IsLetterOrDigit(entryText[currentChar]))
                            throw new FormatException("Error de formato en identificador lateral, no se acepta " + entryText[currentChar]);
                        ttx += entryText[currentChar];
                        currentChar++;
                    }
                    gotit = true;
                    currentChar++;
                    ttx = "[" + ttx + "]";
                }

                //Función Hardcoded horizontal
                if (!gotit && entryText[currentChar] == '#')
                {
                    ttp = ECMTokenType.VARIABLE;
                    currentChar++;
                    String func = "";
                    while (entryText[currentChar] != '(')
                    {
                        if (!Char.IsLetterOrDigit(entryText[currentChar]))
                            throw new FormatException("Error de formato en función lateral, no se acepta " + entryText[currentChar]);
                        func += entryText[currentChar];
                        currentChar++;
                    }
                    func += "_LATERAL";
                    if (Enum.GetNames(typeof(ECMDataType)).Contains(func))
                    {
                        //Por el momento solo estará una función hardcodeada.
                        ttd = ECMDataType.SUMA_LATERAL;
                    }
                    else
                        throw new FormatException("No se reconoce la función hardcode " + func.ToUpper());

                    currentChar++;
                    while (entryText[currentChar] != ')')
                    {
                        if (!Char.IsLetterOrDigit(entryText[currentChar]))
                            throw new FormatException("Error de formato en función lateral, no se acepta " + entryText[currentChar]);
                        ttx += entryText[currentChar];
                        currentChar++;
                    }
                    ttx = "[" + ttx + "]";
                    currentChar++;
                    gotit = true;
                }

                //Desconocido
                if (!gotit)
                {
                    ttp = ECMTokenType.UNKNOWN;
                    while (currentChar < entryText.Length && !Char.IsSeparator(entryText[currentChar]))
                    {
                        ttx += entryText[currentChar];
                        currentChar++;
                    }
                }
            }

            catch (Exception e)
            {
                ttx = e.Message;
                ttp = ECMTokenType.ERROR;
            }

            return new CMToken(ttp, ttx, ttd, 0, tf);

        }
        protected void IdentifyTokens()
        {
            foreach (CMToken t in tokens)
            {
                switch (t.type)
                {
                    case ECMTokenType.IDENTIFIER:
                        switch (t.text)
                        {
                            case "SI":
                            case "IF":
                                t.type = ECMTokenType.IF;
                                break;
                            case "ENTONCES":
                            case "THEN":
                                t.type = ECMTokenType.THEN;
                                break;
                            case "O":
                            case "OR":
                                t.type = ECMTokenType.OR; t.type = ECMTokenType.OR;
                                break;
                            case "Y":
                            case "AND":
                                t.type = ECMTokenType.AND;
                                break;
                            case "SINO":
                            case "ELSE":
                                t.type = ECMTokenType.ELSE;
                                break;
                            case "SINOSI":
                            case "ELSEIF":
                                t.type = ECMTokenType.ELSEIF;
                                break;
                            case "FINSI":
                            case "ENDIF":
                                t.type = ECMTokenType.ENDIF;
                                break;
                            case "TRUE":
                            case "VERDADERO":
                                t.type = ECMTokenType.BOOLEAN;
                                t.text = true.ToString();
                                break;
                            case "FALSE":
                            case "FALSO":
                                t.type = ECMTokenType.BOOLEAN;
                                t.text = false.ToString();
                                break;
                            default:
                                t.type = ECMTokenType.VARIABLE;
                                break;
                        }
                        break;

                    case ECMTokenType.MATHSYMBOL:
                        switch (t.text)
                        {
                            case "+":
                                t.type = ECMTokenType.PLUS;
                                break;
                            case "-":
                                t.type = ECMTokenType.MINUS;
                                break;
                            case "*":
                                t.type = ECMTokenType.TIMES;
                                break;
                            case "/":
                                t.type = ECMTokenType.DIV;
                                break;
                            case "^":
                                t.type = ECMTokenType.POW;
                                break;
                            default:
                                break;
                        }
                        break;
                    case ECMTokenType.COMPARESYMBOL:
                        switch (t.text)
                        {
                            case "<":
                                t.type = ECMTokenType.LESS;
                                break;
                            case "<=":
                            case "=<":
                                t.type = ECMTokenType.LESS_OR_EQUAL;
                                break;
                            case ">":
                                t.type = ECMTokenType.GREATER;
                                break;
                            case ">=":
                            case "=>":
                                t.type = ECMTokenType.GREATER_OR_EQUAL;
                                break;
                            case "=":
                                t.type = ECMTokenType.EQUALS;
                                break;
                            case "<>":
                            case "><":
                            case "!=":
                                t.type = ECMTokenType.NOT_EQUAL;
                                break;
                        }
                        break;
                        #endregion
                }
            }
        }
        protected void ObtainVariables()
        {
            foreach (CMToken t in tokens)
            {
                if (t.type == ECMTokenType.VARIABLE)
                {
                    if (!variables.ContainsKey(t.text))
                    {
                        variables.Add(t.text, new CMToken(ECMTokenType.VARIABLE, undef, ECMDataType.NULL, 0));
                    }
                }
            }
        }
        protected void RemoveIgnored()
        {
            for (int i = 0; i < tokens.Count; i++)
                if (tokens[i].type == ECMTokenType.IGNORE)
                    tokens.RemoveAt(i--);
        }
        protected CMToken RunBlock(List<CMToken> tokenblock)
        {
            int i, j, k, blockcount = 0, ifblockcount = 0, elseat, elsecount, thenlocation;
            int tn = tokenblock[0].tokenNum;
            bool elsefound = false, onelse = false, operated = false;
            CMToken retVal = new CMToken(ECMTokenType.ERROR, "Empty token", ECMDataType.NULL, tn);
            List<CMToken> ntb = new List<CMToken>();

            //if(tokenblock.Count == 1 || tokenblock[1].type == ECMTokenType.EOF) return tokenblock[0];

            try
            {
                if (tokenblock.Count == 0) throw new FormatException("Bloque vacío.");

                if (tokenblock[tokenblock.Count - 1].type != ECMTokenType.EOF) tokenblock.Add(new CMToken(ECMTokenType.EOF, ""));

                #region Paréntesis
                if (tokenblock.Count == 0) throw new System.ArgumentException("Bloque vacío.");


                for (i = 0; i < tokenblock.Count; i++)
                {
                    //Error por paréntesis derecho
                    if (tokenblock[i].type == ECMTokenType.RPAREN)
                        throw new System.FormatException("No se esperaba paréntesis de cierre.");

                    //Paréntesis izquierdo
                    if (tokenblock[i].type == ECMTokenType.LPAREN)
                    {
                        //Se inicia en 1 para asumir que se abrió un bloque, se añade 1 cuando se encuentra una apertura
                        //y 0 un cierre. Cuando el contador esté en 0 se habrá cerrado el bloque principal.
                        blockcount = 1;
                        for (j = i + 1; j < tokenblock.Count; j++)
                        {
                            if (tokenblock[j].type == ECMTokenType.RPAREN) blockcount--;
                            if (tokenblock[j].type == ECMTokenType.LPAREN) blockcount++;
                            if (blockcount == 0)
                            {
                                //Ya cerrado removemos los paréntesis del bloque y creamos un nuevo bloque para evaluar.
                                tokenblock.RemoveAt(j);
                                tokenblock.RemoveAt(i);
                                ntb = new List<CMToken>();
                                j--;
                                //Vamos añadiendo token por token al nuevo bloque para enviar.
                                while (i < j)
                                {
                                    ntb.Add(tokenblock[i]);
                                    tokenblock.RemoveAt(i);
                                    j--;
                                }
                                //Obtenemos el token resultante y lo reañadimos a al bloque actual.
                                CMToken nt = RunBlock(ntb);
                                tokenblock.Insert(i, nt);
                                break;
                            }


                        }
                        //Si luego de recorrer tenemos paréntesis sin cerrar, hay error.
                        if (blockcount > 0) throw new System.FormatException("Existen paréntesis sin cerrar.");
                    }

                }

                #endregion

                #region Condicionales

                for (i = 0; i < tokenblock.Count; i++)
                {
                    //Errores por encontrar ELSEIF, ELSE o ENDIF antes que un if
                    if (tokenblock[i].type == ECMTokenType.ELSEIF || tokenblock[i].type == ECMTokenType.ELSE
                        || tokenblock[i].type == ECMTokenType.THEN || tokenblock[i].type == ECMTokenType.ENDIF)
                        throw new System.FormatException("No se esperaba " + tokenblock[i].text);

                    //Bloque de IF
                    if (tokenblock[i].type == ECMTokenType.IF)
                    {
                        blockcount = 1;
                        elsecount = 0;
                        elsefound = false;
                        elseat = 0;
                        //Buscamos todo el bloque de IF encontrando el ENDIF correspondiente
                        for (j = i + 1; j < tokenblock.Count; j++)
                        {
                            if (tokenblock[j].type == ECMTokenType.IF) blockcount++;
                            if (tokenblock[j].type == ECMTokenType.ENDIF) blockcount--;
                            if (tokenblock[j].type == ECMTokenType.ELSE && blockcount == 1)
                            {
                                if (elsefound) throw new System.FormatException("Se encontró más de una rama ELSE.");
                                elsecount++;
                                elseat = elsecount;
                                elsefound = true;
                            }
                            if (tokenblock[j].type == ECMTokenType.ELSEIF && blockcount == 1) elsecount++;
                            if (blockcount == 0)
                            {
                                //En este punto, en i inicia el bloque IF, y en j termina en ENDIF.
                                //Como tenemos varios "caminos" de IF, los añadimos a una lista de ejecución.
                                List<bool> runstate = new List<bool>();
                                List<CMToken> runresults = new List<CMToken>();
                                ifblockcount = 1;
                                thenlocation = i;
                                onelse = false;
                                for (k = i + 1; k <= j; k++)
                                {
                                    if (tokenblock[k].type == ECMTokenType.ELSE || tokenblock[k].type == ECMTokenType.ELSEIF
                                        || tokenblock[k].type == ECMTokenType.ENDIF)
                                        ifblockcount--;
                                    if (tokenblock[k].type == ECMTokenType.IF) ifblockcount++;
                                    if (tokenblock[k].type == ECMTokenType.THEN && thenlocation == i && ifblockcount == 1) thenlocation = k;
                                    if (ifblockcount == 0)
                                    {
                                        //Acá queda entre i y k el ELSEIF/ELSE/ENDIF, con thenlocation teniendo el THEN.
                                        ntb = new List<CMToken>();
                                        CMToken tt;
                                        if (!onelse && thenlocation <= i) throw new System.FormatException("Se esperaba THEN.");
                                        while (thenlocation + 1 < k)
                                        {
                                            ntb.Add(tokenblock[thenlocation + 1]);
                                            tokenblock.RemoveAt(thenlocation + 1);
                                            k--;
                                            j--;
                                        }
                                        tokenblock.RemoveAt(thenlocation);
                                        j--;
                                        runresults.Add(RunBlock(ntb));
                                        //thenlocation queda justo después del booleano de ejecución
                                        ntb = new List<CMToken>();
                                        while (i + 1 < thenlocation)
                                        {
                                            ntb.Add(tokenblock[i + 1]);
                                            tokenblock.RemoveAt(i + 1);
                                            thenlocation--;
                                            j--;
                                        }

                                        //Si thenlocation == i, este es un else simple, sin  THEN
                                        if (thenlocation > i)
                                        {
                                            tokenblock.RemoveAt(i);
                                            j--;
                                            tt = RunBlock(ntb);
                                            if (tt.type == ECMTokenType.ERROR) throw new System.FormatException(tt.text);
                                            if (tt.type != ECMTokenType.BOOLEAN) throw new System.FormatException("Se esperaba booleano.");
                                        }
                                        else tt = new CMToken(ECMTokenType.BOOLEAN, true.ToString());
                                        runstate.Add(bool.Parse(tt.text));
                                        k = thenlocation = i;
                                    }

                                    //ELSEIF cierra y abre grupos
                                    if (tokenblock[k].type == ECMTokenType.ELSEIF || tokenblock[k].type == ECMTokenType.ELSE)
                                        ifblockcount++;
                                    onelse = false;
                                    if (tokenblock[i].type == ECMTokenType.ELSE) onelse = true;
                                }
                                tokenblock.RemoveAt(i);
                                //Ahora se analizan los resultados y se toma el primero que sea verdadero.
                                //Si el else no es el último de la lista entonces lo coloca de último en la lista.
                                if (runstate.Count - 1 > elseat && elsefound)
                                {
                                    runstate[elseat] = runstate[runstate.Count - 1];
                                    runstate[runstate.Count - 1] = true;
                                    CMToken tt = runresults[elseat];
                                    runresults[elseat] = runresults[runresults.Count - 1];
                                    runresults[runresults.Count] = tt;
                                }
                                while (runstate.Count > 0 && !runstate[0])
                                {
                                    runstate.RemoveAt(0);
                                    runresults.RemoveAt(0);
                                }
                                if (runstate.Count > 0) tokenblock.Insert(i, runresults[0]);
                                else tokenblock.Insert(i, new CMToken(ECMTokenType.UNKNOWN, undef, ECMDataType.NULL, tn));
                                break;

                            }
                        }
                        if (blockcount > 0) throw new System.FormatException("Existen condicionales sin cerrar.");
                    }
                }

                #endregion

                #region Operaciones

                //Para las operaciones dividimos los operadores por niveles, entre más arriba, más rápido se resuelve.
                //Nivel 1 - Operador OR
                //Nivel 2 - Operador AND
                //Nivel 3 - Operadores booleanos
                //Nivel 4 - + y -
                //Nivel 5 - * y /
                //Nivel 6 - ^


                #region Obtener Niveles y Reemplazar variables
                int cantidad_niveles = 6;
                int[] niveles = new int[cantidad_niveles];
                for (i = 0; i < cantidad_niveles; i++) niveles[i] = 0;
                for (i = 0; i < tokenblock.Count; i++)
                {
                    if (tokenblock[i].type == ECMTokenType.OR)
                        niveles[0]++;
                    if (tokenblock[i].type == ECMTokenType.AND)
                        niveles[1]++;
                    if (tokenblock[i].type == ECMTokenType.COMPARESYMBOL)
                        niveles[2]++;
                    if (tokenblock[i].type == ECMTokenType.PLUS || tokenblock[i].type == ECMTokenType.MINUS)
                        niveles[3]++;
                    if (tokenblock[i].type == ECMTokenType.TIMES || tokenblock[i].type == ECMTokenType.DIV)
                        niveles[4]++;
                    if (tokenblock[i].type == ECMTokenType.POW)
                        niveles[5]++;

                    if (tokenblock[i].type == ECMTokenType.VARIABLE)
                    {
                        tn = tokenblock[i].tokenNum;
                        tokenblock[i] = variables[tokenblock[i].text].Copy();
                        tokenblock[i].tokenNum = tn;
                    }
                }
                #endregion

                bool operable = false;

                for (i = 0; i < tokenblock.Count && tokenblock[i].type != ECMTokenType.EOF; i++)
                {
                    operated = false;
                    CMToken nt = new CMToken(ECMTokenType.UNKNOWN, undef, ECMDataType.NULL, tokenblock[0].tokenNum);

                    if (tokenblock[i].type == ECMTokenType.ERROR)
                        throw new System.FormatException(tokenblock[i].text);

                    if (tokenblock[i].type == ECMTokenType.NUMBER || tokenblock[i].type == ECMTokenType.STRING
                        || tokenblock[i].type == ECMTokenType.BOOLEAN || tokenblock[i].type == ECMTokenType.DATE
                        || tokenblock[i].type == ECMTokenType.DATETIME)
                    {
                        if (operable) throw new System.FormatException("No se esperaba " + tokenblock[i].text);
                        operable = true;
                    }
                    else if (i == 0) throw new System.FormatException("Se esperaba número o cadena.");
                    else
                    {
                        operable = false;
                        //if (tokenblock[i - 1].type != tokenblock[i + 1].type)
                        //    throw new System.FormatException("No se puede operar entre "
                        //        + tokenblock[i - 1].ToString() + " y " + tokenblock[i + 1].ToString()
                        //       + " porque son de tipos distintos.");

                        //Nivel 1 - Operador OR
                        if (tokenblock[i].type == ECMTokenType.OR && !operated
                            && niveles[1] == 0 && niveles[2] == 0 && niveles[3] == 0 && niveles[4] == 0)
                        {
                            nt = tokenblock[i - 1] | tokenblock[i + 1];
                            niveles[0]--;
                            operated = true;
                        }
                        //Nivel 2 - Operador AND
                        else if (tokenblock[i].type == ECMTokenType.AND && !operated
                            && niveles[2] == 0 && niveles[3] == 0 && niveles[4] == 0)
                        {
                            nt = tokenblock[i - 1] & tokenblock[i + 1];
                            niveles[1]--;
                            operated = true;
                        }
                        //Nivel 3 - Operadores BOOLEANOS
                        else if (compareymbols.Contains(tokenblock[i].text) && !operated
                            && niveles[3] == 0 && niveles[4] == 0)
                        {
                            switch (tokenblock[i].text)
                            {
                                case "=":
                                    nt = tokenblock[i - 1] == tokenblock[i + 1];
                                    break;
                                case "<":
                                    nt = tokenblock[i - 1] < tokenblock[i + 1];
                                    break;
                                case "<=":
                                case "=<":
                                    nt = tokenblock[i - 1] <= tokenblock[i + 1];
                                    break;
                                case ">":
                                    nt = tokenblock[i - 1] > tokenblock[i + 1];
                                    break;
                                case ">=":
                                case "=>":
                                    nt = tokenblock[i - 1] >= tokenblock[i + 1];
                                    break;
                                case "!=":
                                case "<>":
                                case "><":
                                    nt = tokenblock[i - 1] != tokenblock[i + 1];
                                    break;
                                default:
                                    throw new System.FormatException("No se reconoce " + tokenblock[i].text + ".");

                            }
                            niveles[2]--;
                            operated = true;
                        }
                        //Nivel 4 - Suma y resta
                        if ((tokenblock[i].type == ECMTokenType.PLUS || tokenblock[i].type == ECMTokenType.MINUS) && !operated
                            && niveles[4] == 0)
                        {
                            if (tokenblock[i].type == ECMTokenType.PLUS)
                                nt = tokenblock[i - 1] + tokenblock[i + 1];
                            else
                                nt = tokenblock[i - 1] - tokenblock[i + 1];
                            niveles[3]--;
                            operated = true;
                        }
                        //Nivel 5 Multiplicación y División
                        else if ((tokenblock[i].type == ECMTokenType.TIMES || tokenblock[i].type == ECMTokenType.DIV) && !operated)
                        {
                            if (tokenblock[i].type == ECMTokenType.TIMES)
                                nt = tokenblock[i - 1] * tokenblock[i + 1];
                            else
                                nt = tokenblock[i - 1] / tokenblock[i + 1];
                            niveles[4]--;
                            operated = true;
                        }
                        //Nivel 6 Potenciación
                        else if (tokenblock[i].type == ECMTokenType.POW && !operated)
                        {
                            nt = tokenblock[i - 1] ^ tokenblock[i + 1];
                            niveles[5]--;
                            operated = true;
                        }

                        if (nt.type != ECMTokenType.UNKNOWN && operated)
                        {
                            tokenblock.RemoveRange(i - 1, 3);
                            tokenblock.Insert(i - 1, nt);
                            operable = false;
                            i = -1;
                        }
                    }
                }
                #endregion

            }
            catch (Exception e)
            {
                retVal = new CMToken(ECMTokenType.ERROR, "En bloque de token " + tn.ToString() + ":" + e.Message);
            }
            if (tokenblock.Count == 2) retVal = tokenblock[0];
            return retVal;
        }
        #endregion

        #region Métodos públicos
        public CMParser()
        {
            mathsymbols.Add("+");
            mathsymbols.Add("-");
            mathsymbols.Add("*");
            mathsymbols.Add("/");
            mathsymbols.Add("^");

            compareymbols.Add("<");
            compareymbols.Add(">");
            compareymbols.Add("=");
            compareymbols.Add("<=");
            compareymbols.Add("=<");
            compareymbols.Add(">=");
            compareymbols.Add("=>");
            compareymbols.Add("!=");
            compareymbols.Add("<>");
            compareymbols.Add("><");

            nfi = new NumberFormatInfo();
            nfi.CurrencyDecimalSeparator = nfi.NumberDecimalSeparator = nfi.PercentDecimalSeparator = ",";
            nfi.CurrencyGroupSeparator = nfi.NumberGroupSeparator = nfi.PercentGroupSeparator = ".";
            nfi.PercentSymbol = "%";
            nfi.CurrencySymbol = "$";

        }
        private List<String> NewScript(string text)
        {
            variables = new Dictionary<string, CMToken>();
            entryText.Clear();
            entryText.Append(text);
            GetAllTokens();
            IdentifyTokens();
            ObtainVariables();
            RemoveIgnored();
            return CheckUndefined();
        }
        public List<String> NewScript(string text, Dictionary<string, CMToken> nd)
        {
            NewScript(text);
            NewDictionary(nd);
            return CheckUndefined();
        }
        public void AddDictionary(Dictionary<string, CMToken> nd)
        {
            foreach (CMToken t in tokens)
            {
                if (t.type == ECMTokenType.VARIABLE)
                {
                    if (nd.ContainsKey(t.text))
                    {
                        variables[t.text] = nd[t.text];
                    }
                }
            }
        }
        public void NewDictionary(Dictionary<string, CMToken> nd)
        {
            if (variables != null && variables.Count > 0)
            {
                List<String> keys = variables.Keys.ToList();

                for (int i = 0; i < keys.Count; i++)
                {
                    variables[keys[i]] = new CMToken(ECMTokenType.VARIABLE, undef, ECMDataType.NULL, 0);
                }
            }

            AddDictionary(nd);
        }
        public List<String> CheckUndefined()
        {
            List<String> retVal = new List<String>();
            foreach (CMToken t in tokens)
            {
                if (t.type == ECMTokenType.VARIABLE)
                {
                    if (variables[t.text].text == undef && !retVal.Contains(t.text)) retVal.Add(t.text);
                }

                if (t.type == ECMTokenType.ERROR)
                {
                    retVal.Add(t.text);
                }

            }
            return retVal;
        }
        public bool RunScript()
        {
            try
            {
                List<String> missing = CheckUndefined();
                if (missing.Count > 0)
                {
                    String missed = "";
                    while (missing.Count > 0)
                    {
                        missed += missing.First() + Environment.NewLine;
                        missing.RemoveAt(0);
                    }
                    throw new System.NullReferenceException(missed);
                }
                lastresult = RunBlock(tokens);

                //if (lastresult.formatstring == null || lastresult.formatstring == "")
                //if (lastresult.type == ECMTokenType.NUMBER)
                //{

                //}
                NewScript(entryText.ToString());
                if (lastresult.type == ECMTokenType.ERROR) throw new System.FormatException(lastresult.text);
                return true;
            }
            catch (FormatException e)
            {
                lastresult = new CMToken(ECMTokenType.ERROR, "Error al correr script: " + e.Message);
                return false;
            }
            catch (NullReferenceException e)
            {
                lastresult = new CMToken(ECMTokenType.ERROR, "Referencia Nula, por favor verifique la fórmula: " + e.Message);
                return false;
            }
            catch (Exception e)
            {
                lastresult = new CMToken(ECMTokenType.ERROR, "Error no controlado: " + e.Message);
            }
            return false;
        }
        public CMToken ResultToken()
        {
            if (lastresult.formatstring == null) lastresult.formatstring = "STRING";
            return lastresult;
        }
        public CMToken TokenFromString(String tofind)
        {
            int oldchar = currentChar;
            StringBuilder oldtext = entryText;

            currentChar = 0;
            entryText.Clear();

            entryText.Append(tofind);
            CMToken retVal = GetNextToken();

            currentChar = oldchar;
            entryText.Clear();
            entryText.Append(oldtext);

            return retVal;
        }
        #endregion  

    }
    public class CMToken
    {
        public String text;
        public ECMTokenType type;
        public ECMDataType format;
        public String formatstring;
        public int tokenNum;
        public NumberFormatInfo nfi;

        #region Construccion
        public CMToken(ECMTokenType type, String text, ECMDataType format, int tokenNum, String formatstring)
        {
            CMTokenBoot(type, text, format, tokenNum, formatstring);
        }
        public CMToken(ECMTokenType type, String text, ECMDataType format, int tokenNum)
        {
            CMTokenBoot(type, text, format, tokenNum, "");
        }
        public CMToken(ECMTokenType type, String text)
        {
            CMTokenBoot(type, text, ECMDataType.NULL, 0, "");
        }
        protected void CMTokenBoot(ECMTokenType type, String text, ECMDataType format, int tokenNum, String formatstring)
        {
            this.type = type;
            this.text = text;
            this.format = format;
            this.tokenNum = tokenNum;
            if (formatstring == "" || formatstring == null)
            {
                switch (this.format)
                {
                    case ECMDataType.DECIMAL:
                        //this.formatstring = "N";
                        break;
                }
            }
            else this.formatstring = formatstring;
            nfi = new NumberFormatInfo();
            nfi.CurrencyDecimalSeparator = nfi.NumberDecimalSeparator = nfi.PercentDecimalSeparator = ",";
            nfi.CurrencyGroupSeparator = nfi.NumberGroupSeparator = nfi.PercentGroupSeparator = ".";
            nfi.CurrencySymbol = "$";
            nfi.PercentSymbol = "%";
        }
        #endregion
        #region Métodos de formato
        new public String ToString()
        {
            String retVal = "";
            retVal = type.ToString();
            if (type == ECMTokenType.VARIABLE)
                retVal += " " + text;
            else if (type == ECMTokenType.NUMBER && formatstring != "" && formatstring != null)
                retVal += " " + Decimal.Parse(text, nfi).ToString(formatstring, NumberFormatInfo.CurrentInfo);
            else
                retVal += " '" + text + "'";
            retVal += ", orden " + tokenNum;
            return retVal;
        }
        new public String ToString(string format)
        {
            String retVal = "";

            if (format == "ERROR")
            {
                retVal = "orden " + tokenNum.ToString() + ", " + type.ToString() + " '" + text + "'";
            }
            return retVal;
        }
        public String ToResult()
        {
            String retVal = "";
            if (type == ECMTokenType.NUMBER && formatstring != "" && formatstring != null)
                //retVal = (Decimal.Parse(text, culture)).ToString(formatstring);
                retVal = Decimal.Parse(text, nfi).ToString(formatstring, nfi);
            else
                retVal = text;
            return retVal;
        }
        public String ToLocalFormatResult()
        {
            String retVal = "";
            if (type == ECMTokenType.NUMBER && formatstring != "" && formatstring != null)
                //retVal = (Decimal.Parse(text, culture)).ToString(formatstring);
                retVal = Decimal.Parse(text, nfi).ToString(formatstring, CultureInfo.CurrentCulture);
            else
                retVal = text;
            return retVal;
        }
        public CMToken Copy()
        {
            CMToken tt = new CMToken(type, text, format, tokenNum, formatstring);
            return tt;
        }
        public Decimal DecimalReturn()
        {
            Decimal retVal = 0M;
            if (type == ECMTokenType.NUMBER)
            {
                try
                {
                    retVal = Decimal.Parse(text, nfi);
                }
                catch (Exception)
                {
                    retVal = 0;
                }
            }
            return retVal;
        }
        #endregion
        #region Sobrecarga de operadores
        public static CMToken operator +(CMToken t1, CMToken t2)
        {
            CMToken tt = new CMToken(ECMTokenType.UNKNOWN, "", ECMDataType.NULL, t1.tokenNum);
            if (t1.type == ECMTokenType.NUMBER && t2.type == ECMTokenType.NUMBER)
            {
                tt = new CMToken(ECMTokenType.NUMBER,
                    (Decimal.Parse(t1.text, tt.nfi)
                    + Decimal.Parse(t2.text, tt.nfi)).ToString(tt.nfi), ECMDataType.DECIMAL, t1.tokenNum, t1.formatstring);
            }
            else if ((t1.type == ECMTokenType.NUMBER || t1.type == ECMTokenType.STRING)
                && (t2.type == ECMTokenType.STRING || t2.type == ECMTokenType.NUMBER))
            {
                tt = new CMToken(ECMTokenType.STRING, t1.text + t2.text, ECMDataType.STRING, t1.tokenNum, t1.formatstring);
            }
            else if (t1.type == ECMTokenType.DATE && t2.type == ECMTokenType.NUMBER)
            {
                tt = new CMToken(ECMTokenType.DATE,
                    (DateTime.ParseExact(t1.text, "dd/MM/yyyy", CultureInfo.InvariantCulture).AddDays(int.Parse(t2.text, tt.nfi))).ToString("dd/MM/yyyy"), ECMDataType.DATE, t1.tokenNum, t1.formatstring);
            }
            else if (t1.type == ECMTokenType.DATETIME && t2.type == ECMTokenType.NUMBER)
            {
                tt = new CMToken(ECMTokenType.DATETIME,
                    (DateTime.ParseExact(t1.text, "dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture).AddHours(int.Parse(t2.text, tt.nfi))).ToString("dd/MM/yyyy HH:mm"), ECMDataType.DATETIME, t1.tokenNum, t1.formatstring);
            }
            else
            {
                throw new System.ArgumentException("No se puede operar + entre " + t1.type.ToString() + " y " + t2.type.ToString());
            }
            tt.Reformat();
            return tt;
        }
        public static CMToken operator -(CMToken t1, CMToken t2)
        {
            CMToken tt = new CMToken(ECMTokenType.UNKNOWN, "", ECMDataType.NULL, t1.tokenNum);
            if (t1.type == ECMTokenType.NUMBER && t2.type == ECMTokenType.NUMBER)
            {
                tt = new CMToken(ECMTokenType.NUMBER,
                    (Decimal.Parse(t1.text, tt.nfi)
                    - Decimal.Parse(t2.text, tt.nfi)).ToString(tt.nfi), ECMDataType.DECIMAL, t1.tokenNum, t1.formatstring);
            }
            else if (t1.type == ECMTokenType.DATE && t2.type == ECMTokenType.NUMBER)
            {
                tt = new CMToken(ECMTokenType.DATE,
                    (DateTime.ParseExact(t1.text, "dd/MM/yyyy", CultureInfo.InvariantCulture).AddDays(-int.Parse(t2.text, tt.nfi))).ToString("dd/MM/yyyy"), ECMDataType.DATE, t1.tokenNum, t1.formatstring);
            }
            else if (t1.type == ECMTokenType.DATETIME && t2.type == ECMTokenType.NUMBER)
            {
                tt = new CMToken(ECMTokenType.DATETIME,
                    (DateTime.ParseExact(t1.text, "dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture).AddHours(-int.Parse(t2.text, tt.nfi))).ToString("dd/MM/yyyy HH:mm"), ECMDataType.DATETIME, t1.tokenNum, t1.formatstring);
            }
            else if (t1.type == ECMTokenType.DATE && t2.type == ECMTokenType.DATE)
            {
                tt = new CMToken(ECMTokenType.NUMBER,
                    (DateTime.ParseExact(t1.text, "dd/MM/yyyy", CultureInfo.InvariantCulture) - DateTime.ParseExact(t2.text, "dd/MM/yyyy", CultureInfo.InvariantCulture)).Days.ToString(tt.nfi), ECMDataType.DECIMAL, t1.tokenNum, "N0");
            }
            else if (t1.type == ECMTokenType.DATETIME && t2.type == ECMTokenType.DATETIME)
            {
                tt = new CMToken(ECMTokenType.NUMBER,
                    (DateTime.ParseExact(t1.text, "dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture) - DateTime.ParseExact(t2.text, "dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture)).TotalHours.ToString(tt.nfi), ECMDataType.DECIMAL, t1.tokenNum, "N0");
            }
            else
            {
                throw new System.ArgumentException("No se puede operar - entre " + t1.type.ToString() + " y " + t2.type.ToString());
            }
            tt.Reformat();
            return tt;
        }
        public static CMToken operator *(CMToken t1, CMToken t2)
        {
            CMToken tt = new CMToken(ECMTokenType.UNKNOWN, "", ECMDataType.NULL, t1.tokenNum);
            if (t1.type == ECMTokenType.NUMBER && t2.type == ECMTokenType.NUMBER)
            {
                tt = new CMToken(ECMTokenType.NUMBER,
                    (Decimal.Parse(t1.text, tt.nfi)
                    * Decimal.Parse(t2.text, tt.nfi)).ToString(tt.nfi), ECMDataType.DECIMAL, t1.tokenNum, t1.formatstring);
            }
            else
            {
                throw new System.ArgumentException("No se puede operar * entre " + t1.type.ToString() + " y " + t2.type.ToString());
            }
            tt.Reformat();
            return tt;
        }
        public static CMToken operator /(CMToken t1, CMToken t2)
        {
            CMToken tt = new CMToken(ECMTokenType.UNKNOWN, "", ECMDataType.NULL, t1.tokenNum);
            if (t1.type == ECMTokenType.NUMBER && t2.type == ECMTokenType.NUMBER)
            {
                try
                {
                    //tt = new CMToken(ECMTokenType.NUMBER,
                    //    (Decimal.Parse(t1.text) / Decimal.Parse(t2.text)).ToString(), ECMDataType.DECIMAL, t1.tokenNum, t1.formatstring);
                    tt = new CMToken(ECMTokenType.NUMBER,
                        (Decimal.Parse(t1.text, tt.nfi)
                        / Decimal.Parse(t2.text, tt.nfi)).ToString(tt.nfi), ECMDataType.DECIMAL, t1.tokenNum, "N9");
                }
                catch (Exception e)
                {
                    throw e;
                }
            }
            tt.Reformat();
            return tt;
        }
        public static CMToken operator ^(CMToken t1, CMToken t2)
        {
            CMToken tt = new CMToken(ECMTokenType.UNKNOWN, "", ECMDataType.NULL, t1.tokenNum);
            if (t1.type == ECMTokenType.NUMBER && t2.type == ECMTokenType.NUMBER)
            {
                tt = new CMToken(ECMTokenType.NUMBER,
                    (Math.Pow(Double.Parse(t1.text, tt.nfi), Double.Parse(t2.text, tt.nfi))).ToString(tt.nfi), ECMDataType.DECIMAL, t1.tokenNum, t1.formatstring);
            }
            else if (t1.type == ECMTokenType.DATE && t2.type == ECMTokenType.DATE)
            {
                tt = new CMToken(ECMTokenType.NUMBER,
                    CMFestivos.Fechas.Count(p => p <= DateTime.ParseExact(t1.text, "dd/MM/yyyy", CultureInfo.InvariantCulture) && DateTime.ParseExact(t2.text, "dd/MM/yyyy", CultureInfo.InvariantCulture) < p).ToString(tt.nfi), ECMDataType.DECIMAL, t1.tokenNum, "N0");
            }
            else
            {
                throw new System.ArgumentException("No se puede operar ^ entre " + t1.type.ToString() + " y " + t2.type.ToString());
            }
            tt.Reformat();
            return tt;
        }
        public static CMToken operator ==(CMToken t1, CMToken t2)
        {
            CMToken tt = new CMToken(ECMTokenType.BOOLEAN, false.ToString(), ECMDataType.BOOLEAN, t1.tokenNum);
            if (t1.type == t2.type)
            {
                if (t1.type == ECMTokenType.NUMBER)
                {
                    if (Decimal.Parse(t1.text, tt.nfi) == Decimal.Parse(t2.text, tt.nfi))
                        tt.text = true.ToString();
                }
                else
                {
                    if (t1.text.ToUpper().Equals(t2.text.ToUpper()))
                        tt.text = true.ToString();
                }
            }
            return tt;
        }
        public static CMToken operator >(CMToken t1, CMToken t2)
        {
            CMToken tt = new CMToken(ECMTokenType.BOOLEAN, false.ToString(), ECMDataType.BOOLEAN, t1.tokenNum);
            if (t1.type == ECMTokenType.NUMBER && t2.type == ECMTokenType.NUMBER)
            {
                if (Decimal.Parse(t1.text, tt.nfi)
                    > Decimal.Parse(t2.text, tt.nfi)) tt.text = true.ToString();
            }
            else if (t1.type == ECMTokenType.DATE && t2.type == ECMTokenType.DATE)
            {
                if (DateTime.ParseExact(t1.text, "dd/MM/yyyy", CultureInfo.InvariantCulture)
                    > DateTime.ParseExact(t2.text, "dd/MM/yyyy", CultureInfo.InvariantCulture)) tt.text = true.ToString();
            }
            else if (t1.type == ECMTokenType.DATETIME && t2.type == ECMTokenType.DATETIME)
            {
                if (DateTime.ParseExact(t1.text, "dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture)
                    > DateTime.ParseExact(t2.text, "dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture)) tt.text = true.ToString();
            }
            else throw new System.ArgumentException("No se puede operar > entre " + t1.type.ToString() + " y " + t2.type.ToString());
            return tt;
        }
        public static CMToken operator >=(CMToken t1, CMToken t2)
        {
            CMToken tt = new CMToken(ECMTokenType.BOOLEAN, false.ToString(), ECMDataType.BOOLEAN, t1.tokenNum);
            if (t1.type == ECMTokenType.NUMBER && t2.type == ECMTokenType.NUMBER)
            {
                if (Decimal.Parse(t1.text, tt.nfi)
                    >= Decimal.Parse(t2.text, tt.nfi)) tt.text = true.ToString();
            }
            else if (t1.type == ECMTokenType.DATE && t2.type == ECMTokenType.DATE)
            {
                if (DateTime.ParseExact(t1.text, "dd/MM/yyyy", CultureInfo.InvariantCulture)
                    >= DateTime.ParseExact(t2.text, "dd/MM/yyyy", CultureInfo.InvariantCulture)) tt.text = true.ToString();
            }
            else if (t1.type == ECMTokenType.DATETIME && t2.type == ECMTokenType.DATETIME)
            {
                if (DateTime.ParseExact(t1.text, "dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture)
                    >= DateTime.ParseExact(t2.text, "dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture)) tt.text = true.ToString();
            }
            else throw new System.ArgumentException("No se puede operar < entre " + t1.type.ToString() + " y " + t2.type.ToString());
            return tt;
        }
        public static CMToken operator <(CMToken t1, CMToken t2)
        {
            CMToken tt = new CMToken(ECMTokenType.BOOLEAN, false.ToString(), ECMDataType.BOOLEAN, t1.tokenNum);
            if (t1.type == ECMTokenType.NUMBER && t2.type == ECMTokenType.NUMBER)
            {
                if (Decimal.Parse(t1.text, tt.nfi)
                    < Decimal.Parse(t2.text, tt.nfi)) tt.text = true.ToString();
            }
            else if (t1.type == ECMTokenType.DATE && t2.type == ECMTokenType.DATE)
            {
                if (DateTime.ParseExact(t1.text, "dd/MM/yyyy", CultureInfo.InvariantCulture)
                    < DateTime.ParseExact(t2.text, "dd/MM/yyyy", CultureInfo.InvariantCulture)) tt.text = true.ToString();
            }
            else if (t1.type == ECMTokenType.DATETIME && t2.type == ECMTokenType.DATETIME)
            {
                if (DateTime.ParseExact(t1.text, "dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture)
                    < DateTime.ParseExact(t2.text, "dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture)) tt.text = true.ToString();
            }
            else throw new System.ArgumentException("No se puede operar < entre " + t1.type.ToString() + " y " + t2.type.ToString());
            return tt;
        }
        public static CMToken operator <=(CMToken t1, CMToken t2)
        {
            CMToken tt = new CMToken(ECMTokenType.BOOLEAN, false.ToString(), ECMDataType.BOOLEAN, t1.tokenNum);
            if (t1.type == ECMTokenType.NUMBER && t2.type == ECMTokenType.NUMBER)
            {
                if (Decimal.Parse(t1.text, tt.nfi)
                    <= Decimal.Parse(t2.text, tt.nfi)) tt.text = true.ToString();
            }
            else if (t1.type == ECMTokenType.DATE && t2.type == ECMTokenType.DATE)
            {
                if (DateTime.ParseExact(t1.text, "dd/MM/yyyy", CultureInfo.InvariantCulture)
                    <= DateTime.ParseExact(t2.text, "dd/MM/yyyy", CultureInfo.InvariantCulture)) tt.text = true.ToString();
            }
            else if (t1.type == ECMTokenType.DATETIME && t2.type == ECMTokenType.DATETIME)
            {
                if (DateTime.ParseExact(t1.text, "dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture)
                    <= DateTime.ParseExact(t2.text, "dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture)) tt.text = true.ToString();
            }
            else throw new System.ArgumentException("No se puede operar <= entre " + t1.type.ToString() + " y " + t2.type.ToString());
            return tt;
        }
        public static CMToken operator !=(CMToken t1, CMToken t2)
        {
            CMToken tt = new CMToken(ECMTokenType.BOOLEAN, false.ToString(), ECMDataType.BOOLEAN, t1.tokenNum);
            if ((t1.type != t2.type) || (t1.text != t2.text)) tt.text = true.ToString();
            return tt;
        }
        public static CMToken operator &(CMToken t1, CMToken t2)
        {
            CMToken tt = new CMToken(ECMTokenType.BOOLEAN, false.ToString(), ECMDataType.BOOLEAN, t1.tokenNum);
            if (t1.type == ECMTokenType.BOOLEAN && t2.type == ECMTokenType.BOOLEAN)
            {
                if (t1.text == true.ToString() && t2.text == true.ToString()) tt.text = true.ToString();
            }
            else throw new System.ArgumentException("No se puede operar AND entre " + t1.type.ToString() + " y " + t2.type.ToString());
            return tt;
        }
        public static CMToken operator |(CMToken t1, CMToken t2)
        {
            CMToken tt = new CMToken(ECMTokenType.BOOLEAN, false.ToString(), ECMDataType.BOOLEAN, t1.tokenNum);
            if (t1.type == ECMTokenType.BOOLEAN && t2.type == ECMTokenType.BOOLEAN)
            {
                if (t1.text == true.ToString() || t2.text == true.ToString()) tt.text = true.ToString();
            }
            else throw new System.ArgumentException("No se puede operar OR entre " + t1.type.ToString() + " y " + t2.type.ToString());
            return tt;
        }
        #endregion
        #region Metodos internos
        protected void Reformat()
        {
            switch (format)
            {
                case ECMDataType.DECIMAL:
                    String pastformat = formatstring[0].ToString();
                    formatstring = "N" + (Decimal.Parse(formatstring.Substring(1)) + (pastformat == "P" ? 2 : 0)).ToString();
                    if (nfi == null || formatstring == null || formatstring == "") throw new System.ArgumentException("No se encuentra el formato del token.");
                    text = Decimal.Parse(text, nfi).ToString(formatstring, nfi).Replace("$", "");
                    formatstring = pastformat + (Decimal.Parse(formatstring.Substring(1)) - (pastformat == "P" ? 2 : 0)).ToString();
                    break;
                case ECMDataType.STRING:
                    break;
                case ECMDataType.DATE:
                    break;
            }

        }
        protected void Reformat(String fs1, String fs2)
        {

        }
        #endregion
    }
    public enum ECMTokenType
    {
        IDENTIFIER,
        L_IDENTIFIER,
        INTEGER,
        EQUALS,
        NOT_EQUAL,
        LIKE,
        LPAREN,
        RPAREN,
        QUOTE,
        LITERAL,
        LESS,
        GREATER,
        LESS_OR_EQUAL,
        GREATER_OR_EQUAL,
        PLUS,
        MINUS,
        DIV,
        TIMES,
        IF,
        THEN,
        ELSE,
        ELSEIF,
        ENDIF,
        ASSIGN,
        LBLOCK, RBLOCK, ENDSTMT,
        EOF = 9999,
        UNKNOWN,
        SYMBOL,
        MATHSYMBOL,
        COMPARESYMBOL,
        PARENTHESES,
        NUMBER,
        DATE,
        DATETIME,
        IGNORE,
        OR,
        AND,
        VARIABLE,
        BOOLEAN,
        ERROR,
        STRING,
        POW
    }
    public enum ECMDataType
    {
        SUMA_LATERAL,
        VARIABLE,
        BOOLEAN,
        DECIMAL,
        STRING,
        DATE,
        DATETIME,
        FORMULA,
        OPERATOR,
        NULL
    }

    public static class CMFestivos
    {
        public static List<DateTime> Fechas { get; set; }
    }
}
