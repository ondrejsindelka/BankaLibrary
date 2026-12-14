namespace WinFormsBanka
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
            groupBox1 = new GroupBox();
            radioButtonUcetKontokorentni = new RadioButton();
            radioButtonUcetSporici = new RadioButton();
            radioButtonUcetBezny = new RadioButton();
            numericUpDown1 = new NumericUpDown();
            textBoxMajitelVesmiru = new TextBox();
            textBoxCisloUctu = new TextBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            label4 = new Label();
            labelKodBanky = new Label();
            groupBox2 = new GroupBox();
            groupBoxTransakce = new GroupBox();
            groupBox4 = new GroupBox();
            label5 = new Label();
            numericUpDown2 = new NumericUpDown();
            label6 = new Label();
            numericUpDown3 = new NumericUpDown();
            label7 = new Label();
            label8 = new Label();
            statusStripLabel = new StatusStrip();
            comboBox1 = new ComboBox();
            numericUpDown4 = new NumericUpDown();
            label9 = new Label();
            label10 = new Label();
            button1 = new Button();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            groupBoxTransakce.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown4).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(radioButtonUcetKontokorentni);
            groupBox1.Controls.Add(radioButtonUcetSporici);
            groupBox1.Controls.Add(radioButtonUcetBezny);
            groupBox1.Controls.Add(numericUpDown3);
            groupBox1.Controls.Add(numericUpDown2);
            groupBox1.Controls.Add(numericUpDown1);
            groupBox1.Controls.Add(textBoxMajitelVesmiru);
            groupBox1.Controls.Add(textBoxCisloUctu);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(labelKodBanky);
            groupBox1.Controls.Add(groupBox2);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(561, 450);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Novy ucet";
            // 
            // radioButtonUcetKontokorentni
            // 
            radioButtonUcetKontokorentni.AutoSize = true;
            radioButtonUcetKontokorentni.Location = new Point(42, 261);
            radioButtonUcetKontokorentni.Name = "radioButtonUcetKontokorentni";
            radioButtonUcetKontokorentni.Size = new Size(127, 19);
            radioButtonUcetKontokorentni.TabIndex = 6;
            radioButtonUcetKontokorentni.TabStop = true;
            radioButtonUcetKontokorentni.Text = "Kontokorentní účet";
            radioButtonUcetKontokorentni.UseVisualStyleBackColor = true;
            // 
            // radioButtonUcetSporici
            // 
            radioButtonUcetSporici.AutoSize = true;
            radioButtonUcetSporici.Location = new Point(42, 285);
            radioButtonUcetSporici.Name = "radioButtonUcetSporici";
            radioButtonUcetSporici.Size = new Size(87, 19);
            radioButtonUcetSporici.TabIndex = 6;
            radioButtonUcetSporici.TabStop = true;
            radioButtonUcetSporici.Text = "Spořící účet";
            radioButtonUcetSporici.UseVisualStyleBackColor = true;
            // 
            // radioButtonUcetBezny
            // 
            radioButtonUcetBezny.AutoSize = true;
            radioButtonUcetBezny.Location = new Point(42, 237);
            radioButtonUcetBezny.Name = "radioButtonUcetBezny";
            radioButtonUcetBezny.Size = new Size(82, 19);
            radioButtonUcetBezny.TabIndex = 6;
            radioButtonUcetBezny.TabStop = true;
            radioButtonUcetBezny.Text = "Běžný účet";
            radioButtonUcetBezny.UseVisualStyleBackColor = true;
            // 
            // numericUpDown1
            // 
            numericUpDown1.Location = new Point(117, 111);
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(195, 23);
            numericUpDown1.TabIndex = 5;
            // 
            // textBoxMajitelVesmiru
            // 
            textBoxMajitelVesmiru.Location = new Point(117, 81);
            textBoxMajitelVesmiru.Name = "textBoxMajitelVesmiru";
            textBoxMajitelVesmiru.Size = new Size(195, 23);
            textBoxMajitelVesmiru.TabIndex = 4;
            // 
            // textBoxCisloUctu
            // 
            textBoxCisloUctu.Location = new Point(117, 52);
            textBoxCisloUctu.Name = "textBoxCisloUctu";
            textBoxCisloUctu.Size = new Size(195, 23);
            textBoxCisloUctu.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(48, 113);
            label3.Name = "label3";
            label3.Size = new Size(55, 15);
            label3.TabIndex = 3;
            label3.Text = "Zůstatek:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(48, 86);
            label2.Name = "label2";
            label2.Size = new Size(46, 15);
            label2.TabIndex = 3;
            label2.Text = "Majitel:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(48, 58);
            label1.Name = "label1";
            label1.Size = new Size(63, 15);
            label1.TabIndex = 3;
            label1.Text = "Čislo účtu:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(318, 115);
            label4.Name = "label4";
            label4.Size = new Size(20, 15);
            label4.TabIndex = 2;
            label4.Text = "Kč";
            // 
            // labelKodBanky
            // 
            labelKodBanky.AutoSize = true;
            labelKodBanky.Location = new Point(318, 58);
            labelKodBanky.Name = "labelKodBanky";
            labelKodBanky.Size = new Size(68, 15);
            labelKodBanky.TabIndex = 2;
            labelKodBanky.Text = "kod banky: ";
            // 
            // groupBox2
            // 
            groupBox2.Location = new Point(8, 8);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(0, 0);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "groupBox2";
            // 
            // groupBoxTransakce
            // 
            groupBoxTransakce.Controls.Add(button1);
            groupBoxTransakce.Controls.Add(numericUpDown4);
            groupBoxTransakce.Controls.Add(label9);
            groupBoxTransakce.Controls.Add(label10);
            groupBoxTransakce.Controls.Add(comboBox1);
            groupBoxTransakce.Controls.Add(groupBox4);
            groupBoxTransakce.Location = new Point(588, 12);
            groupBoxTransakce.Name = "groupBoxTransakce";
            groupBoxTransakce.Size = new Size(589, 450);
            groupBoxTransakce.TabIndex = 2;
            groupBoxTransakce.TabStop = false;
            groupBoxTransakce.Text = "Transakce";
            // 
            // groupBox4
            // 
            groupBox4.Location = new Point(8, 8);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(0, 0);
            groupBox4.TabIndex = 1;
            groupBox4.TabStop = false;
            groupBox4.Text = "groupBox4";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(473, 260);
            label5.Name = "label5";
            label5.Size = new Size(20, 15);
            label5.TabIndex = 2;
            label5.Text = "Kč";
            // 
            // numericUpDown2
            // 
            numericUpDown2.Location = new Point(318, 258);
            numericUpDown2.Name = "numericUpDown2";
            numericUpDown2.Size = new Size(149, 23);
            numericUpDown2.TabIndex = 5;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(473, 289);
            label6.Name = "label6";
            label6.Size = new Size(17, 15);
            label6.TabIndex = 2;
            label6.Text = "%";
            // 
            // numericUpDown3
            // 
            numericUpDown3.Location = new Point(318, 287);
            numericUpDown3.Name = "numericUpDown3";
            numericUpDown3.Size = new Size(149, 23);
            numericUpDown3.TabIndex = 5;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(275, 260);
            label7.Name = "label7";
            label7.Size = new Size(37, 15);
            label7.TabIndex = 2;
            label7.Text = "Limit:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(275, 289);
            label8.Name = "label8";
            label8.Size = new Size(35, 15);
            label8.TabIndex = 2;
            label8.Text = "Úrok:";
            // 
            // statusStripLabel
            // 
            statusStripLabel.Location = new Point(0, 465);
            statusStripLabel.Name = "statusStripLabel";
            statusStripLabel.Size = new Size(1189, 22);
            statusStripLabel.TabIndex = 3;
            statusStripLabel.Text = "statusStripLabel";
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(59, 40);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(205, 23);
            comboBox1.TabIndex = 2;
            comboBox1.Text = "Vybrat";
            // 
            // numericUpDown4
            // 
            numericUpDown4.Location = new Point(353, 40);
            numericUpDown4.Name = "numericUpDown4";
            numericUpDown4.Size = new Size(195, 23);
            numericUpDown4.TabIndex = 8;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(305, 44);
            label9.Name = "label9";
            label9.Size = new Size(45, 15);
            label9.TabIndex = 7;
            label9.Text = "Částka:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(554, 44);
            label10.Name = "label10";
            label10.Size = new Size(20, 15);
            label10.TabIndex = 6;
            label10.Text = "Kč";
            // 
            // button1
            // 
            button1.Location = new Point(388, 109);
            button1.Name = "button1";
            button1.Size = new Size(169, 30);
            button1.TabIndex = 9;
            button1.Text = "Provést";
            button1.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1189, 487);
            Controls.Add(statusStripLabel);
            Controls.Add(groupBoxTransakce);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Banka";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            groupBoxTransakce.ResumeLayout(false);
            groupBoxTransakce.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown2).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown3).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown4).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private GroupBox groupBoxTransakce;
        private GroupBox groupBox4;
        private NumericUpDown numericUpDown1;
        private TextBox textBoxMajitelVesmiru;
        private TextBox textBoxCisloUctu;
        private Label label3;
        private Label label2;
        private Label label1;
        private Label labelKodBanky;
        private RadioButton radioButtonUcetKontokorentni;
        private RadioButton radioButtonUcetSporici;
        private RadioButton radioButtonUcetBezny;
        private Label label4;
        private NumericUpDown numericUpDown3;
        private NumericUpDown numericUpDown2;
        private Label label6;
        private Label label5;
        private Label label8;
        private Label label7;
        private Button button1;
        private NumericUpDown numericUpDown4;
        private Label label9;
        private Label label10;
        private ComboBox comboBox1;
        private StatusStrip statusStripLabel;
    }
}
