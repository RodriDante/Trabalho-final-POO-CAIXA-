using System.Windows.Forms;

namespace Trabalho_final__CAIXA_
{
    public partial class Form1 : Form
    {
    

        public Form1()
        {
            InitializeComponent();
        }

        private void btnAdicionar_Click(object sender, EventArgs e)
        {
            JanelaAdic janelaAdic = new JanelaAdic();
            janelaAdic.ShowDialog();

        }
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            JanelaBuscar janelaBuscar = new JanelaBuscar();
            janelaBuscar.ShowDialog();
        }

        private void btnAtualizar_Click(object sender, EventArgs e)
        {
            JanelaAtualizar janelaAtualizar = new JanelaAtualizar();
            janelaAtualizar.ShowDialog();
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            JanelaExcluir janelaExcluir = new JanelaExcluir();
            janelaExcluir.ShowDialog();

        }
    


        }
    }

