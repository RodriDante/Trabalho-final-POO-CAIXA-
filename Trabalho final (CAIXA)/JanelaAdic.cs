using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Trabalho_final__CAIXA_; 

namespace Trabalho_final__CAIXA_
{
    public partial class JanelaAdic : Form
    {

        private readonly List<Produto> listaProdutos = new List<Produto>();
        public JanelaAdic()
        {
            InitializeComponent();
        }

        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            string codigo = txtCodigo.Text;
            string nome = txtProduto.Text;

            if (string.IsNullOrWhiteSpace(codigo) || string.IsNullOrWhiteSpace(nome))
            {
                MessageBox.Show("Preencha todos os campos!");
                return; 
            }

            Produto p = new Produto
            {
                Codigo = codigo,
                Nome = nome
            };

            
            ProdutoRepository.Produtos.Add(p);
            txtCodigo.Clear();
            txtProduto.Clear();
        }

        
    }
}










