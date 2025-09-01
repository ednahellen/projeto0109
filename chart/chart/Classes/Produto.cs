using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace chart

{
    internal class Produto
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string CodigoBarras { get; set; }
        public string Quantidade { get; set; }
        public double Peso { get; set; }
        public DateTime Validade { get; set; }
        public DateTime DataEntrada { get; set; }
        public string Categoria { get; set; }
    }

}
