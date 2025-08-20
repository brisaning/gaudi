using SNS.AUD.BLL.Enums;
using SNS.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace SNS.AUD.BLL.DataContracts
{
    [DataContract]
    public class AuditoriaDC
    {
        [DataMember]
        public System.Guid Id { get; set; }
        [DataMember]
        [Required]
        public System.Guid? IdAuditor { get; set; }
        [DataMember]
        [Required]
        public System.Guid? IdTipoAuditoria { get; set; }
        [DataMember]
        [Required]
        public System.Guid? IdAuditado { get; set; }
        [DataMember]
        [Required]
        public byte IdDepartamento { get; set; }
        [DataMember]
        [Required]
        public int IdMunicipio { get; set; }
        [DataMember]
        //[Required]
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public System.DateTime? FechaInicio { get; set; }
        [DataMember]
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public System.DateTime FechaFin { get; set; }
        [DataMember]
        //[Required]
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
        [Required]
        [DataType(DataType.Text)]
        public string EquipoAuditor { get; set; }
        [DataMember]
        [Required]
        [DataType(DataType.Text)]
        public string Responsable { get; set; }
        [DataMember]
        public int CodigoAuditoria { get; set; } 
       
        //Extension
        public string Auditor { get; set; }
        public string TipoAuditoria { get; set; }
        public string Auditado { get; set; }
        public string Departamento { get; set; }
        public string Municipio { get; set; }
        [XmlIgnoreAttribute]
        public EEstadoAuditoria EEstado { get { return (EEstadoAuditoria)Estado; } set { Estado = (byte)value; } }
        [XmlIgnoreAttribute]
        public string FEstado { get { return EEstado.ToString(); } }
        [XmlIgnoreAttribute]
        public EPeriodicidad EPeriodo { get { return (EPeriodicidad)Periodo; } set { Periodo = (byte)value; } }
        [XmlIgnoreAttribute]
        public string FPeriodo { get { return EnumHelper.GetDescriptionAttribute(EPeriodo); } }
    }
    [DataContract]
    public class EstandarDC
    {
        [DataMember]
        public System.Guid Id { get; set; }
        [DataMember]
        public System.Guid IdAuditoria { get; set; }
        [DataMember]
        public System.Guid IdCfgEstandar { get; set; }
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
    public class CriterioDC
    {
        [DataMember]
        public System.Guid Id { get; set; }
        [DataMember]
        public System.Guid IdEstandar { get; set; }
        [DataMember]
        public System.Guid IdCfgCriterio { get; set; }
        [DataMember]
        public string Nombre { get; set; }
        [DataMember]
        public int Orden { get; set; }
        [DataMember]
        public string Verificacion { get; set; }
        [DataMember]
        public string Situacion { get; set; }
        [DataMember]
        public string Normatividad { get; set; }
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
        //Extensión
        public string NombreEstandar { get; set; }
        public EEstadoCriterio EEstado { get { return (EEstadoCriterio)Estado; } set { Estado = (byte)value; } }
        public string FEstado { get { return EEstado.ToString(); } }
        public Guid IdAuditoria { get; set; }
        [DataMember]
        public List<HallazgoDC> Hallazgos { get; set; }
    }
    [DataContract]
    public class ConjuntoDatosDC
    {
        [DataMember]
        public System.Guid Id { get; set; }
        [DataMember]
        public System.Guid IdCriterio { get; set; }
        [DataMember]
        public System.Guid IdCfgConjuntoDatos { get; set; }
        [DataMember]
        public string Nombre { get; set; }
        [DataMember]
        public string Descripcion { get; set; }
        [DataMember]
        public int Orden { get; set; }
        [DataMember]
        public bool Plantilla { get; set; }
        [DataMember]
        public bool Muestra { get; set; }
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
        //Extension
        public EEstadoConjuntoDatos EEstado { get { return (EEstadoConjuntoDatos)Estado; } set { Estado = (byte)value; } }
        public string FEstado { get { return EEstado.ToString(); } }
    }
    public partial class ColumnaDC
    {
        [DataMember]
        public System.Guid Id { get; set; }
        [DataMember]
        public System.Guid IdConjuntoDatos { get; set; }
        [DataMember]
        public System.Guid IdCfgColumna { get; set; }
        [DataMember]
        public System.Guid IdCfgTipoDato { get; set; }
        [DataMember]
        public string Nombre { get; set; }
        [DataMember]
        public string Formula { get; set; }
        [DataMember]
        public string Ayuda { get; set; }
        [DataMember]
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
        public string TipoDato { get { return ETipoDato.ToString(); } }
        [DataMember]
        public ETipoDato ETipoDato { get; set; }
    }
    [DataContract]
    public class RegistroDC
    {
        [DataMember]
        public System.Guid Id { get; set; }
        [DataMember]
        [Required]
        public System.Guid IdConjuntoDatos { get; set; }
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
        public bool Noaplica { get; set; } 
        [DataMember]
        public List<RegistroXML> Registro { get; set; }
    }
    [DataContract]
    public class EntidadAuditoraDC
    {
        [DataMember]
        public Guid Id { get; set; }
        [DataMember]
        public Guid IdTrSubTipo { get; set; }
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
        public Guid IdTrTipo { get; set; }
    }
    [DataContract]
    public class EntidadAuditadaDC
    {
        [DataMember]
        public System.Guid Id { get; set; }
        [DataMember]
        public System.Guid IdEntidadAuditora { get; set; }
        [DataMember]
        public System.Guid IdTrSubTipo { get; set; }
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
        public Guid IdTrTipo { get; set; }
    }
    [DataContract]
    public class EntidadVerificadoraDC
    {
        [DataMember]
        public System.Guid Id { get; set; }
        [DataMember]
        public System.Guid IdEntidadAuditora { get; set; }
        [DataMember]
        public System.Guid IdTrSubTipo { get; set; }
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
        public Guid IdTrTipo { get; set; }
    }
    [DataContract]
    public partial class EntidadAudDC
    {
        [DataMember]
        public System.Guid Id { get; set; }
        [DataMember]
        public string Nit { get; set; }
        [DataMember]
        public string DigitoVerificacion { get; set; }
        [DataMember]
        public string RazonSocial { get; set; }
        [DataMember]
        public string Direccion { get; set; }
        [DataMember]
        public string Telefono { get; set; }
        [DataMember]
        public string Email { get; set; }
        [DataMember]
        public bool Activo { get; set; }
        [DataMember]
        public System.Guid IdTrClasificacionEntidad { get; set; }
        [DataMember]
        public byte Naturaleza { get; set; }
        [DataMember]
        public int IdEstado { get; set; }
        [DataMember]
        public int IdTrMunicipio { get; set; }       
        [DataMember]
        public Nullable<System.Guid> IdTrGrupoClasificacion { get; set; }
        [DataMember]
        public System.DateTime FechaUltimaModificacion { get; set; }
        [DataMember]
        public string CodigoEntidad { get; set; }
    }
    [DataContract]
    public class AuditoriaItemDC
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
        public string Departamento { get; set; }
        [DataMember]
        public string Municipio { get; set; }
        [DataMember]
        public string Nit { get; set; }
        [DataMember]
        public string RazonSocial { get; set; }
        [DataMember]
        public System.DateTime FechaInicio { get; set; }
        [DataMember]
        public System.DateTime FechaFin { get; set; }
        [DataMember]
        public int CodigoAuditoria { get; set; }
        [DataMember]
        public string CodigoEntidad { get; set; }
        //Extension
        public EEstadoAuditoria EEstado { get { return (EEstadoAuditoria)Estado; } }
        public string FEstado { get { return EEstado.ToString(); } }
    }
    [DataContract]
    public partial class ValidacionDC
    {
        [DataMember]
        public System.Guid Id { get; set; }
        [DataMember]
        public System.Guid IdConjuntoDatos { get; set; }
        [DataMember]
        public System.Guid IdColDestino { get; set; }
        [DataMember]
        public int Tipo { get; set; }
        [DataMember]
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
        //Extension
        public ETipoValidacion Enum { get { return (ETipoValidacion)Tipo; } }
        public string ETipo { get { return Enum.ToString(); } }
    }
    [DataContract]
    public class SoporteDC
    {
        [DataMember]
        public System.Guid Id { get; set; }
        [DataMember]
        public System.Guid IdRegistro { get; set; }
        [DataMember]
        public string NombreArchivo { get; set; }
        public byte[] Archivo { get; set; }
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
        public System.Guid IdConjuntoDatos { get; set; }
        [DataMember]
        [Required(AllowEmptyStrings = false, ErrorMessage = "El archivo no puede ser vacio")]
        public string Base64 { get; set; }
    }
    [DataContract]
    public partial class ComentarioDC
    {
        [DataMember]
        public System.Guid Id { get; set; }
        [DataMember]
        [Required]
        public System.Guid IdRegistro { get; set; }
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
        //Extension
        [DataMember]
        public System.Guid IdConjuntoDatos { get; set; }
    }
    [DataContract]
    public partial class ComentarioAuditoriaDC
    {
        [DataMember]
        public System.Guid Id { get; set; }
        [DataMember]
        [Required]
        public System.Guid IdAuditoria { get; set; }
        [DataMember]
        public string Tipo { get; set; }
        [DataMember]
        [Required(AllowEmptyStrings = false)]
        public string Descripcion { get; set; }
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
        public System.Guid IdConjuntoDatos { get; set; }
    }
    [DataContract]
    public class MuestraDC
    {
        [DataMember]
        [Required]
        public System.Guid IdConjuntoDatos { get; set; }
        [DataMember]
        public System.Guid IdCfgMuestra { get; set; }
        [DataMember]
        public int TotalRegistros { get; set; }
        [DataMember]
        public System.DateTime FechaReg { get; set; }
        [DataMember]
        public string UsuarioReg { get; set; }
        [DataMember]
        public System.DateTime FechaMod { get; set; }
        [DataMember]
        public string UsuarioMod { get; set; }
        [DataMember]
        [Required(AllowEmptyStrings = false, ErrorMessage = "El archivo no puede ser vacio")]
        public string Base64 { get; set; }
        [DataMember]
        public bool SinPlantilla { get; set; }
        [DataMember]
        public bool SinPlantillaNA { get; set; }
    }
    [DataContract]
    public partial class HallazgoDC
    {
        [DataMember]
        public System.Guid Id { get; set; }
        [DataMember]
        public System.Guid IdCriterio { get; set; }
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
    public partial class AuditoriasVerDC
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
        public int  CodigoAuditoria { get; set; }
        [DataMember]
        public string CodigoEntidad { get; set; }
        public EEstadoAuditoria EEstado { get { return (EEstadoAuditoria)Estado; } }
        public string FEstado { get { return EEstado.ToString(); } }
    }

    [DataContract]
    public class AuditoriaArchivosDC
    {
        [DataMember]
        public System.Guid Id { get; set; }
        [DataMember]
        public System.Guid IdAuditoria { get; set; }
        [DataMember]
        public System.Guid IdTipoArchivo { get; set; }
        [DataMember]
        public string Nombre { get; set; }
        [DataMember]
        public string NombreHomologado { get; set; }
        [DataMember]
        public string RutaDestino { get; set; }
        [DataMember]
        public int Tamano { get; set; }
        [DataMember]
        public string Extension { get; set; }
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
        public string sTipoArchivo { get; set; }

        [DataMember]
        [Required(AllowEmptyStrings = false, ErrorMessage = "El archivo no puede ser vacio")]
        public string ContenidoArchivo { get; set; }
    }

    [DataContract]
    public class TipoArchivoDC
    {
        [DataMember]
        public System.Guid Id { get; set; }
        [DataMember]
        public string Codigo { get; set; }
        [DataMember]
        public string Nombre { get; set; }
        [DataMember]
        public string Descripcion { get; set; }
        [DataMember]
        public bool Activo { get; set; }
    }

    [DataContract]
    public partial class HistoricoXAuditoriaDC
    {
        [DataMember]
        public int CodigoAuditoria { get; set; }
        [DataMember]
        public System.DateTime FechaRegistro { get; set; }
        [DataMember]
        public string Usuario { get; set; }
        [DataMember]
        public System.Guid Id { get; set; }
        [DataMember]
        public string ValorOriginal { get; set; }
        [DataMember]
        public string ValorNuevo { get; set; }
        //Extension se debe crear una extension para cargar la descripcion del comentario y mostrarlo por pantalla
        [DataMember]
        public System.Guid Descripcion { get; set; }

    }

}
