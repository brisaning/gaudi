using AutoMapper;
using log4net;
using OfficeOpenXml;
using OfficeOpenXml.DataValidation;
using OfficeOpenXml.FormulaParsing.LexicalAnalysis;
using OfficeOpenXml.Style;
using SNS.AUD.BLL.DataContracts;
using SNS.AUD.DAL.Model;
using SNS.Utils;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web.ModelBinding;

namespace SNS.AUD.BLL.Adapters
{
    public class MuestraAd
    {
        protected static readonly ILog log = LogManager.GetLogger(typeof(MuestraAd));
        protected static MuestraAd objControl = null;
        protected static IMapper Map = null;
        public MuestraAd()
        {
            MapperConfiguration MuestraConfig = new MapperConfiguration(cfg => cfg.CreateMap<Muestra, MuestraDC>());
            Map = MuestraConfig.CreateMapper();
        }
        public static MuestraAd Instance
        {
            get
            {
                if (objControl == null)
                    objControl = new MuestraAd();
                return objControl;
            }
        }

        public async Task<MuestraDC> GetById(Guid id)
        {
            try
            {
                Muestra result = null;
                using (AUDEntities db = new AUDEntities())
                {
                    result = await db.Muestra.FirstOrDefaultAsync(p => p.IdConjuntoDatos == id);
                }
                return Map.Map<Muestra, MuestraDC>(result);
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }

        public async Task<MuestraDC> Add(MuestraDC model, string path, string username)
        {
            try
            {
                List<string> Errors = new List<string>();

                ConjuntoDatosDC cd = await ConjuntoDatosAd.Instance.GetById(model.IdConjuntoDatos);
                RegistroXML registroXML = await ConjuntoDatosAd.Instance.GetEmpyRegistroXML(cd.Id);
                List<ColumnaDC> Columnas = await ColumnaAd.Instance.GetList(model.IdConjuntoDatos);

                //Si la eps no suministra plantilla 
                if (model.SinPlantilla)
                {
                    using (AUDEntities db = new AUDEntities())
                    {
                        ConjuntoDatos conjuntoDatos = await db.ConjuntoDatos.FindAsync(model.IdConjuntoDatos);
                        conjuntoDatos.Estado = (int)Enums.EEstadoConjuntoDatos.Verificacion;
                        conjuntoDatos.UsuarioMod = username;
                        conjuntoDatos.FechaMod = DateTime.Now;

                        //Tipo de datos que se evaluan Cumple/No Cumple y Cumple/No Aplica
                        List<Guid> TipoDato = new List<Guid>() { new Guid("0DB051F7-DB5D-4213-8F9D-41C79D2C36CC"),
                        new Guid("02BE90CF-BF31-4826-ADA3-EB95072B7B4C"),
                        new Guid("D77AD9A8-5635-4644-B762-D9C039D2304B") };

                        foreach (ColumnaDC col in Columnas.Where(p => TipoDato.Contains(p.IdCfgTipoDato)))
                        {
                            EvalConjunto Current = new EvalConjunto()
                            {
                                IdConjuntoDatos = model.IdConjuntoDatos,
                                IdColumna = col.Id,
                                Cumple = 0,
                                NoCumple = 1,
                                UsuarioReg = username,
                                FechaReg = DateTime.Now,
                                UsuarioMod = username,
                                FechaMod = DateTime.Now
                            };

                            EvalConjunto e = await db.EvalConjunto.FindAsync(Current.IdConjuntoDatos, Current.IdColumna);

                            if (e == null)
                            {
                                db.EvalConjunto.Add(Current);
                            }
                            else
                            {
                                e.Cumple = Current.Cumple;
                                e.NoCumple = Current.NoCumple;
                                e.UsuarioMod = username;
                                e.FechaMod = DateTime.Now;
                            }
                        }

                        await db.SaveChangesAsync(username);
                    }
                }
                else if (model.SinPlantillaNA)
                {
                    var id= Guid.NewGuid();
                    RegistroXML xmlNA = new RegistroXML()
                    {
                        Activo = true,
                        Columnas = new List<ColumnaXML>(),
                        Id = id,
                        IdConjuntoDatos = model.IdConjuntoDatos,
                        Orden = 0
                    };


                        Registro r = new Registro()
                        {
                            Id = id,
                            IdConjuntoDatos = model.IdConjuntoDatos,
                            Orden =0,
                            RegistroXML = Serializer.SerializeToXml(xmlNA),
                            Activo = true,
                            UsuarioReg = username,
                            FechaReg = DateTime.Now,
                            UsuarioMod = username,
                            FechaMod = DateTime.Now,
                            Noaplica=true
                        };                     

                    using (AUDEntities db = new AUDEntities())
                    {
                        ConjuntoDatos conjuntoDatos = await db.ConjuntoDatos.FindAsync(model.IdConjuntoDatos);
                        conjuntoDatos.Estado = (int)Enums.EEstadoConjuntoDatos.Muestreo;
                        conjuntoDatos.UsuarioMod = username;
                        conjuntoDatos.FechaMod = DateTime.Now;
                        db.Registro.Add(r);
                        await db.SaveChangesAsync(username);
                    }



                }
                else
                {
                    List<CfgColumnaMuestraDC> muestra = await CfgColumnaMuestraAd.Instance.GetList(cd.IdCfgConjuntoDatos);
                    
                    // Se toma variable Repositorio del we.config
                    var folder = System.Configuration.ConfigurationManager.AppSettings["Repositorio"];
                    path = Path.Combine(folder, "Temp", username);

                    //path = Path.Combine(path, "Temp", username);
                    if (!Directory.Exists(path))
                        Directory.CreateDirectory(path);

                    // Ajuste para cambio de nombre de archivo para evitar sobreescribir
                    //string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                    string timestamp = DateTime.Now.ToString("yyyyMMdd_HH");

                    path = Path.Combine(path, model.IdCfgMuestra + "_" + timestamp + ".xlsx");
                    
                    //path = Path.Combine(path, model.IdCfgMuestra + ".xlsx");
                    
                    ByteArrayToFile(path, Convert.FromBase64String(model.Base64));

                    List<RegistroXML> regList = new List<RegistroXML>();
                    List<string> stringList = new List<string>();

                    // Ajuste 11-08-2025:Mejora 1 
                    CfgMuestraDC muestraA = await CfgMuestraAd.Instance.GetById(model.IdCfgMuestra);

                    int totalRegistros = 0;
                    int CuentaErrores = 0;

                    byte[] bin = File.ReadAllBytes(path);
                    using (MemoryStream stream = new MemoryStream(bin))
                    using (ExcelPackage excelPackage = new ExcelPackage(stream))
                    {
                        ExcelWorksheet ws = excelPackage.Workbook.Worksheets["Información"];
                        if (ws == null)
                            throw new InvalidOperationException("Hoja Información no existe");

                        totalRegistros = ws.Dimension.End.Row - 1;
                        if (totalRegistros == 0)
                            throw new InvalidOperationException("Información vacía");

                        CfgRangoMuestraDC rango = await CfgRangoMuestraAd.Instance.GetById(model.IdCfgMuestra, totalRegistros);
                        if (rango == null)
                            throw new InvalidOperationException(string.Format("No se encontro rango para el total de registros {0}", totalRegistros));

                        //loop all rows
                        for (int i = ws.Dimension.Start.Row + 1; i <= ws.Dimension.End.Row; i++)
                        {
                            RegistroXML reg = Generics.Clone<RegistroXML>(registroXML);
                            string sReg = "";
                            for (int j = ws.Dimension.Start.Column; j <= ws.Dimension.End.Column; j++)
                            {
                                ColumnaXML col = reg.Columnas.FirstOrDefault(p => p.Orden == j);
                                if (ws.Cells[i, j].Value != null)
                                {
                                    if (col.Tipo == Enums.ETipoDato.Lista && !col.Valores.Contains(ws.Cells[i, j].Value))
                                    {
                                        Errors.Add(string.Format("Valor inválido {0} registro {1}{2}", ws.Cells[i, j].Text, ColumnName(j), i));
                                        CuentaErrores = CuentaErrores + 1;
                                    }
                                    else if (col.Tipo == Enums.ETipoDato.Fecha)
                                    {
                                        DateTime dt = DateTime.MinValue;

                                        if (ws.Cells[i, j].Value.GetType() == typeof(DateTime))
                                        {
                                            dt = (DateTime)ws.Cells[i, j].Value;
                                        }
                                        else if (ws.Cells[i, j].Value.GetType() == typeof(double))
                                        {
                                            dt = DateTime.FromOADate((double)ws.Cells[i, j].Value);
                                        }
                                        else
                                        {
                                            if (!DateTime.TryParseExact(ws.Cells[i, j].Text, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out dt))
                                                DateTime.TryParseExact(ws.Cells[i, j].Text, ws.Cells[i, j].Style.Numberformat.Format, CultureInfo.InvariantCulture, DateTimeStyles.None, out dt);
                                        }

                                        if (dt == DateTime.MinValue)
                                        {
                                            Errors.Add(string.Format("Formato inválido {0} registro {1}{2} {3}", ws.Cells[i, j].Text, ColumnName(j), i, "dd/mm/aaaa"));
                                            CuentaErrores = CuentaErrores + 1;
                                        }
                                        else
                                            col.Valor = dt.ToString("dd/MM/yyyy");
                                    }
                                    else if (col.Tipo == Enums.ETipoDato.FechaHora)
                                    {
                                        DateTime dt = DateTime.MinValue;

                                        if (ws.Cells[i, j].Value.GetType() == typeof(DateTime))
                                        {
                                            dt = (DateTime)ws.Cells[i, j].Value;
                                        }
                                        else if (ws.Cells[i, j].Value.GetType() == typeof(double))
                                        {
                                            dt = DateTime.FromOADate((double)ws.Cells[i, j].Value);
                                        }
                                        else
                                        {
                                            if (!DateTime.TryParseExact(ws.Cells[i, j].Text, "dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out dt))
                                                DateTime.TryParseExact(ws.Cells[i, j].Text, ws.Cells[i, j].Style.Numberformat.Format, CultureInfo.InvariantCulture, DateTimeStyles.None, out dt);

                                        }

                                        if (dt == DateTime.MinValue)
                                        {
                                            Errors.Add(string.Format("Formato inválido {0} registro {1}{2} {3}", ws.Cells[i, j].Text, ColumnName(j), i, "dd/mm/aaaa HH:mm"));
                                            CuentaErrores = CuentaErrores + 1;
                                        }
                                        else
                                            col.Valor = dt.ToString("dd/MM/yyyy HH:mm");
                                    }
                                    else
                                    {
                                        col.Valor = ws.Cells[i, j].Text;
                                    }
                                    if (ws.Cells[i, j].Value.GetType() == typeof(DateTime))
                                    {
                                        sReg += "[" + ws.Cells[i, j].Value + "]";
                                    }
                                    else
                                    {
                                        sReg += "[" + ws.Cells[i, j].Text + "]";
                                    }
                                }
                                else
                                {
                                    Errors.Add(string.Format("Valor requerido registro {0}{1}", ColumnName(j), i));
                                    CuentaErrores = CuentaErrores + 1;
                                }
                            }
                            regList.Add(reg);
                            stringList.Add(sReg);
                            if (CuentaErrores > 4)
                            {
                                Errors.Add("<br/><p> Valide todo su archivo teniendo en cuenta estos errores </p>");
                                throw new InvalidOperationException(string.Join("<br/>", Errors.ToArray()));
                            }
                        }
                    }

                    var duplicateKeys = stringList.GroupBy(x => x)
                        .Where(group => group.Count() > 1)
                        .Select(group => group.Key);

                    foreach (string d in duplicateKeys.ToList())
                        Errors.Add(string.Format("Registro duplicado {0}", d));

                    if (0 < Errors.Count)
                        throw new InvalidOperationException(string.Join("<br/>", Errors.ToArray()));

                    //CfgMuestraDC muestraA = await CfgMuestraAd.Instance.GetById(model.IdCfgMuestra);

                    CfgRangoMuestraDC rango1 = await CfgRangoMuestraAd.Instance.GetById(model.IdCfgMuestra, totalRegistros);
                    if (rango1 == null)
                        throw new InvalidOperationException(string.Format("No se encontro rango para el total de registros {0}", totalRegistros));

                    Generics.Shuffle<RegistroXML>(regList);

                    int TotalAuditar = 0;

                    if (muestraA.Nombre == "Grupo1")
                    {
                        TotalAuditar = rango1.Porcentaje;
                    }
                    else if (muestraA.Nombre == "Grupo2")
                    {
                        TotalAuditar = rango1.Porcentaje;
                    }
                    else if (muestraA.Nombre == "Grupo3")
                    {
                        TotalAuditar = rango1.Porcentaje;
                    }
                    else if (muestraA.Nombre == "Grupo4")
                    {
                        TotalAuditar = rango1.Porcentaje;
                    }
                    else if (muestraA.Nombre == "Grupo5")
                    {
                        TotalAuditar = rango1.Porcentaje;
                    }
                    else
                    {
                        TotalAuditar = (int)Math.Sqrt(Convert.ToDouble(totalRegistros)) + 1;
                        TotalAuditar = (int)(TotalAuditar * (rango1.Porcentaje / 100D));
                    }
                    
                    //TotalAuditar = (int)(TotalAuditar * (rango.Porcentaje / 100D));
                    regList = regList.Skip(0).Take(TotalAuditar).ToList();
                    regList = await ConjuntoDatosAd.Instance.ValidatePlantilla(model.IdConjuntoDatos, regList, username);

                    List<Registro> ToAdd = new List<Registro>();
                    int orden = 0;
                    regList.ForEach(p =>
                    {
                        p.Id = Guid.NewGuid();
                        p.IdConjuntoDatos = model.IdConjuntoDatos;
                        p.Orden = orden++;
                        Registro r = new Registro()
                        {
                            Id = p.Id,
                            IdConjuntoDatos = p.IdConjuntoDatos,
                            Orden = p.Orden,
                            RegistroXML = Serializer.SerializeToXml(p),
                            Activo = true,
                            UsuarioReg = username,
                            FechaReg = DateTime.Now,
                            UsuarioMod = username,
                            FechaMod = DateTime.Now
                        };
                        ToAdd.Add(r);
                    });

                    using (AUDEntities db = new AUDEntities())
                    {
                        ConjuntoDatos conjuntoDatos = await db.ConjuntoDatos.FindAsync(model.IdConjuntoDatos);
                        conjuntoDatos.Estado = (int)Enums.EEstadoConjuntoDatos.Muestreo;
                        conjuntoDatos.UsuarioMod = username;
                        conjuntoDatos.FechaMod = DateTime.Now;

                        db.Registro.AddRange(ToAdd);
                        await db.SaveChangesAsync(username);
                    }
                }

                return model;
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }
        public async Task<byte[]> GetPlantilla(Guid id, String folder, string username)
        {
            try
            {
                ConjuntoDatosDC cd = await ConjuntoDatosAd.Instance.GetById(id);
                List<CfgColumnaMuestraDC> muestra = await CfgColumnaMuestraAd.Instance.GetList(cd.IdCfgConjuntoDatos);
                List<ColumnaDC> columnas = await ColumnaAd.Instance.GetList(cd.Id);

                using (ExcelPackage excelPackage = new ExcelPackage())
                {
                    //Set some properties of the Excel document
                    excelPackage.Workbook.Properties.Author = "SNS.GAUDI";
                    excelPackage.Workbook.Properties.Title = "Plantilla";
                    excelPackage.Workbook.Properties.Subject = "Plantilla";
                    excelPackage.Workbook.Properties.Created = DateTime.Now;

                    //Create the WorkSheet
                    ExcelWorksheet ws = excelPackage.Workbook.Worksheets.Add("Información");
                    ws.Row(1).Style.Fill.PatternType = ExcelFillStyle.Solid;
                    ws.Row(1).Style.Fill.BackgroundColor.SetColor(Color.Silver);
                    ws.Row(1).Height = 50;
                    ws.Row(1).Style.WrapText = true;
                    ws.Protection.IsProtected = false;

                    ExcelWorksheet valSheet = excelPackage.Workbook.Worksheets.Add("Val");
                    valSheet.Hidden = eWorkSheetHidden.VeryHidden;
                    valSheet.Protection.IsProtected = true;
                    valSheet.Protection.SetPassword(cd.Id.ToString());


                    foreach (CfgColumnaMuestraDC c in muestra)
                    {
                        ColumnaDC col = columnas.FirstOrDefault(p => p.IdCfgColumna == c.IdCfgColumna);
                        ws.Cells[1, col.Orden].Value = col.Orden + ". " + col.Nombre;
                        ws.Cells[1, col.Orden].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        ws.Cells[1, col.Orden].Style.Fill.BackgroundColor.SetColor(Color.Silver);
                        ws.Cells[1, col.Orden].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                        ws.Cells[1, col.Orden].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Column(col.Orden).Width = 30;

                        if (col.ETipoDato == Enums.ETipoDato.Lista)
                        {
                            string ColName = ColumnName(c.Orden);
                            int index = 0;
                            List<string> Valores = await CfgValorTipoAd.Instance.GetStringList(col.IdCfgTipoDato);
                            foreach (string valor in Valores)
                            {
                                index++;
                                valSheet.Cells[index, col.Orden].Value = valor;
                                valSheet.Cells[index, col.Orden].Style.Locked = true;
                            }

                            var val = ws.DataValidations.AddListValidation(ColName + ":" + ColName);
                            val.ShowErrorMessage = true;
                            val.ErrorStyle = ExcelDataValidationWarningStyle.warning;
                            val.ErrorTitle = "Valor Inválido";
                            val.Error = "Seleccione un valor de la Lista";
                            val.AllowBlank = false;
                            val.Formula.ExcelFormula = "=" + "'Val'!$" + ColName + "$1:$" + ColName + "$" + index;
                        }

                        if (col.ETipoDato == Enums.ETipoDato.Fecha)
                        {
                            ws.Cells[1, col.Orden].Value = ws.Cells[1, col.Orden].Value + " (dd/mm/aaaa)";
                            ws.Cells[ColumnName(c.Orden) + ":" + ColumnName(c.Orden)].Style.Numberformat.Format = "dd/MM/yyyy";
                        }
                        if (col.ETipoDato == Enums.ETipoDato.FechaHora)
                        {
                            ws.Cells[1, col.Orden].Value = ws.Cells[1, col.Orden].Value + " (dd/mm/yyyy HH:mm)";
                            ws.Cells[ColumnName(c.Orden) + ":" + ColumnName(c.Orden)].Style.Numberformat.Format = "dd/MM/yyyy HH:mm";
                        }
                        if (col.ETipoDato == Enums.ETipoDato.Numero)
                        {
                            ws.Cells[ColumnName(c.Orden) + ":" + ColumnName(c.Orden)].Style.Numberformat.Format = "0";
                        }
                    }
                    string path = Path.Combine(folder, "Temp", username);
                    if (!Directory.Exists(path))
                        Directory.CreateDirectory(path);

                    path = Path.Combine(path, id.ToString() + ".xlsx");
                    FileInfo fi = new FileInfo(path);
                    excelPackage.SaveAs(fi);
                    return File.ReadAllBytes(path);
                }
            }
            catch (Exception ex)
            {
                log.Error(ex);
                return null;
            }
        }
        public async Task<byte[]> GetCfgPlantilla(Guid id, String folder, string username)
        {
            try
            {
                List<CfgColumnaMuestraDC> muestra = await CfgColumnaMuestraAd.Instance.GetList(id);
                List<CfgColumnaDC> columnas = await CfgColumnaAd.Instance.GetList(id);

                using (ExcelPackage excelPackage = new ExcelPackage())
                {
                    //Set some properties of the Excel document
                    excelPackage.Workbook.Properties.Author = "SNS.GAUDI";
                    excelPackage.Workbook.Properties.Title = "Plantilla";
                    excelPackage.Workbook.Properties.Subject = "Plantilla";
                    excelPackage.Workbook.Properties.Created = DateTime.Now;

                    //Create the WorkSheet
                    ExcelWorksheet ws = excelPackage.Workbook.Worksheets.Add("Información");
                    ws.Row(1).Style.Fill.PatternType = ExcelFillStyle.Solid;
                    ws.Row(1).Style.Fill.BackgroundColor.SetColor(Color.Silver);
                    ws.Row(1).Height = 50;
                    ws.Row(1).Style.WrapText = true;
                    ws.Protection.IsProtected = false;

                    ExcelWorksheet valSheet = excelPackage.Workbook.Worksheets.Add("Val");
                    valSheet.Hidden = eWorkSheetHidden.VeryHidden;
                    valSheet.Protection.IsProtected = true;
                    valSheet.Protection.SetPassword(id.ToString());


                    foreach (CfgColumnaMuestraDC c in muestra)
                    {
                        CfgColumnaDC col = columnas.FirstOrDefault(p => p.Id == c.IdCfgColumna);
                        ws.Cells[1, col.Orden].Value = col.Orden + ". " + col.Nombre;
                        ws.Cells[1, col.Orden].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        ws.Cells[1, col.Orden].Style.Fill.BackgroundColor.SetColor(Color.Silver);
                        ws.Cells[1, col.Orden].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                        ws.Cells[1, col.Orden].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Column(col.Orden).Width = 30;

                        if (col.ETipoDato == Enums.ETipoDato.Lista)
                        {
                            string ColName = ColumnName(c.Orden);
                            int index = 0;
                            List<string> Valores = await CfgValorTipoAd.Instance.GetStringList(col.IdCfgTipoDato);
                            foreach (string valor in Valores)
                            {
                                index++;
                                valSheet.Cells[index, col.Orden].Value = valor;
                                valSheet.Cells[index, col.Orden].Style.Locked = true;
                            }

                            var val = ws.DataValidations.AddListValidation(ColName + ":" + ColName);
                            val.ShowErrorMessage = true;
                            val.ErrorStyle = ExcelDataValidationWarningStyle.warning;
                            val.ErrorTitle = "Valor Inválido";
                            val.Error = "Seleccione un valor de la Lista";
                            val.AllowBlank = false;
                            val.Formula.ExcelFormula = "=" + "'Val'!$" + ColName + "$1:$" + ColName + "$" + index;
                        }

                        if (col.ETipoDato == Enums.ETipoDato.Fecha)
                        {
                            ws.Cells[1, col.Orden].Value = ws.Cells[1, col.Orden].Value + " (dd/mm/aaaa)";
                            ws.Cells[ColumnName(c.Orden) + ":" + ColumnName(c.Orden)].Style.Numberformat.Format = "dd/MM/yyyy";
                        }
                        if (col.ETipoDato == Enums.ETipoDato.FechaHora)
                        {
                            ws.Cells[1, col.Orden].Value = ws.Cells[1, col.Orden].Value + " (dd/mm/yyyy HH:mm)";
                            ws.Cells[ColumnName(c.Orden) + ":" + ColumnName(c.Orden)].Style.Numberformat.Format = "dd/MM/yyyy HH:mm";
                        }
                        if (col.ETipoDato == Enums.ETipoDato.Numero)
                        {
                            ws.Cells[ColumnName(c.Orden) + ":" + ColumnName(c.Orden)].Style.Numberformat.Format = "0";
                        }
                    }
                    string path = Path.Combine(folder, "Temp", username);
                    if (!Directory.Exists(path))
                        Directory.CreateDirectory(path);

                    path = Path.Combine(path, id.ToString() + ".xlsx");
                    FileInfo fi = new FileInfo(path);
                    excelPackage.SaveAs(fi);
                    return File.ReadAllBytes(path);
                }
            }
            catch (Exception ex)
            {
                log.Error(ex);
                return null;
            }
        }
        private string ColumnName(int index)
        {
            int dividend = index;
            string columnName = String.Empty;
            int modulo;

            while (dividend > 0)
            {
                modulo = (dividend - 1) % 26;
                columnName = Convert.ToChar(65 + modulo).ToString() + columnName;
                dividend = (dividend - modulo) / 26;
            }

            return columnName;
        }
        private bool ByteArrayToFile(string fileName, byte[] byteArray)
        {
            try
            {
                using (var fs = new FileStream(fileName, FileMode.Create, FileAccess.Write))
                {
                    fs.Write(byteArray, 0, byteArray.Length);
                    return true;
                }
            }
            catch (Exception ex)
            {
                log.Error(ex);
                throw;
            }
        }

    }
}
