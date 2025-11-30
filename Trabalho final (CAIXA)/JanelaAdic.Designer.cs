
namespace Trabalho_final__CAIXA_
{
    partial class JanelaAdic
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Label1 = new Label();
            txtCodigo = new TextBox();
            txtProduto = new TextBox();
            Produto = new Label();
            btnConfirmar = new Button();
            SuspendLayout();
            // 
            // Label1
            // 
            Label1.AutoSize = true;
            Label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Label1.Location = new Point(73, 61);
            Label1.Name = "Label1";
            Label1.Size = new Size(186, 32);
            Label1.TabIndex = 0;
            Label1.Text = "COD.PRODUTO";
            Label1.Click += label1_Click;
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new Point(73, 109);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(180, 23);
            txtCodigo.TabIndex = 1;
            txtCodigo.TextChanged += textBox1_TextChanged;
            // 
            // txtProduto
            // 
            txtProduto.Location = new Point(409, 109);
            txtProduto.Name = "txtProduto";
            txtProduto.Size = new Size(162, 23);
            txtProduto.TabIndex = 2;
            // 
            // Produto
            // 
            Produto.AutoSize = true;
            Produto.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Produto.Location = new Point(409, 61);
            Produto.Name = "Produto";
            Produto.Size = new Size(136, 32);
            Produto.TabIndex = 3;
            Produto.Text = "PRODUTO ";
            // 
            // btnConfirmar
            // 
            btnConfirmar.Font = new Font("Segoe UI", 18F, FontStyle.Italic, GraphicsUnit.Point, 0);
            btnConfirmar.ForeColor = Color.FromArgb(128, 255, 128);
            btnConfirmar.Location = new Point(221, 204);
            btnConfirmar.Name = "btnConfirmar";
            btnConfirmar.Size = new Size(202, 46);
            btnConfirmar.TabIndex = 4;
            btnConfirmar.Text = "CONFIRMAR ";
            btnConfirmar.UseVisualStyleBackColor = true;
            btnConfirmar.Click += btnConfirmar_Click;
            // 
            // JanelaAdic
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnConfirmar);
            Controls.Add(Produto);
            Controls.Add(txtProduto);
            Controls.Add(txtCodigo);
            Controls.Add(Label1);
            Name = "JanelaAdic";
            Text = "JanelaAdic";
            Click += btnConfirmar_Click;
            ResumeLayout(false);
            PerformLayout();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            
        }

        #endregion

        private Label Label1;
        private TextBox txtCodigo;
        private TextBox txtProduto;
        private Label Produto;
        private Button btnConfirmar;
    }
}