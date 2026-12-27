namespace App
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            comboBox1 = new ComboBox();
            comboBox2 = new ComboBox();
            comboBox3 = new ComboBox();
            label4 = new Label();
            label5 = new Label();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            label6 = new Label();
            foreDate = new Label();
            label8 = new Label();
            ATMName = new Label();
            label7 = new Label();
            cash = new Label();
            button1 = new Button();
            button2 = new Button();
            label9 = new Label();
            label10 = new Label();
            label11 = new Label();
            dbbutton = new Button();
            label12 = new Label();
            label13 = new Label();
            load = new Label();
            viewbutton = new Button();
            units = new Label();
            units2 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.ActiveCaption;
            label1.Font = new Font("SimSun-ExtB", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ActiveCaptionText;
            label1.Location = new Point(49, 419);
            label1.Name = "label1";
            label1.Size = new Size(151, 33);
            label1.TabIndex = 0;
            label1.Text = "ATM Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = SystemColors.ActiveCaption;
            label2.Font = new Font("SimSun-ExtB", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ActiveCaptionText;
            label2.Location = new Point(388, 419);
            label2.Name = "label2";
            label2.Size = new Size(100, 33);
            label2.TabIndex = 0;
            label2.Text = "Month";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = SystemColors.ActiveCaption;
            label3.Font = new Font("SimSun-ExtB", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ActiveCaptionText;
            label3.Location = new Point(733, 419);
            label3.Name = "label3";
            label3.Size = new Size(66, 33);
            label3.TabIndex = 0;
            label3.Text = "Day";
            // 
            // comboBox1
            // 
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.FormattingEnabled = true;
            comboBox1.IntegralHeight = false;
            comboBox1.Location = new Point(35, 462);
            comboBox1.MaxDropDownItems = 12;
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(182, 33);
            comboBox1.TabIndex = 1;
            // 
            // comboBox2
            // 
            comboBox2.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(353, 462);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(182, 33);
            comboBox2.TabIndex = 1;
            comboBox2.SelectedIndexChanged += comboBox2_SelectedIndexChanged;
            // 
            // comboBox3
            // 
            comboBox3.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox3.FormattingEnabled = true;
            comboBox3.IntegralHeight = false;
            comboBox3.Location = new Point(680, 462);
            comboBox3.MaxDropDownItems = 12;
            comboBox3.Name = "comboBox3";
            comboBox3.Size = new Size(182, 33);
            comboBox3.TabIndex = 1;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("SimSun-ExtB", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.Control;
            label4.Image = (Image)resources.GetObject("label4.Image");
            label4.Location = new Point(106, 65);
            label4.Name = "label4";
            label4.Size = new Size(644, 48);
            label4.TabIndex = 0;
            label4.Text = "ATM Cash Forecast for 1999";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("SimSun-ExtB", 12F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label5.ForeColor = SystemColors.Control;
            label5.Image = (Image)resources.GetObject("label5.Image");
            label5.Location = new Point(160, 142);
            label5.Name = "label5";
            label5.Size = new Size(535, 24);
            label5.TabIndex = 0;
            label5.Text = "Estimated from 1996–1998 data (NN5, UK ATMs)";
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.BackgroundImage = (Image)resources.GetObject("pictureBox1.BackgroundImage");
            pictureBox1.BackgroundImageLayout = ImageLayout.None;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(-172, 876);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(1109, 439);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.Transparent;
            pictureBox2.BackgroundImage = (Image)resources.GetObject("pictureBox2.BackgroundImage");
            pictureBox2.BackgroundImageLayout = ImageLayout.None;
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(-172, -10);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(1121, 439);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 2;
            pictureBox2.TabStop = false;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("SimSun-ExtB", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = SystemColors.Control;
            label6.Image = (Image)resources.GetObject("label6.Image");
            label6.Location = new Point(61, 937);
            label6.Name = "label6";
            label6.Size = new Size(463, 33);
            label6.TabIndex = 0;
            label6.Text = "Cash Forecast for This Date:";
            // 
            // foreDate
            // 
            foreDate.AutoSize = true;
            foreDate.BackColor = Color.Transparent;
            foreDate.Font = new Font("SimSun-ExtB", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            foreDate.ForeColor = SystemColors.Control;
            foreDate.Image = (Image)resources.GetObject("foreDate.Image");
            foreDate.Location = new Point(540, 937);
            foreDate.Name = "foreDate";
            foreDate.Size = new Size(0, 33);
            foreDate.TabIndex = 0;
            foreDate.TextChanged += label7_TextChanged;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.Transparent;
            label8.Font = new Font("SimSun-ExtB", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.ForeColor = SystemColors.Control;
            label8.Image = (Image)resources.GetObject("label8.Image");
            label8.Location = new Point(54, 1053);
            label8.Name = "label8";
            label8.Size = new Size(255, 33);
            label8.TabIndex = 0;
            label8.Text = "Chosen Machine:";
            // 
            // ATMName
            // 
            ATMName.AutoSize = true;
            ATMName.BackColor = Color.Transparent;
            ATMName.Font = new Font("SimSun-ExtB", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ATMName.ForeColor = SystemColors.Control;
            ATMName.Image = (Image)resources.GetObject("ATMName.Image");
            ATMName.Location = new Point(331, 1053);
            ATMName.Name = "ATMName";
            ATMName.Size = new Size(0, 33);
            ATMName.TabIndex = 0;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Transparent;
            label7.Font = new Font("SimSun-ExtB", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.ForeColor = SystemColors.Control;
            label7.Image = (Image)resources.GetObject("label7.Image");
            label7.Location = new Point(54, 1130);
            label7.Name = "label7";
            label7.Size = new Size(335, 33);
            label7.TabIndex = 0;
            label7.Text = "Expected Withdrawal:";
            // 
            // cash
            // 
            cash.AutoSize = true;
            cash.BackColor = Color.Transparent;
            cash.Font = new Font("SimSun-ExtB", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cash.ForeColor = SystemColors.Control;
            cash.Image = (Image)resources.GetObject("cash.Image");
            cash.Location = new Point(395, 1130);
            cash.Name = "cash";
            cash.Size = new Size(0, 33);
            cash.TabIndex = 0;
            // 
            // button1
            // 
            button1.Font = new Font("SimSun-ExtB", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(24, 836);
            button1.Name = "button1";
            button1.Size = new Size(413, 34);
            button1.TabIndex = 3;
            button1.Text = "Display Result";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Font = new Font("SimSun-ExtB", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.Location = new Point(443, 836);
            button2.Name = "button2";
            button2.Size = new Size(413, 34);
            button2.TabIndex = 3;
            button2.Text = "Clear Result";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.BackColor = Color.Transparent;
            label9.Font = new Font("SimSun-ExtB", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.ForeColor = SystemColors.Control;
            label9.Image = (Image)resources.GetObject("label9.Image");
            label9.Location = new Point(54, 970);
            label9.Name = "label9";
            label9.Size = new Size(207, 33);
            label9.TabIndex = 0;
            label9.Text = "(DD/MM/YYYY)";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.BackColor = Color.Transparent;
            label10.Font = new Font("SimSun-ExtB", 12F, FontStyle.Italic | FontStyle.Underline, GraphicsUnit.Point, 0);
            label10.ForeColor = Color.Maroon;
            label10.Image = (Image)resources.GetObject("label10.Image");
            label10.Location = new Point(89, 264);
            label10.Name = "label10";
            label10.Size = new Size(694, 24);
            label10.TabIndex = 0;
            label10.Text = "*Machine T47, T50 and T79 are not listed (duplicate data)";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.BackColor = Color.Transparent;
            label11.Font = new Font("SimSun-ExtB", 14F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label11.ForeColor = Color.Maroon;
            label11.Image = (Image)resources.GetObject("label11.Image");
            label11.Location = new Point(140, 315);
            label11.Name = "label11";
            label11.Size = new Size(558, 28);
            label11.TabIndex = 0;
            label11.Text = "*T47 = T1     T50 = T11      T79 = T111";
            // 
            // dbbutton
            // 
            dbbutton.Font = new Font("SimSun-ExtB", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dbbutton.Location = new Point(24, 796);
            dbbutton.Name = "dbbutton";
            dbbutton.Size = new Size(413, 34);
            dbbutton.TabIndex = 3;
            dbbutton.Text = "Save Result To Database";
            dbbutton.UseVisualStyleBackColor = true;
            dbbutton.Click += dbbutton_Click;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.BackColor = Color.Transparent;
            label12.Font = new Font("SimSun-ExtB", 11F, FontStyle.Italic | FontStyle.Underline, GraphicsUnit.Point, 0);
            label12.ForeColor = SystemColors.Control;
            label12.Image = (Image)resources.GetObject("label12.Image");
            label12.Location = new Point(49, 202);
            label12.Name = "label12";
            label12.Size = new Size(758, 22);
            label12.TabIndex = 0;
            label12.Text = "Units as provided by the NN5 dataset (currency and scale not stated)";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.BackColor = Color.Transparent;
            label13.Font = new Font("SimSun-ExtB", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label13.ForeColor = SystemColors.Control;
            label13.Image = (Image)resources.GetObject("label13.Image");
            label13.Location = new Point(54, 1186);
            label13.Name = "label13";
            label13.Size = new Size(399, 33);
            label13.TabIndex = 0;
            label13.Text = "Recommended Load (+%10):";
            // 
            // load
            // 
            load.AutoSize = true;
            load.BackColor = Color.Transparent;
            load.Font = new Font("SimSun-ExtB", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            load.ForeColor = SystemColors.Control;
            load.Image = (Image)resources.GetObject("load.Image");
            load.Location = new Point(459, 1186);
            load.Name = "load";
            load.Size = new Size(0, 33);
            load.TabIndex = 0;
            // 
            // viewbutton
            // 
            viewbutton.Font = new Font("SimSun-ExtB", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            viewbutton.Location = new Point(443, 796);
            viewbutton.Name = "viewbutton";
            viewbutton.Size = new Size(413, 34);
            viewbutton.TabIndex = 3;
            viewbutton.Text = "Display Saved Results";
            viewbutton.UseVisualStyleBackColor = true;
            viewbutton.Click += viewbutton_Click;
            // 
            // units
            // 
            units.AutoSize = true;
            units.BackColor = Color.Transparent;
            units.Font = new Font("SimSun-ExtB", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            units.ForeColor = SystemColors.Control;
            units.Image = (Image)resources.GetObject("units.Image");
            units.Location = new Point(514, 1130);
            units.Name = "units";
            units.Size = new Size(0, 33);
            units.TabIndex = 0;
            // 
            // units2
            // 
            units2.AutoSize = true;
            units2.BackColor = Color.Transparent;
            units2.Font = new Font("SimSun-ExtB", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            units2.ForeColor = SystemColors.Control;
            units2.Image = (Image)resources.GetObject("units2.Image");
            units2.Location = new Point(578, 1186);
            units2.Name = "units2";
            units2.Size = new Size(0, 33);
            units2.TabIndex = 0;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(878, 1310);
            Controls.Add(button2);
            Controls.Add(viewbutton);
            Controls.Add(dbbutton);
            Controls.Add(button1);
            Controls.Add(comboBox3);
            Controls.Add(comboBox2);
            Controls.Add(comboBox1);
            Controls.Add(label3);
            Controls.Add(label11);
            Controls.Add(label10);
            Controls.Add(label12);
            Controls.Add(label5);
            Controls.Add(label1);
            Controls.Add(label2);
            Controls.Add(foreDate);
            Controls.Add(ATMName);
            Controls.Add(label8);
            Controls.Add(load);
            Controls.Add(units2);
            Controls.Add(units);
            Controls.Add(cash);
            Controls.Add(label13);
            Controls.Add(label7);
            Controls.Add(label9);
            Controls.Add(label6);
            Controls.Add(label4);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MaximumSize = new Size(900, 1366);
            MinimumSize = new Size(900, 1366);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ATM Cash Planner";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private ComboBox comboBox1;
        private ComboBox comboBox2;
        private ComboBox comboBox3;
        private Label label4;
        private Label label5;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private Label label6;
        private Label foreDate;
        private Label label8;
        private Label ATMName;
        private Label label7;
        private Label cash;
        private Button button1;
        private Button button2;
        private Label label9;
        private Label label10;
        private Label label11;
        private Button dbbutton;
        private Label label12;
        private Label label13;
        private Label load;
        private Button viewbutton;
        private Label units;
        private Label units2;
    }
}
