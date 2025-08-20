using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace SNS.AUD.BLL.DataContracts
{
    [DataContract]
    public class RptDC
    {
        [DataMember]
        public string Rdlc { get; set; }

        [DataMember]
        public string TituloReporte { get; set; }

        private Dictionary<string, object> vData = new Dictionary<string, object>();
        [DataMember]
        public Dictionary<string, object> Data
        {
            get
            {
                return vData;
            }

            set
            {
                vData = value;
            }
        }

        private Dictionary<string, object> vParam = new Dictionary<string, object>();
        [DataMember]
        public Dictionary<string, object> Param
        {
            get
            {
                return vParam;
            }

            set
            {
                vParam = value;
            }
        }
    }

    [DataContract]
    public class RptAuditoriaDC
    {
        [DataMember]
        public Nullable<long> Fila { get; set; }
        [DataMember]
        public string Auditor { get; set; }

        [DataMember]
        public string NitAuditor { get; set; }

        [DataMember]
        public string Auditado { get; set; }

        [DataMember]
        public string NitAuditado { get; set; }

        [DataMember]
        public string Direccion { get; set; }

        [DataMember]
        public string Email { get; set; }

        [DataMember]
        public string PeriodoAuditado { get; set; }

        [DataMember]
        public string FechaAuditoria { get; set; }

        [DataMember]
        public string Estandar { get; set; }

        [DataMember]
        public int Orden { get; set; }

        [DataMember]
        public string Criterio { get; set; }

        [DataMember]
        public string Comentarios { get; set; }

        [DataMember]
        public bool Cumple { get; set; }

        [DataMember]
        public string Hallazgos { get; set; }

        [DataMember]
        public string EquipoAuditor { get; set; }

        [DataMember]
        public string Responsable { get; set; }

        [DataMember]
        public string TipoEntidad { get; set; }
    }
}
