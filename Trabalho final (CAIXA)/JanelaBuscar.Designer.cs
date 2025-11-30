
namespace Trabalho_final__CAIXA_
{
    partial class JanelaBuscar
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
            label1 = new Label();
            tr = new Label();
            txtBuscaCodigo = new TextBox();
            txtBuscaNome = new TextBox();
            btnBuscaConf = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(40, 75);
            label1.Name = "label1";
            label1.Size = new Size(162, 30);
            label1.TabIndex = 0;
            label1.Text = "COD.PRODUTO";
            // 
            // tr
            // 
            tr.AutoSize = true;
            tr.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            tr.Location = new Point(301, 75);
            tr.Name = "tr";
            tr.Size = new Size(113, 30);
            tr.TabIndex = 1;
            tr.Text = "PRODUTO";
            // 
            // txtBuscaCodigo
            // 
            txtBuscaCodigo.Location = new Point(40, 128);
            txtBuscaCodigo.Name = "txtBuscaCodigo";
            txtBuscaCodigo.Size = new Size(157, 23);
            txtBuscaCodigo.TabIndex = 2;
            // 
            // txtBuscaNome
            // 
            txtBuscaNome.Location = new Point(301, 128);
            txtBuscaNome.Name = "txtBuscaNome";
            txtBuscaNome.Size = new Size(140, 23);
            txtBuscaNome.TabIndex = 3;
            // 
            // btnBuscar2
            // 
            btnBuscaConf.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnBuscaConf.ForeColor = Color.Lime;
            btnBuscaConf.Location = new Point(158, 217);
            btnBuscaConf.Name = "btnBuscaConf";
            btnBuscaConf.Size = new Size(183, 39);
            btnBuscaConf.TabIndex = 4;
            btnBuscaConf.Text = "CONFIRMAR";
            btnBuscaConf.UseVisualStyleBackColor = true;
            btnBuscaConf.Click += btnBuscaConf_Click;
            // 
            // JanelaBuscar
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnBuscaConf);
            Controls.Add(txtBuscaNome);
            Controls.Add(txtBuscaCodigo);
            Controls.Add(tr);
            Controls.Add(label1);
            Name = "JanelaBuscar";
            Text = "JanelaBuscar";
         
        }

        #endregion

        private Label label1;
        private Label tr;
        private TextBox txtBuscaCodigo;
        private TextBox txtBuscaNome;
        private Button btnBuscaConf;
      
    }
}