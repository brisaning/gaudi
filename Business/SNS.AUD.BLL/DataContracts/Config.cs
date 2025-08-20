using SNS.AUD.BLL.Enums;
using System;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace SNS.AUD.BLL.DataContracts
{
    [DataContract]
    public partial class CfgComponenteDC
    {
        [DataMember]
        public System.Guid Id { get; set; }
        [DataMember]
        public string Nombre { get; set; }
        [DataMember]
        public string Descripcion { get; set; }
        [DataMember]
        public bool Activo { get; set; }
        [DataMember]
        public System.DateTime FechaReg { get; set; }
        [DataMember]
        public string UsuarioReg { get; set; }
        [DataMember]
        public System.DateTime FechaMod { get; set; }
        [DataMember]
        public string UsuarioMod { get; set; }
    }
    [DataContract]
    public class CfgEstandarDC
    {
        [DataMember]
        public System.Guid Id { get; set; }
        [DataMember]
        [Required]
        public System.Guid IdCfgComponente { get; set; }
        [DataMember]
        [Required]
        public string Nombre { get; set; }
        [DataMember]
        [Required]
        public string Descripcion { get; set; }
        [DataMember]
        public bool Activo { get; set; }
        [DataMember]
        public System.DateTime FechaReg { get; set; }
        [DataMember]
        public string UsuarioReg { get; set; }
        [DataMember]
        public System.DateTime FechaMod { get; set; }
        [DataMember]
        public string UsuarioMod { get; set; }
    }
    [DataContract]
    public class CfgCriterioDC
    {
        [DataMember]
        public System.Guid Id { get; set; }
        [DataMember]
        [Required]
        public System.Guid IdCfgEstandar { get; set; }
        [DataMember]
        [Required]
        public string Nombre { get; set; }
        [DataMember]
        [Required]
        public int Orden { get; set; }
        [DataMember]
        [Required]
        public string Verificacion { get; set; }
        [DataMember]
        [Required]
        public string Situacion { get; set; }
        [DataMember]
        [Required]
        public string Normatividad { get; set; }
        [DataMember]
        public bool Activo { get; set; }
        [DataMember]
        public System.DateTime FechaReg { get; set; }
        [DataMember]
        public string UsuarioReg { get; set; }
        [DataMember]
        public System.DateTime FechaMod { get; set; }
        [DataMember]
        public string UsuarioMod { get; set; }
        public string Estandar { get; set; }
    }
    [DataContract]
    public class CfgConjuntoDatosDC
    {
        [DataMember]
        public System.Guid Id { get; set; }
        [DataMember]
        public System.Guid IdCfgCriterio { get; set; }
        [DataMember]
        [Required(AllowEmptyStrings = false)]
        public string Nombre { get; set; }
        [DataMember]
        [Required(AllowEmptyStrings = false)]
        public string Descripcion { get; set; }
        [DataMember]
        public int Orden { get; set; }
        [DataMember]
        public bool Plantilla { get; set; }
        [DataMember]
        public bool Muestra { get; set; }
        [DataMember]
        public bool Activo { get; set; }
        [DataMember]
        public System.DateTime FechaReg { get; set; }
        [DataMember]
        public string UsuarioReg { get; set; }
        [DataMember]
        public System.DateTime FechaMod { get; set; }
        [DataMember]
        public string UsuarioMod { get; set; }
        //Extension
        [DataMember]
        public int OrdenCriterio { get; set; }
        [DataMember]
        public string Criterio { get; set; }
    }
    [DataContract]
    public class CfgTipoDatoDC
    {
        [DataMember]
        public System.Guid Id { get; set; }
        [DataMember]
        [Required(AllowEmptyStrings = false)]
        public string Nombre { get; set; }
        [DataMember]
        [Required]
        public ETipoDato Enum { get; set; }
        [DataMember]
        public string Tipo { get { return Enum.ToString(); } }
        [DataMember]
        public bool Activo { get; set; }
        [DataMember]
        public System.DateTime FechaReg { get; set; }
        [DataMember]
        public string UsuarioReg { get; set; }
        [DataMember]
        public System.DateTime FechaMod { get; set; }
        [DataMember]
        public string UsuarioMod { get; set; }
    }
    [DataContract]
    public class CfgValorTipoDC
    {
        [DataMember]
        public System.Guid Id { get; set; }
        [DataMember]
        [Required]
        public System.Guid IdCfgTipoDato { get; set; }
        [DataMember]
        [Required]
        public string Valor { get; set; }
        [DataMember]
        public bool Activo { get; set; }
        [DataMember]
        public System.DateTime FechaReg { get; set; }
        [DataMember]
        public string UsuarioReg { get; set; }
        [DataMember]
        public System.DateTime FechaMod { get; set; }
        [DataMember]
        public string UsuarioMod { get; set; }
    }
    [DataContract]
    public partial class CfgColumnaDC
    {
        [DataMember]
        public System.Guid Id { get; set; }
        [DataMember]
        [Required]
        public System.Guid IdCfgConjuntoDatos { get; set; }
        [DataMember]
        [Required]
        public System.Guid IdCfgTipoDato { get; set; }
        [DataMember]
        [Required]
        public string Nombre { get; set; }
        [DataMember]
        public string Ayuda { get; set; }
        [DataMember]
        public string Formula { get; set; }
        [DataMember]
        [Required]
        public int Orden { get; set; }
        [DataMember]
        public bool Editable { get; set; }
        [DataMember]
        public bool Activo { get; set; }
        [DataMember]
        public System.DateTime FechaReg { get; set; }
        [DataMember]
        public string UsuarioReg { get; set; }
        [DataMember]
        public System.DateTime FechaMod { get; set; }
        [DataMember]
        public string UsuarioMod { get; set; }
        [DataMember]
        public string TipoDato { get; set; }
        [DataMember]
        public ETipoDato ETipoDato { get; set; }
    }
    [DataContract]
    public class CfgValidacionDC
    {
        [DataMember]
        public System.Guid Id { get; set; }
        [DataMember]
        [Required]
        public System.Guid IdCfgConjuntoDatos { get; set; }
        [DataMember]
        [Required]
        public System.Guid IdCfgColDestino { get; set; }
        [DataMember]
        [Required]
        public int Tipo { get; set; }
        [DataMember]
        [Required]
        public string Nombre { get; set; }
        [DataMember]
        public string Formula { get; set; }
        [DataMember]
        public string Valor { get; set; }
        [DataMember]
        public bool Activo { get; set; }
        [DataMember]
        public System.DateTime FechaReg { get; set; }
        [DataMember]
        public string UsuarioReg { get; set; }
        [DataMember]
        public System.DateTime FechaMod { get; set; }
        [DataMember]
        public string UsuarioMod { get; set; }
        [DataMember]
        [Required]
        public ETipoValidacion Enum { get { return (ETipoValidacion)Tipo; } set { Tipo = (int)value; } }
        [DataMember]
        public string ETipo { get { return Enum.ToString(); } }
        [DataMember]
        public string ColDestino { get; set; }
    }
    [DataContract]
    public class CfgPlantillaDC
    {
        [DataMember]
        public System.Guid Id { get; set; }
        [DataMember]
        [Required]
        public System.Guid IdCfgConjuntoDatos { get; set; }
        [DataMember]
        [Required]
        public int Orden { get; set; }
        [DataMember]
        public string RegistroXML { get; set; }
        [DataMember]
        public bool Activo { get; set; }
        [DataMember]
        public System.DateTime FechaReg { get; set; }
        [DataMember]
        public string UsuarioReg { get; set; }
        [DataMember]
        public System.DateTime FechaMod { get; set; }
        [DataMember]
        public string UsuarioMod { get; set; }
        [DataMember]
        public RegistroXML Registro { get; set; }
    }
    [DataContract]
    public class CfgBateriaDC
    {
        [DataMember]
        public System.Guid Id { get; set; }
        [DataMember]
        [Required]
        public System.Guid IdTrSubTipo { get; set; }
        [DataMember]
        [Required]
        public string Descripcion { get; set; }
        [DataMember]
        [Required]
        [DataType(DataType.Date)]
        public DateTime FechaInicio { get; set; }
        [DataMember]
        [Required]
        [DataType(DataType.Date)]
        public DateTime FechaFin { get; set; }
        [DataMember]
        public bool Activo { get; set; }
        [DataMember]
        public System.DateTime FechaReg { get; set; }
        [DataMember]
        public string UsuarioReg { get; set; }
        [DataMember]
        public System.DateTime FechaMod { get; set; }
        [DataMember]
        public string UsuarioMod { get; set; }
        //Extension
        [DataMember]
        public string TrSubTipo { get; set; }
        [DataMember]
        [Required]
        public System.Guid IdTrTipo { get; set; }
    }
    [DataContract]
    public partial class CfgCriterioBateriaDC
    {
        [DataMember]
        public System.Guid IdCfgBateria { get; set; }
        [DataMember]
        public System.Guid IdCfgCriterio { get; set; }
        [DataMember]
        public bool Activo { get; set; }
        [DataMember]
        public System.DateTime FechaReg { get; set; }
        [DataMember]
        public string UsuarioReg { get; set; }
        [DataMember]
        public System.DateTime FechaMod { get; set; }
        [DataMember]
        public string UsuarioMod { get; set; }
        [DataMember]
        public string CfgCriterio { get; set; }
        [DataMember]
        public string CfgEstandar { get; set; }
        //Extension
        public int Orden { get; set; }

    }
    [DataContract]
    public class CfgMuestraDC
    {
        [DataMember]
        public System.Guid Id { get; set; }
        [DataMember]
        [Required]
        public System.Guid IdCfgConjuntoDatos { get; set; }
        [DataMember]
        [Required]
        public string Nombre { get; set; }
        [DataMember]
        public bool Activo { get; set; }
        [DataMember]
        public System.DateTime FechaReg { get; set; }
        [DataMember]
        public string UsuarioReg { get; set; }
        [DataMember]
        public System.DateTime FechaMod { get; set; }
        [DataMember]
        public string UsuarioMod { get; set; }
    }
    [DataContract]
    public partial class CfgColumnaMuestraDC
    {
        [DataMember]
        [Required]
        public System.Guid IdCfgConjuntoDatos { get; set; }
        [DataMember]
        [Required]
        public System.Guid IdCfgColumna { get; set; }
        [DataMember]
        public bool Activo { get; set; }
        [DataMember]
        public System.DateTime FechaReg { get; set; }
        [DataMember]
        public string UsuarioReg { get; set; }
        [DataMember]
        public System.DateTime FechaMod { get; set; }
        [DataMember]
        public string UsuarioMod { get; set; }
        [DataMember]
        public int Orden { get; set; }
        //Extension 
        [DataMember]
        public string CfgColumna { get; set; }

    }
    [DataContract]
    public partial class CfgRangoMuestraDC
    {
        [DataMember]
        public System.Guid Id { get; set; }
        [DataMember]
        public System.Guid IdCfgMuestra { get; set; }
        [DataMember]
        [Required]
        public int Minimo { get; set; }
        [DataMember]
        [Required]
        public int Maximo { get; set; }
        [DataMember]
        [Required]
        public int Porcentaje { get; set; }
        [DataMember]
        public bool Activo { get; set; }
        [DataMember]
        public System.DateTime FechaReg { get; set; }
        [DataMember]
        public string UsuarioReg { get; set; }
        [DataMember]
        public System.DateTime FechaMod { get; set; }
        [DataMember]
        public string UsuarioMod { get; set; }
    }
    [DataContract]
    public partial class CfgHallazgoDC
    {
        [DataMember]
        public System.Guid Id { get; set; }
        [DataMember]
        [Required]
        public System.Guid IdCfgCriterio { get; set; }
        [DataMember]
        [Required(AllowEmptyStrings = false)]
        public string Nombre { get; set; }
        [DataMember]
        [Required(AllowEmptyStrings = false)]
        public string Descripcion { get; set; }
        [DataMember]
        public bool Activo { get; set; }
        [DataMember]
        public System.DateTime FechaReg { get; set; }
        [DataMember]
        public string UsuarioReg { get; set; }
        [DataMember]
        public System.DateTime FechaMod { get; set; }
        [DataMember]
        public string UsuarioMod { get; set; }
    }
    [DataContract]
    public class EvalConjuntoDC
    {
        [DataMember] public System.Guid IdConjuntoDatos { get; set; }
        [DataMember] public System.Guid IdColumna { get; set; }
        [DataMember] public int Cumple { get; set; }
        [DataMember] public int NoCumple { get; set; }
        [DataMember] public System.DateTime FechaReg { get; set; }
        [DataMember] public string UsuarioReg { get; set; }
        [DataMember] public System.DateTime FechaMod { get; set; }
        [DataMember] public string UsuarioMod { get; set; }
        // Extension
        [DataMember] public string Columna { get; set; }
    }
    [DataContract]
    public class CfgPeriodoDC
    {
        [DataMember]
        public System.Guid Id { get; set; }
        [DataMember]
        [Required]
        public Enums.EPeriodo Codigo { get; set; }
        [DataMember]
        [Required]
        public string Nombre { get; set; }
        [DataMember]
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        [Required]
        public System.DateTime FechaInicialCorte { get; set; }
        [DataMember]
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        [Required]
        public System.DateTime FechaFinalCorte { get; set; }
        [DataMember]
        [Required]
        public int Vigencia { get; set; }
        [DataMember]
        public bool Activo { get; set; }
        [DataMember]
        [Required]
        public Enums.EPeriodicidad Periodicidad { get; set; }
        [DataMember]
        public string UsuarioModificacion { get; set; }
        [DataMember]
        public System.DateTime FechaModificacion { get; set; }
    }
    [DataContract]
    public class CfgEtapaDC
    {
        [DataMember]
        public System.Guid Id { get; set; }
        [DataMember]
        [Required]
        public Enums.EEtapas  Codigo { get; set; }
        [DataMember]
        [Required]
        public string Nombre { get; set; }
        [DataMember]
        [Required]
        public int DiasNotificaAnt { get; set; }
        [DataMember]
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        [Required]
        public System.DateTime FechaInicial { get; set; }
        [DataMember]
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        [Required]
        public System.DateTime FechaFinal { get; set; }
        [DataMember]
        [Required]
        public bool Activo { get; set; }
        [DataMember]
        [Required]
        public System.Guid IdCfgPeriodo { get; set; }
        [DataMember]
        public string UsuarioCreacion { get; set; }
        [DataMember]
        public System.DateTime FechaCreacion { get; set; }
        [DataMember]
        public string UsuarioModificacion { get; set; }
        [DataMember]
        public System.DateTime FechaModificacion { get; set; }
        //public CfgPeriodoDC CfgPeriodo { get; set; }
        //public virtual ICollection<CfgEtapaTipoAuditoria> CfgEtapaTipoAuditoria { get; set; }

    }
    [DataContract]
    public class CfgEtapaGruposDC
    {
        [DataMember]
        public System.Guid Id { get; set; }
        [DataMember]
        [Required]
        public System.Guid IdCfgEtapa { get; set; }
        [DataMember]
        [Required]
        public System.Guid IdCfgGrupos { get; set; }
        [DataMember]
        [Required]
        public bool Activo { get; set; }
        [DataMember]
        public string NombreGrupo { get; set; }
        [DataMember]
        public string UsuarioCreacion { get; set; }
        [DataMember]
        public System.DateTime FechaCreacion { get; set; }
        [DataMember]
        public string UsuarioModificacion { get; set; }
        [DataMember]
        public System.DateTime FechaModificacion { get; set; }
    }
    [DataContract]
    public class CfgGruposDC
    {
        [DataMember]
        public System.Guid Id { get; set; }
        [DataMember]
        [Required]
        public string Nombre { get; set; }
        [DataMember]
        public string UsuarioCreacion { get; set; }
        [DataMember]
        public System.DateTime FechaCreacion { get; set; }
        [DataMember]
        public string UsuarioModificacion { get; set; }
        [DataMember]
        public System.DateTime FechaModificacion { get; set; }
    }
    [DataContract]
    public class CfgGruposDeptosDC
    {
        [DataMember]
        public System.Guid Id { get; set; }
        [DataMember]
        [Required]
        public System.Guid IdCfgGrupos { get; set; }
        [DataMember]
        //[Required]
        public int IdTrDepartamento { get; set; }
        [DataMember]
        //[Required]
        public string NombreDepto { get; set; }
        [DataMember]
        [Required]
        public bool Activo { get; set; }
        [DataMember]
        public string UsuarioCreacion { get; set; }
        [DataMember]
        public System.DateTime FechaCreacion { get; set; }
        [DataMember]
        public string UsuarioModificacion { get; set; }
        [DataMember]
        public System.DateTime FechaModificacion { get; set; }
    }
    [DataContract]
    public class CfgEtapaTipoAuditoriaDC
    {
        [DataMember]
        public System.Guid Id { get; set; }
        [DataMember]
        [Required]
        public System.Guid IdCfgEtapa { get; set; }
        [DataMember]
        [Required]
        public System.Guid IdTrSubTipoVigilado { get; set; }
        public string UsuarioCreacion { get; set; }
        public System.DateTime FechaCreacion { get; set; }
        [DataMember]
        public string UsuarioModificacion { get; set; }
        [DataMember]
        public System.DateTime FechaModificacion { get; set; }

        [DataMember]
        public bool Activo { get; set; }

        [DataMember]
        public string Nombre { get; set; }

        //public virtual CfgEtapa CfgEtapa { get; set; }
        //public virtual TrSubTipoVigiladoDC TrSubTipoVigilado { get; set; }
    }
    [DataContract]
    public partial class AuditoriaSnsDC
    {
        [DataMember]
        public System.Guid Id { get; set; }
        [DataMember]
        public System.Guid IdAuditor { get; set; }
        [DataMember]
        public System.Guid IdTipoAuditoria { get; set; }
        [DataMember]
        public System.Guid IdAuditado { get; set; }
        [DataMember]
        public byte IdDepartamento { get; set; }
        [DataMember]
        public int IdMunicipio { get; set; }
        [DataMember]
        public System.DateTime FechaInicio { get; set; }
        [DataMember]
        public System.DateTime FechaFin { get; set; }
        [DataMember]
        public int Periodo { get; set; }
        [DataMember]
        public byte Estado { get; set; }
        [DataMember]
        public bool Activo { get; set; }
        [DataMember]
        public System.DateTime FechaReg { get; set; }
        [DataMember]
        public string UsuarioReg { get; set; }
        [DataMember]
        public System.DateTime FechaMod { get; set; }
        [DataMember]
        public string UsuarioMod { get; set; }
        [DataMember]
        public string TipoAuditoria { get; set; }
        [DataMember]
        public string Auditor { get; set; }
        [DataMember]
        public string Auditado { get; set; }
        [DataMember]
        public string Departamento { get; set; }
        [DataMember]
        public string Municipio { get; set; }
        [DataMember]
        public int CodigoAuditoria { get; set; }
        [DataMember]
        public string CodigoEntidad { get; set; }
        public EEstadoAuditoria EEstado { get { return (EEstadoAuditoria)Estado; } }
        public string FEstado { get { return EEstado.ToString(); } }
    }
    [DataContract]
    public partial class AuditoriaCierreSnsDC
    {
        [DataMember]
        public System.Guid Id { get; set; }
        [DataMember]
        public System.Guid IdAuditor { get; set; }
        [DataMember]
        public System.Guid IdTipoAuditoria { get; set; }
        [DataMember]
        public System.Guid IdAuditado { get; set; }
        [DataMember]
        public byte IdDepartamento { get; set; }
        [DataMember]
        public int IdMunicipio { get; set; }
        [DataMember]
        public System.DateTime FechaInicio { get; set; }
        [DataMember]
        public System.DateTime FechaFin { get; set; }
        [DataMember]
        public int Periodo { get; set; }
        [DataMember]
        public byte Estado { get; set; }
        [DataMember]
        public bool Activo { get; set; }
        [DataMember]
        public System.DateTime FechaReg { get; set; }
        [DataMember]
        public string UsuarioReg { get; set; }
        [DataMember]
        public System.DateTime FechaMod { get; set; }
        [DataMember]
        public string UsuarioMod { get; set; }
        [DataMember]
        public string TipoAuditoria { get; set; }
        [DataMember]
        public string Auditor { get; set; }
        [DataMember]
        public string Auditado { get; set; }
        [DataMember]
        public string Departamento { get; set; }
        [DataMember]
        public string Municipio { get; set; }
        [DataMember]
        public int CodigoAuditoria { get; set; }
        [DataMember]
        public string CodigoEntidad { get; set; }
        public EEstadoAuditoria EEstado { get { return (EEstadoAuditoria)Estado; } }
        public string FEstado { get { return EEstado.ToString(); } }
    }

}
