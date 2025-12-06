using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Xml.Serialization;

namespace DesafioUnicont.Models
{
    public class NfModel
    {
        [Key] 
        public int Id { get; set; }
        [Required]
        public int Numero { get; set; }
        [Required]
        public DateTime DataEmissao { get; set; }
        [Required]
        [StringLength(14)]
        public string CnpjTomador { get; set; }
        [Required]
        [StringLength(14)]
        public string CnpjPrestador { get; set; }
        [Required]
        [StringLength(200)]
        public string Descricao { get; set; }
        [Required]
        [Column(TypeName = "decimal(20,4)")]
        public decimal Valor { get; set; }
    }
}
