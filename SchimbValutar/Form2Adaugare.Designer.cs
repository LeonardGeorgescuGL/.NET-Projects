namespace SchimbValutar
{
    partial class Form2Adaugare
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form2Adaugare));
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.tb1 = new System.Windows.Forms.TextBox();
            this.tbNrMon = new System.Windows.Forms.TextBox();
            this.tbNrZile = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.tbMonDorita = new System.Windows.Forms.TextBox();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.label7 = new System.Windows.Forms.Label();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.tbConversie = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.tbDen = new System.Windows.Forms.TextBox();
            this.tbSimbol = new System.Windows.Forms.TextBox();
            this.tbValoare = new System.Windows.Forms.TextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnSalveaza = new System.Windows.Forms.Button();
            this.btnConversie = new System.Windows.Forms.Button();
            this.btnCursuri = new System.Windows.Forms.Button();
            this.btnAdaugaLinie = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(25, 37);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(121, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Nume Registru";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(20, 128);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(171, 18);
            this.label2.TabIndex = 1;
            this.label2.Text = "Numar Monede Intoduse";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(20, 175);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(184, 18);
            this.label3.TabIndex = 2;
            this.label3.Text = "Numar zile observatie curs";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(23, 266);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(127, 18);
            this.label4.TabIndex = 3;
            this.label4.Text = "Monedele Primite ";
            // 
            // tb1
            // 
            this.tb1.Location = new System.Drawing.Point(176, 30);
            this.tb1.Multiline = true;
            this.tb1.Name = "tb1";
            this.tb1.Size = new System.Drawing.Size(140, 41);
            this.tb1.TabIndex = 0;
            // 
            // tbNrMon
            // 
            this.tbNrMon.Location = new System.Drawing.Point(248, 122);
            this.tbNrMon.Multiline = true;
            this.tbNrMon.Name = "tbNrMon";
            this.tbNrMon.Size = new System.Drawing.Size(80, 24);
            this.tbNrMon.TabIndex = 2;
            // 
            // tbNrZile
            // 
            this.tbNrZile.Location = new System.Drawing.Point(248, 174);
            this.tbNrZile.Multiline = true;
            this.tbNrZile.Name = "tbNrZile";
            this.tbNrZile.Size = new System.Drawing.Size(92, 19);
            this.tbNrZile.TabIndex = 3;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(22, 216);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(180, 40);
            this.label6.TabIndex = 8;
            this.label6.Text = "Moneda dorita\r\n(EUR/RON/USD/GBP)";
            // 
            // tbMonDorita
            // 
            this.tbMonDorita.Location = new System.Drawing.Point(213, 216);
            this.tbMonDorita.Multiline = true;
            this.tbMonDorita.Name = "tbMonDorita";
            this.tbMonDorita.Size = new System.Drawing.Size(127, 28);
            this.tbMonDorita.TabIndex = 4;
            // 
            // errorProvider1
            // 
            this.errorProvider1.BlinkRate = 125;
            this.errorProvider1.ContainerControl = this;
            this.errorProvider1.Icon = ((System.Drawing.Icon)(resources.GetObject("errorProvider1.Icon")));
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(26, 77);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(39, 18);
            this.label7.TabIndex = 10;
            this.label7.Text = "Data";
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Location = new System.Drawing.Point(115, 77);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(260, 22);
            this.dateTimePicker1.TabIndex = 1;
            // 
            // tbConversie
            // 
            this.tbConversie.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbConversie.Location = new System.Drawing.Point(451, 122);
            this.tbConversie.Multiline = true;
            this.tbConversie.Name = "tbConversie";
            this.tbConversie.Size = new System.Drawing.Size(152, 65);
            this.tbConversie.TabIndex = 1000;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(26, 311);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(82, 20);
            this.label8.TabIndex = 13;
            this.label8.Text = "Denumire";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(179, 305);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(149, 40);
            this.label9.TabIndex = 14;
            this.label9.Text = "Simbol(RON/USD/\r\nEUR/GBP)";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(343, 307);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(66, 20);
            this.label10.TabIndex = 15;
            this.label10.Text = "Valoare";
            // 
            // tbDen
            // 
            this.tbDen.Location = new System.Drawing.Point(19, 348);
            this.tbDen.Multiline = true;
            this.tbDen.Name = "tbDen";
            this.tbDen.Size = new System.Drawing.Size(127, 25);
            this.tbDen.TabIndex = 5;
            // 
            // tbSimbol
            // 
            this.tbSimbol.Location = new System.Drawing.Point(176, 348);
            this.tbSimbol.Multiline = true;
            this.tbSimbol.Name = "tbSimbol";
            this.tbSimbol.Size = new System.Drawing.Size(127, 25);
            this.tbSimbol.TabIndex = 6;
            // 
            // tbValoare
            // 
            this.tbValoare.Location = new System.Drawing.Point(338, 348);
            this.tbValoare.Multiline = true;
            this.tbValoare.Name = "tbValoare";
            this.tbValoare.Size = new System.Drawing.Size(127, 25);
            this.tbValoare.TabIndex = 7;
            // 
            // panel1
            // 
            this.panel1.AutoScroll = true;
            this.panel1.Controls.Add(this.btnSalveaza);
            this.panel1.Controls.Add(this.btnConversie);
            this.panel1.Controls.Add(this.btnCursuri);
            this.panel1.Controls.Add(this.btnAdaugaLinie);
            this.panel1.Controls.Add(this.label9);
            this.panel1.Controls.Add(this.tbMonDorita);
            this.panel1.Controls.Add(this.tbNrZile);
            this.panel1.Controls.Add(this.tbNrMon);
            this.panel1.Controls.Add(this.tb1);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.tbConversie);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(646, 643);
            this.panel1.TabIndex = 19;
            // 
            // btnSalveaza
            // 
            this.btnSalveaza.Location = new System.Drawing.Point(491, 349);
            this.btnSalveaza.Name = "btnSalveaza";
            this.btnSalveaza.Size = new System.Drawing.Size(143, 30);
            this.btnSalveaza.TabIndex = 1004;
            this.btnSalveaza.Text = "Salveaza Tranzactia";
            this.btnSalveaza.UseVisualStyleBackColor = true;
            this.btnSalveaza.Click += new System.EventHandler(this.btnSalveaza_Click);
            // 
            // btnConversie
            // 
            this.btnConversie.Location = new System.Drawing.Point(451, 77);
            this.btnConversie.Name = "btnConversie";
            this.btnConversie.Size = new System.Drawing.Size(138, 31);
            this.btnConversie.TabIndex = 1003;
            this.btnConversie.Text = "Conversie Suma";
            this.btnConversie.UseVisualStyleBackColor = true;
            this.btnConversie.Click += new System.EventHandler(this.btnConversie_Click);
            // 
            // btnCursuri
            // 
            this.btnCursuri.Location = new System.Drawing.Point(438, 216);
            this.btnCursuri.Name = "btnCursuri";
            this.btnCursuri.Size = new System.Drawing.Size(180, 36);
            this.btnCursuri.TabIndex = 1002;
            this.btnCursuri.Text = "Adauga Cursuri Valutare ";
            this.btnCursuri.UseVisualStyleBackColor = true;
            this.btnCursuri.Click += new System.EventHandler(this.btnCursuri_Click);
            // 
            // btnAdaugaLinie
            // 
            this.btnAdaugaLinie.Location = new System.Drawing.Point(491, 289);
            this.btnAdaugaLinie.Name = "btnAdaugaLinie";
            this.btnAdaugaLinie.Size = new System.Drawing.Size(127, 38);
            this.btnAdaugaLinie.TabIndex = 1001;
            this.btnAdaugaLinie.Text = "Adauga Linie";
            this.btnAdaugaLinie.UseVisualStyleBackColor = true;
            this.btnAdaugaLinie.Click += new System.EventHandler(this.btnAdaugaLinie_Click_1);
            // 
            // Form2Adaugare
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(646, 643);
            this.Controls.Add(this.tbValoare);
            this.Controls.Add(this.tbSimbol);
            this.Controls.Add(this.tbDen);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.dateTimePicker1);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.panel1);
            this.Name = "Form2Adaugare";
            this.Text = "Form2Adaugare";
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox tb1;
        private System.Windows.Forms.TextBox tbNrMon;
        private System.Windows.Forms.TextBox tbNrZile;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox tbMonDorita;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.TextBox tbValoare;
        private System.Windows.Forms.TextBox tbSimbol;
        private System.Windows.Forms.TextBox tbDen;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox tbConversie;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnAdaugaLinie;
        private System.Windows.Forms.Button btnCursuri;
        private System.Windows.Forms.Button btnConversie;
        private System.Windows.Forms.Button btnSalveaza;
    }
}