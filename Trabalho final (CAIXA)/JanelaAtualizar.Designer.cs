namespace Trabalho_final__CAIXA_
{
    partial class JanelaAtualizar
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
            btnMostrarLista = new Button();
            label1 = new Label();
            btnSair = new Button();
            SuspendLayout();
            // 
            // btnMostrarLista
            // 
            btnMostrarLista.Font = new Font("Segoe UI", 18F, FontStyle.Italic, GraphicsUnit.Point, 0);
            btnMostrarLista.ForeColor = Color.MediumBlue;
            btnMostrarLista.Location = new Point(22, 164);
            btnMostrarLista.Name = "btnMostrarLista";
            btnMostrarLista.Size = new Size(356, 43);
            btnMostrarLista.TabIndex = 2;
            btnMostrarLista.Text = "MOSTRAR LISTA ATUALIZADA ";
            btnMostrarLista.UseVisualStyleBackColor = true;
            btnMostrarLista.Click += btnMostrarLista_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 25);
            label1.Name = "label1";
            label1.Size = new Size(672, 40);
            label1.TabIndex = 3;
            label1.Text = "DESEJA VER A LISTA DE PRODUTOS ATUALIZADA ? ";
            // 
            // btnSair
            // 
            btnSair.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSair.ForeColor = Color.Red;
            btnSair.Location = new Point(497, 169);
            btnSair.Name = "btnSair";
            btnSair.Size = new Size(90, 38);
            btnSair.TabIndex = 4;
            btnSair.Text = "SAIR ";
            btnSair.UseVisualStyleBackColor = true;
            btnSair.Click += btnSair_Click;
            // 
            // JanelaAtualizar
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnSair);
            Controls.Add(label1);
            Controls.Add(btnMostrarLista);
            Name = "JanelaAtualizar";
            Text = "JanelaAtualizar";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnMostrarLista;
        private Label label1;
        private Button btnSair;
    }
}