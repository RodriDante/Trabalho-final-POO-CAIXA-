using System;
using System.Linq;
using System.Windows.Forms;

namespace Trabalho_final__CAIXA_
{
    public partial class JanelaExcluir : Form
    {
        public JanelaExcluir()
        {
            InitializeComponent();
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            string codigo = txtCodigoExcluir.Text;
            string nome = txtNomeExcluir.Text;

            if (string.IsNullOrWhiteSpace(codigo) || string.IsNullOrWhiteSpace(nome))
            {
                MessageBox.Show("Preencha todos os campos!");
                return;
            }

           
            Produto produto = ProdutoRepository.Produtos
                .FirstOrDefault(p => p.Codigo == codigo && p.Nome == nome);

            if (produto == null)
            {
                MessageBox.Show("Produto não encontrado!");
                return;
            }

            
            ProdutoRepository.Produtos.Remove(produto);

            MessageBox.Show("Produto removido com sucesso!");

            txtCodigoExcluir.Clear();
            txtNomeExcluir.Clear();
        }
    }
}