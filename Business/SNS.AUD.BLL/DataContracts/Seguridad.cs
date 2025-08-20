using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace SNS.AUD.BLL.DataContracts
{
    [DataContract]
    public class ModuloDC
    {
        [DataMember]
        public System.Guid Id { get; set; }
        [DataMember]
        [Required(AllowEmptyStrings = false)]
        public string Nombre { get; set; }
        [DataMember]
        public bool Activo { get; set; }
        [DataMember]
        [Required(AllowEmptyStrings = false)]
        public string Icono { get; set; }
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
    public partial class ModuloRolDC
    {
        [DataMember]
        [Required]
        public System.Guid IdModulo { get; set; }
        [DataMember]
        [Required]
        public string IdRol { get; set; }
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
    public partial class RolesModuloDC
    {
        [DataMember]
        public string Id { get; set; }
        [DataMember]
        public string Name { get; set; }
        [DataMember]
        public bool? Activo { get; set; }
    }
    [DataContract]
    public partial class MenuDC
    {
        [DataMember]
        public System.Guid Id { get; set; }
        [DataMember]
        [Required]
        public System.Guid IdModulo { get; set; }
        [DataMember]
        public System.Guid? IdMenuPadre { get; set; }
        [DataMember]
        [Required(AllowEmptyStrings = false)]
        public string Nombre { get; set; }
        [DataMember]
        [Required(AllowEmptyStrings = false)]
        public string Accion { get; set; }
        [DataMember]
        public string Icono { get; set; }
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
        public string MenuPadre { get; set; }
        [DataMember]
        public List<MenuDC> SubMenu { get; set; }

    }
    [DataContract]
    public partial class MenuRolDC
    {
        [DataMember]
        public System.Guid IdMenu { get; set; }
        [DataMember]
        public string IdRol { get; set; }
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
    public partial class RolesMenuDC
    {
        [DataMember]
        public string Id { get; set; }
        [DataMember]
        public string Name { get; set; }
        [DataMember]
        public bool? Activo { get; set; }
    }
}
