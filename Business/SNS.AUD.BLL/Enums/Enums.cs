using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace SNS.AUD.BLL.Enums
{
    public enum EEstadoAuditoria
    {
        Desarrollo = 1,
        Verificacion = 2,
        Correccion = 3,
        Cancelada = 4,
        Finalizada = 5,
        CerradaIncumpleD = 6,
        CerradaIncumpleV = 7,
        CerradaIncumpleC = 8,
        CerradaIncumpleCC = 9,
    }
    public enum EEstadoCriterio
    {
        Desarrollo = 1,
        Verificacion = 2,
        Correccion = 3,
        Finalizado = 5,
    
    }
    public enum EEstadoConjuntoDatos
    {
        Desarrollo = 1,
        Verificacion = 2,
        Correccion = 3, 
        Muestreo = 4,
        Finalizado = 5,
        FinalizadoSNS = 6,
    }
    public enum ETipoDato
    {
        Texto = 1,
        Numero = 2,
        Fecha = 3,
        Lista = 4,
        TextBox = 5,
        FechaHora = 6,
        Formula = 7,
        Municipio = 8,
        MultiLista = 9
    }
    public enum ETipoValidacion
    {
        Precondicion = 1,
        Validacion = 2
    }

    public enum EPeriodicidad
    {
        //[Description("Mensual")]
        //Mensual = 1,
        //[Description("Trimestral")]
        //Trimestral = 3,
        [Description("Semestral")  ]
        Semestral = 6,
        [Description("Anual")]
        Anual = 12,
    }

    public enum EPeriodo
    {
        [Description("Anual")]
        Anual = 80,
        [Description("Primer Semestre")]
        Semestre1 = 81,
        [Description("Segundo Semestre")]
        Semestre2 = 82,
        [Description("Primer Trimeste")]
        Trimestre1 = 40,
        [Description("Segundo Trimestre")]
        Trimestre2 = 41,
        [Description("Tercer Trimestre")]
        Trimestre3 = 42,
        [Description("Cuarto Trimestre")]
        Trimestre4 = 43,
        [Description("Enero")]
        Mes1 = 1,
        [Description("Febrero")]
        Mes2 = 2,
        [Description("Marzo")]
        Mes3 = 3,
        [Description("Abril")]
        Mes4 = 4,
        [Description("Mayo")]
        Mes5 = 5,
        [Description("Junio")]
        Mes6 = 6,
        [Description("Julio")]
        Mes7 = 7,
        [Description("Agosto")]
        Mes8 = 8,
        [Description("Septiembre")]
        Mes9 = 9,
        [Description("Octubre")]
        Mes10 = 10,
        [Description("Noviembre")]
        Mes11 = 11,
        [Description("Diciembre")]
        Mes12 = 12,
    }

    public enum ETipoArchivo
    {
        RptAuditoria = 1,
        //[Display(Name = "Resolución", ResourceType = typeof(ETipoArchivo))]
        //Resolucion = 2,
        //Acto = 3
        [Display(Name = "Acto", ResourceType = typeof(ETipoArchivo))]
        Acto = 2,
        Acta = 3
    }
    public enum EEtapas
    {
        CargueInformacion = 1,
        RevisionVerificador = 2,
        Ajustes = 3,
        RevisionFinal = 4
    }
}
