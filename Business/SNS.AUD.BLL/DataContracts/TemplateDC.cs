using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace SNS.AUD.BLL.DataContracts
{
    [DataContract]
    public class TemplateDC
    {
        [DataMember]
        public System.Guid Id { get; set; }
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

    public class Template
    {
        public System.Guid Id { get; set; }
        public bool Activo { get; set; }
        public System.DateTime FechaReg { get; set; }
        public string UsuarioReg { get; set; }
        public System.DateTime FechaMod { get; set; }
        public string UsuarioMod { get; set; }
    }
}
