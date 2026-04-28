namespace ProcessadorNotasVetor
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            nudNota1 = new NumericUpDown();
            nudNota2 = new NumericUpDown();
            nudNota3 = new NumericUpDown();
            nudNota4 = new NumericUpDown();
            nudNota5 = new NumericUpDown();
            btnProcessar = new Button();
            lblSoma = new Label();
            lblMedia = new Label();
            lblMaior = new Label();
            lblMenor = new Label();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)nudNota1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudNota2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudNota3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudNota4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudNota5).BeginInit();
            SuspendLayout();
            // 
            // nudNota1
            // 
            nudNota1.DecimalPlaces = 2;
            nudNota1.Location = new Point(24, 92);
            nudNota1.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nudNota1.Name = "nudNota1";
            nudNota1.Size = new Size(100, 27);
            nudNota1.TabIndex = 0;
            // 
            // nudNota2
            // 
            nudNota2.DecimalPlaces = 2;
            nudNota2.Location = new Point(24, 134);
            nudNota2.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nudNota2.Name = "nudNota2";
            nudNota2.Size = new Size(100, 27);
            nudNota2.TabIndex = 1;
            // 
            // nudNota3
            // 
            nudNota3.DecimalPlaces = 2;
            nudNota3.Location = new Point(24, 178);
            nudNota3.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nudNota3.Name = "nudNota3";
            nudNota3.Size = new Size(100, 27);
            nudNota3.TabIndex = 2;
            // 
            // nudNota4
            // 
            nudNota4.DecimalPlaces = 2;
            nudNota4.Location = new Point(24, 224);
            nudNota4.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nudNota4.Name = "nudNota4";
            nudNota4.Size = new Size(100, 27);
            nudNota4.TabIndex = 3;
            // 
            // nudNota5
            // 
            nudNota5.DecimalPlaces = 2;
            nudNota5.Location = new Point(24, 272);
            nudNota5.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nudNota5.Name = "nudNota5";
            nudNota5.Size = new Size(100, 27);
            nudNota5.TabIndex = 4;
            // 
            // btnProcessar
            // 
            btnProcessar.Location = new Point(152, 178);
            btnProcessar.Name = "btnProcessar";
            btnProcessar.Size = new Size(100, 30);
            btnProcessar.TabIndex = 5;
            btnProcessar.Text = "Processar";
            btnProcessar.UseVisualStyleBackColor = true;
            btnProcessar.Click += btnProcessar_Click;
            // 
            // lblSoma
            // 
            lblSoma.AutoSize = true;
            lblSoma.Location = new Point(300, 136);
            lblSoma.Name = "lblSoma";
            lblSoma.Size = new Size(87, 20);
            lblSoma.TabIndex = 6;
            lblSoma.Text = "Soma Total:";
            lblSoma.Click += lblSoma_Click;
            // 
            // lblMedia
            // 
            lblMedia.AutoSize = true;
            lblMedia.Location = new Point(426, 136);
            lblMedia.Name = "lblMedia";
            lblMedia.Size = new Size(127, 20);
            lblMedia.TabIndex = 7;
            lblMedia.Text = "Média Aritmética:";
            // 
            // lblMaior
            // 
            lblMaior.AutoSize = true;
            lblMaior.Location = new Point(300, 188);
            lblMaior.Name = "lblMaior";
            lblMaior.Size = new Size(88, 20);
            lblMaior.TabIndex = 8;
            lblMaior.Text = "Maior Nota:";
            // 
            // lblMenor
            // 
            lblMenor.AutoSize = true;
            lblMenor.Location = new Point(426, 188);
            lblMenor.Name = "lblMenor";
            lblMenor.Size = new Size(92, 20);
            lblMenor.TabIndex = 9;
            lblMenor.Text = "Menor Nota:";
            lblMenor.Click += lblMenor_Click_1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 27);
            label1.Name = "label1";
            label1.Size = new Size(157, 23);
            label1.TabIndex = 10;
            label1.Text = "Entrada de Dados:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(166, 29);
            label2.Name = "label2";
            label2.Size = new Size(153, 20);
            label2.TabIndex = 11;
            label2.Text = "Insira as Notas (0-10) ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ActiveCaptionText;
            label3.Location = new Point(270, 92);
            label3.Name = "label3";
            label3.Size = new Size(294, 28);
            label3.TabIndex = 12;
            label3.Text = "Resultados do Processamento";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(605, 369);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lblMenor);
            Controls.Add(lblMaior);
            Controls.Add(lblMedia);
            Controls.Add(lblSoma);
            Controls.Add(btnProcessar);
            Controls.Add(nudNota5);
            Controls.Add(nudNota4);
            Controls.Add(nudNota3);
            Controls.Add(nudNota2);
            Controls.Add(nudNota1);
            Name = "Form1";
            Text = "Processador de Notas";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)nudNota1).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudNota2).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudNota3).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudNota4).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudNota5).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private NumericUpDown nudNota1;
        private NumericUpDown nudNota2;
        private NumericUpDown nudNota3;
        private NumericUpDown nudNota4;
        private NumericUpDown nudNota5;
        private Button btnProcessar;
        private Label lblSoma;
        private Label lblMedia;
        private Label lblMaior;
        private Label lblMenor;
        private Label label1;
        private Label label2;
        private Label label3;
    }
}
