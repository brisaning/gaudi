using SNS.AUD.BLL.Enums;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace SNS.AUD.BLL.DataContracts
{
    public class RegistroGrid
    {
        public Guid Id { get; set; }
        public object Col1 { get; set; }
        public object Col2 { get; set; }
        public object Col3 { get; set; }
        public object Col4 { get; set; }
        public object Col5 { get; set; }
        public object Col6 { get; set; }
        public object Col7 { get; set; }
        public object Col8 { get; set; }
        public object Col9 { get; set; }
        public object Col10 { get; set; }
        public object Col11 { get; set; }
        public object Col12 { get; set; }
        public object Col13 { get; set; }
        public object Col14 { get; set; }
        public object Col15 { get; set; }
    }

    [DataContract]
    [Serializable]
    public class RegistroXML 
    {
        [DataMember]
        [XmlAttribute]
        public int Orden { get; set; }
        [DataMember]
        [XmlAttribute]
        public Guid Id { get; set; }
        [DataMember]
        [XmlIgnore]
        public bool Activo { get; set; }
        [DataMember]
        public Guid IdConjuntoDatos { get; set; }
        [DataMember]
        public List<ColumnaXML> Columnas { get; set; }
    }
    [DataContract]
    [Serializable]
    public class ColumnaXML
    {
        [DataMember]
        [XmlAttribute]
        public Guid Id { get; set; }
        [DataMember]
        [XmlAttribute]
        public bool ReadOnly { get; set; }
        [DataMember]
        [XmlAttribute]
        public int Orden { get; set; }
        [DataMember]
        public string Valor { get; set; }
        [XmlIgnore]
        public bool Editable { get; set; }
        [XmlIgnore]
        public ETipoDato Tipo { get; set; }
        [XmlIgnore]
        public string Nombre { get; set; }
        [XmlIgnore]
        public string Ayuda { get; set; }
        [XmlIgnore]
        public List<string> Valores { get; set; }
    }
}
