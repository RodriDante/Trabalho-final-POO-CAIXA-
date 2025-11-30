using System;
using System.Collections.Generic;
using System.Text;


namespace Trabalho_final__CAIXA_
    {
        public class Produto
        {
            public string Codigo { get; set; }
            public string Nome { get; set; }

            public override string ToString()
            {
                return $"{Codigo} - {Nome}";
            }
        }
    }

