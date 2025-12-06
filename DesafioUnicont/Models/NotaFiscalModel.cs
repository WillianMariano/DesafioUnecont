namespace DesafioUnicont.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.Xml.Serialization;
 
    [XmlRoot("NotaFiscal")]
    public class NotaFiscal
    { 
        [XmlElement("Numero")]
        public int Numero { get; set; }

        [XmlElement("Prestador")]
        public Prestador Prestador { get; set; }

        [XmlElement("Tomador")]
        public Tomador Tomador { get; set; }

        [XmlElement("DataEmissao")]
        public DateTime DataEmissao { get; set; }

        [XmlElement("Servico")]
        public Servico Servico { get; set; }
    }
     
    public class Prestador
    {
        [XmlElement("CNPJ")]
        public string CNPJ { get; set; }
    }
     
    public class Tomador
    {
        [XmlElement("CNPJ")]
        public string CNPJ { get; set; }
    }
     
    public class Servico
    {
        [XmlElement("Descricao")]
        public string Descricao { get; set; }

        [XmlElement("Valor")]
        public decimal Valor { get; set; }
    }
}
