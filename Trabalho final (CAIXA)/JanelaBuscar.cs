
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Linq;

namespace Trabalho_final__CAIXA_
{
    public partial class JanelaBuscar : Form
    {
        public JanelaBuscar()
        {
            InitializeComponent();
        }

        private void btnBuscaConf_Click(object sender, EventArgs e)
        {
            string codigo = txtBuscaCodigo.Text;
            string nome = txtBuscaNome.Text;

            if (string.IsNullOrWhiteSpace(codigo) || string.IsNullOrWhiteSpace(nome))
            {
                MessageBox.Show("Digite o código e o nome do produto!");
                return;
            }


            Produto encontrado = ProdutoRepository.Produtos
            .FirstOrDefault(p => p.Codigo == codigo && p.Nome == nome);

            if (encontrado != null)
            {
                MessageBox.Show("Produto encontrado:\n\n" +
                                $"Código: {encontrado.Codigo}\n" +
                                $"Nome: {encontrado.Nome}");
            }
            else
            {
                MessageBox.Show("Produto NÃO encontrado!");
            }





        }
    }

}