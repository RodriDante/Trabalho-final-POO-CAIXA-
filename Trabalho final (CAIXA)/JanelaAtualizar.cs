using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Trabalho_final__CAIXA_
{
    public partial class JanelaAtualizar : Form
    {
        public JanelaAtualizar()
        {
            InitializeComponent();
        }
        private void btnMostrarLista_Click(object sender, EventArgs e)
        {
            if (ProdutoRepository.Produtos.Count == 0)
            {
                MessageBox.Show("Nenhum produto cadastrado.");
                return;
            }

            string lista = "";

            foreach (var p in ProdutoRepository.Produtos)
            {
                lista += $"Código: {p.Codigo} - Produto: {p.Nome}\n";
            }

            MessageBox.Show(lista, "Lista Atualizada");
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            this.Close();
        }



      

    }

}

