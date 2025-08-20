using SNS.SSO.BLL.Enums;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace SNS.SSO.BLL.DataContracts
{
    [DataContract]
    public class RegistryDC
    {
        [DataMember]
        [Required]
        [Display(Name = "Tipo de Registro")]
        public ETipoRegistro Enum { get; set; }
        [DataMember]
        [Required]
        [Display(Name = "Usuario")]
        public string UserName { get; set; }
        [DataMember]
        [Required]
        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get { return _Email; } set { _Email = Enum == ETipoRegistro.Interno ? "email@supersalud.gov.co" : value; } }
        private string _Email { get; set; }
        public string ETipo { get { return Enum.ToString(); } }
        [DataMember]
        [Required]
        public string CallBackUrl { get; set; }
    }

    [DataContract]
    public class VerifyEmailDC
    {
        [DataMember]
        [Required]
        public string Id { get; set; }
        [DataMember]
        [Required]
        public string CallBackUrl { get; set; }
    }

    [DataContract]
    public class AspNetUsersDC
    {
        [DataMember]
        public string Id { get; set; }
        [DataMember]
        public bool EnabledAD { get; set; }
        [DataMember]
        [EmailAddress]
        public string Email { get; set; }
        [DataMember]
        public bool EmailConfirmed { get; set; }
        [DataMember]
        public bool Activo { get; set; }
        [DataMember]
        public int AccessFailedCount { get; set; }
        [DataMember]
        public string UserName { get; set; }
        [DataMember]
        public string Vigilado { get; set; }
        [DataMember]
        public ETipoRegistro Enum { get { return EnabledAD ? ETipoRegistro.Interno : ETipoRegistro.Externo; } }
        public string ETipo { get { return Enum.ToString(); } }
    }

    [DataContract]
    public partial class AspNetRolesDC
    {
        [DataMember]
        public string Id { get; set; }
        [DataMember]
        public string Name { get; set; }
    }
    [DataContract]
    public partial class UserRolDC
    {
        [DataMember]
        [Required]
        public string UserId { get; set; }
        [DataMember]
        [Required]
        public string Id { get; set; }
        [DataMember]
        public string Name { get; set; }
        [DataMember]
        public bool? Activo { get; set; }
    }
    [DataContract]
    public class GnVigiladoUsuarioDC
    {
        [DataMember]
        [Required]
        public string IdAspNetUsers { get; set; }
        [DataMember]
        [Required]
        public System.Guid IdGnVigilado { get; set; }
        [DataMember]
        public bool Activo { get; set; }

    }
}
