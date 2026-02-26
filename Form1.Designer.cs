namespace ExamenPrueba4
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
            this.pbVideo = new System.Windows.Forms.PictureBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.tbCerca1 = new System.Windows.Forms.TextBox();
            this.btnGris1 = new System.Windows.Forms.Button();
            this.btnSuavitzat1 = new System.Windows.Forms.Button();
            this.btnSegmentacio1 = new System.Windows.Forms.Button();
            this.btnContorn1 = new System.Windows.Forms.Button();
            this.btnAfegir1 = new System.Windows.Forms.Button();
            this.btnInforme1 = new System.Windows.Forms.Button();
            this.btnCarregar = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pbVideo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // pbVideo
            // 
            this.pbVideo.Location = new System.Drawing.Point(36, 33);
            this.pbVideo.Name = "pbVideo";
            this.pbVideo.Size = new System.Drawing.Size(182, 144);
            this.pbVideo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbVideo.TabIndex = 0;
            this.pbVideo.TabStop = false;
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(263, 47);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(205, 119);
            this.dataGridView1.TabIndex = 1;
            // 
            // tbCerca1
            // 
            this.tbCerca1.Location = new System.Drawing.Point(309, 21);
            this.tbCerca1.Name = "tbCerca1";
            this.tbCerca1.Size = new System.Drawing.Size(100, 20);
            this.tbCerca1.TabIndex = 2;
            this.tbCerca1.TextChanged += new System.EventHandler(this.tbCerca1_TextChanged);
            // 
            // btnGris1
            // 
            this.btnGris1.Location = new System.Drawing.Point(36, 223);
            this.btnGris1.Name = "btnGris1";
            this.btnGris1.Size = new System.Drawing.Size(75, 23);
            this.btnGris1.TabIndex = 3;
            this.btnGris1.Text = "Gris";
            this.btnGris1.UseVisualStyleBackColor = true;
            this.btnGris1.Click += new System.EventHandler(this.btnGris1_Click);
            // 
            // btnSuavitzat1
            // 
            this.btnSuavitzat1.Location = new System.Drawing.Point(143, 223);
            this.btnSuavitzat1.Name = "btnSuavitzat1";
            this.btnSuavitzat1.Size = new System.Drawing.Size(75, 23);
            this.btnSuavitzat1.TabIndex = 4;
            this.btnSuavitzat1.Text = "Suavitzat";
            this.btnSuavitzat1.UseVisualStyleBackColor = true;
            this.btnSuavitzat1.Click += new System.EventHandler(this.btnSuavitzat1_Click);
            // 
            // btnSegmentacio1
            // 
            this.btnSegmentacio1.Location = new System.Drawing.Point(263, 223);
            this.btnSegmentacio1.Name = "btnSegmentacio1";
            this.btnSegmentacio1.Size = new System.Drawing.Size(96, 23);
            this.btnSegmentacio1.TabIndex = 5;
            this.btnSegmentacio1.Text = "Segmentacio";
            this.btnSegmentacio1.UseVisualStyleBackColor = true;
            this.btnSegmentacio1.Click += new System.EventHandler(this.btnSegmentacio1_Click);
            // 
            // btnContorn1
            // 
            this.btnContorn1.Location = new System.Drawing.Point(36, 287);
            this.btnContorn1.Name = "btnContorn1";
            this.btnContorn1.Size = new System.Drawing.Size(75, 23);
            this.btnContorn1.TabIndex = 6;
            this.btnContorn1.Text = "Deteccio";
            this.btnContorn1.UseVisualStyleBackColor = true;
            this.btnContorn1.Click += new System.EventHandler(this.btnContorn1_Click);
            // 
            // btnAfegir1
            // 
            this.btnAfegir1.Location = new System.Drawing.Point(153, 287);
            this.btnAfegir1.Name = "btnAfegir1";
            this.btnAfegir1.Size = new System.Drawing.Size(75, 23);
            this.btnAfegir1.TabIndex = 7;
            this.btnAfegir1.Text = "Afegir Peca";
            this.btnAfegir1.UseVisualStyleBackColor = true;
            this.btnAfegir1.Click += new System.EventHandler(this.btnAfegir1_Click);
            // 
            // btnInforme1
            // 
            this.btnInforme1.Location = new System.Drawing.Point(276, 286);
            this.btnInforme1.Name = "btnInforme1";
            this.btnInforme1.Size = new System.Drawing.Size(75, 23);
            this.btnInforme1.TabIndex = 8;
            this.btnInforme1.Text = "Generar PDF";
            this.btnInforme1.UseVisualStyleBackColor = true;
            this.btnInforme1.Click += new System.EventHandler(this.btnInforme1_Click);
            // 
            // btnCarregar
            // 
            this.btnCarregar.Location = new System.Drawing.Point(404, 306);
            this.btnCarregar.Name = "btnCarregar";
            this.btnCarregar.Size = new System.Drawing.Size(110, 23);
            this.btnCarregar.TabIndex = 9;
            this.btnCarregar.Text = "Cargar imagen";
            this.btnCarregar.UseVisualStyleBackColor = true;
            this.btnCarregar.Click += new System.EventHandler(this.btnCarregar_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(46, 331);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(35, 13);
            this.label1.TabIndex = 10;
            this.label1.Text = "label1";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(342, 5);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(29, 13);
            this.label2.TabIndex = 11;
            this.label2.Text = "Filtro";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnCarregar);
            this.Controls.Add(this.btnInforme1);
            this.Controls.Add(this.btnAfegir1);
            this.Controls.Add(this.btnContorn1);
            this.Controls.Add(this.btnSegmentacio1);
            this.Controls.Add(this.btnSuavitzat1);
            this.Controls.Add(this.btnGris1);
            this.Controls.Add(this.tbCerca1);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.pbVideo);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pbVideo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pbVideo;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.TextBox tbCerca1;
        private System.Windows.Forms.Button btnGris1;
        private System.Windows.Forms.Button btnSuavitzat1;
        private System.Windows.Forms.Button btnSegmentacio1;
        private System.Windows.Forms.Button btnContorn1;
        private System.Windows.Forms.Button btnAfegir1;
        private System.Windows.Forms.Button btnInforme1;
        private System.Windows.Forms.Button btnCarregar;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}

