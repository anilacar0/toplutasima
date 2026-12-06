namespace toplutasima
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
            listBox3 = new ListBox();
            button1 = new Button();
            comboBox2 = new ComboBox();
            textBox1 = new TextBox();
            label3 = new Label();
            label2 = new Label();
            comboBox1 = new ComboBox();
            label1 = new Label();
            groupBox2 = new GroupBox();
            button2 = new Button();
            textBox2 = new TextBox();
            listBox1 = new ListBox();
            label5 = new Label();
            comboBox3 = new ComboBox();
            label4 = new Label();
            groupBox3 = new GroupBox();
            listBox2 = new ListBox();
            button4 = new Button();
            button3 = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.BackColor = SystemColors.AppWorkspace;
            groupBox1.Controls.Add(listBox3);
            groupBox1.Controls.Add(button1);
            groupBox1.Controls.Add(comboBox2);
            groupBox1.Controls.Add(textBox1);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(comboBox1);
            groupBox1.Controls.Add(label1);
            groupBox1.ForeColor = Color.ForestGreen;
            groupBox1.Location = new Point(31, 35);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(404, 361);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Araç Tanımlama";
            // 
            // listBox3
            // 
            listBox3.FormattingEnabled = true;
            listBox3.Location = new Point(6, 221);
            listBox3.Name = "listBox3";
            listBox3.Size = new Size(392, 124);
            listBox3.TabIndex = 10;
            // 
            // button1
            // 
            button1.Location = new Point(232, 185);
            button1.Name = "button1";
            button1.Size = new Size(100, 29);
            button1.TabIndex = 6;
            button1.Text = "Araç Kaydet";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Items.AddRange(new object[] { "" });
            comboBox2.Location = new Point(157, 83);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(175, 28);
            comboBox2.TabIndex = 5;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(157, 132);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(175, 27);
            textBox1.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(54, 35);
            label3.Name = "label3";
            label3.Size = new Size(83, 20);
            label3.TabIndex = 3;
            label3.Text = "Araç Türü : ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(60, 135);
            label2.Name = "label2";
            label2.Size = new Size(77, 20);
            label2.TabIndex = 2;
            label2.Text = "Kapasite : ";
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Seçiniz", "Metro", "Otobüs" });
            comboBox1.Location = new Point(157, 35);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(175, 28);
            comboBox1.TabIndex = 1;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(30, 83);
            label1.Name = "label1";
            label1.Size = new Size(107, 20);
            label1.TabIndex = 0;
            label1.Text = "Güzergah No : ";
            // 
            // groupBox2
            // 
            groupBox2.BackColor = SystemColors.AppWorkspace;
            groupBox2.Controls.Add(button2);
            groupBox2.Controls.Add(textBox2);
            groupBox2.Controls.Add(listBox1);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(comboBox3);
            groupBox2.Controls.Add(label4);
            groupBox2.ForeColor = Color.DarkSlateGray;
            groupBox2.Location = new Point(466, 35);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(404, 361);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Yolcu Alımı";
            // 
            // button2
            // 
            button2.Location = new Point(243, 126);
            button2.Name = "button2";
            button2.Size = new Size(94, 29);
            button2.TabIndex = 9;
            button2.Text = "Yolcu Al";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(162, 76);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(175, 27);
            textBox2.TabIndex = 8;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(6, 161);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(392, 184);
            listBox1.TabIndex = 0;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(0, 79);
            label5.Name = "label5";
            label5.Size = new Size(156, 20);
            label5.TabIndex = 7;
            label5.Text = "Alınacak Yolcu Sayısı : ";
            // 
            // comboBox3
            // 
            comboBox3.FormattingEnabled = true;
            comboBox3.Items.AddRange(new object[] { "Araç türüne göre seçiniz" });
            comboBox3.Location = new Point(162, 29);
            comboBox3.Name = "comboBox3";
            comboBox3.Size = new Size(175, 28);
            comboBox3.TabIndex = 8;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(49, 32);
            label4.Name = "label4";
            label4.Size = new Size(107, 20);
            label4.TabIndex = 7;
            label4.Text = "Güzergah No : ";
            // 
            // groupBox3
            // 
            groupBox3.BackColor = SystemColors.AppWorkspace;
            groupBox3.Controls.Add(listBox2);
            groupBox3.Controls.Add(button4);
            groupBox3.Controls.Add(button3);
            groupBox3.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 162);
            groupBox3.ForeColor = SystemColors.HotTrack;
            groupBox3.Location = new Point(31, 402);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(839, 262);
            groupBox3.TabIndex = 10;
            groupBox3.TabStop = false;
            groupBox3.Text = "Bilgi Ekranı";
            // 
            // listBox2
            // 
            listBox2.FormattingEnabled = true;
            listBox2.Location = new Point(6, 41);
            listBox2.Name = "listBox2";
            listBox2.Size = new Size(585, 204);
            listBox2.TabIndex = 10;
            // 
            // button4
            // 
            button4.Location = new Point(597, 84);
            button4.Name = "button4";
            button4.Size = new Size(207, 37);
            button4.TabIndex = 2;
            button4.Text = "Bakiye Metro Bilgileri";
            button4.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.Location = new Point(597, 41);
            button3.Name = "button3";
            button3.Size = new Size(207, 37);
            button3.TabIndex = 1;
            button3.Text = "Taşıyıcı Otobüs Bilgileri";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1130, 676);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private ComboBox comboBox2;
        private TextBox textBox1;
        private Label label3;
        private Label label2;
        private ComboBox comboBox1;
        private Label label1;
        private GroupBox groupBox2;
        private Button button1;
        private TextBox textBox2;
        private Label label5;
        private ComboBox comboBox3;
        private Label label4;
        private Button button2;
        private GroupBox groupBox3;
        private Button button4;
        private Button button3;
        private ListBox listBox1;
        private ListBox listBox2;
        private ListBox listBox3;
    }
}
