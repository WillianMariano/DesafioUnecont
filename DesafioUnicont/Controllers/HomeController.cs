using DesafioUnicont.Context;
using DesafioUnicont.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics;
using System.Text.Json.Serialization;
using System.Xml.Linq;

namespace DesafioUnicont.Controllers
{
    public class HomeController : Controller
    { 
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        { 
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Upload(ImportXmlModel model)
        { 
            if (model.ArquivoXml == null || model.ArquivoXml.Length == 0)
            {
                ViewBag.Erro = "Por favor, selecione um arquivo XML.";
                return View("Index");
            }

            try
            {
                using (var stream = model.ArquivoXml.OpenReadStream())
                {
                    XDocument documento = XDocument.Load(stream);

                    XElement root = documento.Element("NotaFiscal");
                    if (root == null)
                    {
                        ViewBag.Erro = $"Erro ao processar o arquivo XML, entre em contato com suporte.";
                        return View("Index");
                    }

                    var resultado = ValidacaoDeCamposObrigatorios(root);
                    if (!resultado)
                    {
                        return View("Index");
                    }

                    NotaFiscal notaFiscal = new NotaFiscal()
                    {
                        Numero = (int)root.Element("Numero"),
                        DataEmissao = (DateTime)root.Element("DataEmissao"),
                        Prestador = new Prestador
                        {
                            CNPJ = (string)root.Element("Prestador").Element("CNPJ")
                        },
                        Tomador = new Tomador
                        {
                            CNPJ = (string)root.Element("Tomador").Element("CNPJ")
                        },
                        Servico = new Servico
                        {
                            Descricao = (string)root.Element("Servico").Element("Descricao"),
                            Valor = (decimal)root.Element("Servico").Element("Valor")
                        }
                    };

                    var nfDb = MapNotaFiscalDb(notaFiscal);

                    _context.NotaFiscal.Add(nfDb);
                    _context.SaveChanges();

                    ViewBag.Sucesso = $"XML '{model.ArquivoXml.FileName}' processado com sucesso, registro {nfDb.Id} inserido!";
                    return View("Index");

                }
            }
            catch (Exception ex)
            {
                ViewBag.Erro = $"Erro ao processar o arquivo XML: {ex.Message}";
                return View("Index");

            }
        } 

        private NfModel MapNotaFiscalDb(NotaFiscal notaFiscal)
        {
            var nfDb = new NfModel
            {
                Numero = notaFiscal.Numero,
                DataEmissao = notaFiscal.DataEmissao,
                CnpjTomador = notaFiscal.Tomador.CNPJ.Trim().Replace(".", "").Replace("-", "").Replace("/", ""),
                CnpjPrestador = notaFiscal.Prestador.CNPJ.Trim().Replace(".", "").Replace("-", "").Replace("/", ""),
                Descricao = notaFiscal.Servico.Descricao,
                Valor = notaFiscal.Servico.Valor
            };

            return nfDb;
        }
        private bool ValidacaoDeCamposObrigatorios(XElement root)
        {
            if (string.IsNullOrWhiteSpace((string)root.Element("Numero")))
            {
                ViewBag.Erro = "A tag Numero é obrigatória";
                return false;
            }

            var data = (string)root.Element("DataEmissao");
            if (string.IsNullOrWhiteSpace(data))
            {
                ViewBag.Erro = "A tag DataEmissao é obrigatória";
                return false;
            }

            if (ConverterStringParaDateTime(data) == DateTime.MinValue)
            {
                ViewBag.Erro = "A tag DataEmissao deve estar no formato yyyy-MM-dd";
                return false;
            }

            var cnpj = (string)root.Element("Prestador").Element("CNPJ");
            if (string.IsNullOrWhiteSpace(cnpj))
            {
                ViewBag.Erro = "A tag CNPJ do prestador é obrigatória";
                return false;
            }
            if (!CnpjValido(cnpj))
            {
                ViewBag.Erro = "A tag CNPJ do prestador deve conter 14 digitos válidos";
                return false;
            }

            cnpj = (string)root.Element("Tomador").Element("CNPJ");
            if (string.IsNullOrWhiteSpace(cnpj))
            {
                ViewBag.Erro = "A tag CNPJ do tomador é obrigatória";
                return false;
            }

            if (!CnpjValido(cnpj))
            {
                ViewBag.Erro = "A tag CNPJ do tomador deve conter 14 digitos válidos";
                return false;
            }

            var valor = (string)root.Element("Servico").Element("Valor");
            if (string.IsNullOrWhiteSpace(valor))
            {
                ViewBag.Erro = "A tag Valor é obrigatória";
                return false;
            }

            if (ConverterStringParaDecimal(valor) <= 0)
            {
                ViewBag.Erro = "A tag Valor deve ser maior que zero";
                return false;
            }

            if (string.IsNullOrWhiteSpace((string)root.Element("Servico").Element("Descricao")))
            {
                ViewBag.Erro = "A tag Descricao é obrigatória";
                return false;
            }
            return true;
        }
        private DateTime ConverterStringParaDateTime(string data)
        {
            DateTime resultado;

            if (DateTime.TryParseExact(data, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out resultado))
            {
                return resultado;
            }
            return DateTime.MinValue;
        }
        private decimal ConverterStringParaDecimal(string valor)
        {
            if (!decimal.TryParse(valor, out var resultado))
            {
                return 0;
            }
            return resultado;
        }

        private bool CnpjValido(string cnpj)
        {
            cnpj = cnpj.Trim().Replace(".", "").Replace("-", "").Replace("/", "");

            if (cnpj.Length != 14)
                return false;

            if (new string(cnpj[0], 14) == cnpj)
                return false;

            return true;
        }
    }
}
