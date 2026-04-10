namespace WindowsFormsApp1
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.consumoLbl = new System.Windows.Forms.Label();
            this.directorySearcher1 = new System.DirectoryServices.DirectorySearcher();
            this.CostoTxT = new System.Windows.Forms.GroupBox();
            this.UsuarioCTxT = new System.Windows.Forms.ComboBox();
            this.UsuarioLbl = new System.Windows.Forms.Label();
            this.ConsumoTxT = new System.Windows.Forms.TextBox();
            this.CalcularBttn = new System.Windows.Forms.Button();
            this.TotalLbl = new System.Windows.Forms.Label();
            this.TotalLbl2 = new System.Windows.Forms.Label();
            this.CostoTxT.SuspendLayout();
            this.SuspendLayout();
            // 
            // consumoLbl
            // 
            this.consumoLbl.AutoSize = true;
            this.consumoLbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.consumoLbl.Location = new System.Drawing.Point(110, 52);
            this.consumoLbl.Name = "consumoLbl";
            this.consumoLbl.Size = new System.Drawing.Size(91, 16);
            this.consumoLbl.TabIndex = 0;
            this.consumoLbl.Text = "Consumo (kw)";
            this.consumoLbl.Click += new System.EventHandler(this.label1_Click);
            // 
            // directorySearcher1
            // 
            this.directorySearcher1.ClientTimeout = System.TimeSpan.Parse("-00:00:01");
            this.directorySearcher1.ServerPageTimeLimit = System.TimeSpan.Parse("-00:00:01");
            this.directorySearcher1.ServerTimeLimit = System.TimeSpan.Parse("-00:00:01");
            // 
            // CostoTxT
            // 
            this.CostoTxT.Controls.Add(this.TotalLbl2);
            this.CostoTxT.Controls.Add(this.TotalLbl);
            this.CostoTxT.Controls.Add(this.CalcularBttn);
            this.CostoTxT.Controls.Add(this.UsuarioCTxT);
            this.CostoTxT.Controls.Add(this.UsuarioLbl);
            this.CostoTxT.Controls.Add(this.ConsumoTxT);
            this.CostoTxT.Controls.Add(this.consumoLbl);
            this.CostoTxT.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CostoTxT.Location = new System.Drawing.Point(21, 7);
            this.CostoTxT.Name = "CostoTxT";
            this.CostoTxT.Size = new System.Drawing.Size(522, 340);
            this.CostoTxT.TabIndex = 1;
            this.CostoTxT.TabStop = false;
            this.CostoTxT.Text = "Tu consumo de luz";
            this.CostoTxT.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // UsuarioCTxT
            // 
            this.UsuarioCTxT.FormattingEnabled = true;
            this.UsuarioCTxT.Location = new System.Drawing.Point(239, 99);
            this.UsuarioCTxT.Name = "UsuarioCTxT";
            this.UsuarioCTxT.Size = new System.Drawing.Size(145, 24);
            this.UsuarioCTxT.TabIndex = 2;
            // 
            // UsuarioLbl
            // 
            this.UsuarioLbl.AutoSize = true;
            this.UsuarioLbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.UsuarioLbl.Location = new System.Drawing.Point(110, 107);
            this.UsuarioLbl.Name = "UsuarioLbl";
            this.UsuarioLbl.Size = new System.Drawing.Size(101, 16);
            this.UsuarioLbl.TabIndex = 3;
            this.UsuarioLbl.Text = "Tipo de usuario";
            this.UsuarioLbl.Click += new System.EventHandler(this.label2_Click);
            // 
            // ConsumoTxT
            // 
            this.ConsumoTxT.Location = new System.Drawing.Point(239, 52);
            this.ConsumoTxT.Name = "ConsumoTxT";
            this.ConsumoTxT.Size = new System.Drawing.Size(145, 22);
            this.ConsumoTxT.TabIndex = 1;
            // 
            // CalcularBttn
            // 
            this.CalcularBttn.Location = new System.Drawing.Point(197, 155);
            this.CalcularBttn.Name = "CalcularBttn";
            this.CalcularBttn.Size = new System.Drawing.Size(125, 38);
            this.CalcularBttn.TabIndex = 4;
            this.CalcularBttn.Text = "Calcular";
            this.CalcularBttn.UseVisualStyleBackColor = true;
            this.CalcularBttn.Click += new System.EventHandler(this.button1_Click);
            // 
            // TotalLbl
            // 
            this.TotalLbl.AutoSize = true;
            this.TotalLbl.Location = new System.Drawing.Point(158, 233);
            this.TotalLbl.Name = "TotalLbl";
            this.TotalLbl.Size = new System.Drawing.Size(81, 16);
            this.TotalLbl.TabIndex = 5;
            this.TotalLbl.Text = "Costo total";
            // 
            // TotalLbl2
            // 
            this.TotalLbl2.AutoSize = true;
            this.TotalLbl2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TotalLbl2.Location = new System.Drawing.Point(308, 233);
            this.TotalLbl2.Name = "TotalLbl2";
            this.TotalLbl2.Size = new System.Drawing.Size(14, 16);
            this.TotalLbl2.TabIndex = 6;
            this.TotalLbl2.Text = "0";
            this.TotalLbl2.Click += new System.EventHandler(this.label3_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(589, 324);
            this.Controls.Add(this.CostoTxT);
            this.Name = "Form1";
            this.Text = "Form1";
            this.CostoTxT.ResumeLayout(false);
            this.CostoTxT.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label consumoLbl;
        private System.DirectoryServices.DirectorySearcher directorySearcher1;
        private System.Windows.Forms.GroupBox CostoTxT;
        private System.Windows.Forms.Label UsuarioLbl;
        private System.Windows.Forms.TextBox ConsumoTxT;
        private System.Windows.Forms.ComboBox UsuarioCTxT;
        private System.Windows.Forms.Button CalcularBttn;
        private System.Windows.Forms.Label TotalLbl;
        private System.Windows.Forms.Label TotalLbl2;
    }
}

