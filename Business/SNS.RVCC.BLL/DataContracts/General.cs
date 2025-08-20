using System;
using System.Runtime.Serialization;

namespace SNS.RVCC.BLL.DataContracts
{
    [DataContract]
    public partial class GnVigiladoDC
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
        public Guid IdTrClasificacionEntidad { get; set; }
        [DataMember]
        public byte Naturaleza { get; set; }
        [DataMember]
        public int IdEstado { get; set; }
        [DataMember]
        public int IdTrMunicipio { get; set; }
        [DataMember]
        public Guid IdTrGrupoClasificacion { get; set; }
        [DataMember]
        public DateTime FechaUltimaModificacion { get; set; }
    }
    [DataContract]
    public class TrTipoVigiladoDC
    {
        [DataMember]
        public System.Guid Id { get; set; }
        [DataMember]
        public string Nombre { get; set; }
        [DataMember]
        public string Descripcion { get; set; }
        [DataMember]
        public bool Activo { get; set; }
    }
    [DataContract]
    public partial class TrSubTipoVigiladoDC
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
        public Guid IdTrTipoVigilado { get; set; }
        [DataMember]
        public string TrTipoVigilado { get; set; }
    }
    [DataContract]
    public class UserVigiladoDC
    {
        [DataMember]
        public string UserId { get; set; }
        [DataMember]
        public string UserName { get; set; }
        [DataMember]
        public System.Guid VigiladoId { get; set; }
        [DataMember]
        public string Nit { get; set; }
        [DataMember]
        public string DigitoVerificacion { get; set; }
        [DataMember]
        public string RazonSocial { get; set; }
        [DataMember]
        public bool Activo { get; set; }
    }
    [DataContract]
    public class TrDepartamentoDC
    {
        [DataMember]
        public byte Id { get; set; }
        [DataMember]
        public string Nombre { get; set; }
    }
    [DataContract]
    public class TrMunicipioDC
    {
        [DataMember]
        public int Id { get; set; }
        [DataMember]
        public byte IdTRDepartamento { get; set; }
        [DataMember]
        public string Nombre { get; set; }
    }
}
