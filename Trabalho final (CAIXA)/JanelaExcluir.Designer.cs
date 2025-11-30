
namespace Trabalho_final__CAIXA_
{
    partial class JanelaExcluir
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
            txtCodigoExcluir = new TextBox();
            txtNomeExcluir = new TextBox();
            label1 = new Label();
            label2 = new Label();
            btnExcluir = new Button();
            SuspendLayout();
            // 
            // txtCodigoExcluir
            // 
            txtCodigoExcluir.Location = new Point(29, 132);
            txtCodigoExcluir.Name = "txtCodigoExcluir";
            txtCodigoExcluir.Size = new Size(186, 23);
            txtCodigoExcluir.TabIndex = 0;
            // 
            // txtNomeExcluir
            // 
            txtNomeExcluir.Location = new Point(295, 132);
            txtNomeExcluir.Name = "txtNomeExcluir";
            txtNomeExcluir.Size = new Size(163, 23);
            txtNomeExcluir.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(29, 57);
            label1.Name = "label1";
            label1.Size = new Size(186, 32);
            label1.TabIndex = 2;
            label1.Text = "COD.PRODUTO";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(307, 57);
            label2.Name = "label2";
            label2.Size = new Size(129, 32);
            label2.TabIndex = 3;
            label2.Text = "PRODUTO";
            // 
            // btnExcluir
            // 
            btnExcluir.Font = new Font("Segoe UI", 18F, FontStyle.Italic, GraphicsUnit.Point, 0);
            btnExcluir.ForeColor = Color.FromArgb(128, 255, 128);
            btnExcluir.Location = new Point(121, 204);
            btnExcluir.Name = "btnExcluir";
            btnExcluir.Size = new Size(169, 37);
            btnExcluir.TabIndex = 4;
            btnExcluir.Text = "CONFIRMAR";
            btnExcluir.UseVisualStyleBackColor = true;
            btnExcluir.Click += btnExcluir_Click;
            // 
            // JanelaExcluir
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnExcluir);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtNomeExcluir);
            Controls.Add(txtCodigoExcluir);
            Name = "JanelaExcluir";
            Text = "JanelaExcluir";
            Click += btnExcluir_Click;
            ResumeLayout(false);
            PerformLayout();
        }

       

        #endregion

        private TextBox txtCodigoExcluir;
        private TextBox txtNomeExcluir;
        private Label label1;
        private Label label2;
        private Button btnExcluir;
    }
}