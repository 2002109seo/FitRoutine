namespace WinForms1 {
    partial class Exit {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Exit));
            btn_And = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            groupBox1 = new GroupBox();
            groupBox2 = new GroupBox();
            label5 = new Label();
            groupBox3 = new GroupBox();
            label6 = new Label();
            groupBox4 = new GroupBox();
            label7 = new Label();
            groupBox5 = new GroupBox();
            label8 = new Label();
            saveFileDialog1 = new SaveFileDialog();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox4.SuspendLayout();
            groupBox5.SuspendLayout();
            SuspendLayout();
            // 
            // btn_And
            // 
            btn_And.BackColor = Color.Gray;
            btn_And.Font = new Font("Noto Sans KR Medium", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            btn_And.ForeColor = Color.FromArgb(255, 224, 192);
            btn_And.Location = new Point(95, 407);
            btn_And.Name = "btn_And";
            btn_And.Size = new Size(219, 48);
            btn_And.TabIndex = 0;
            btn_And.Text = "💾 기록 저장 및 메인으로 이동";
            btn_And.UseVisualStyleBackColor = false;
            btn_And.Click += btn_And_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.ControlLightLight;
            label1.Font = new Font("Noto Sans KR Medium", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(0, 21);
            label1.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Noto Sans KR Medium", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            label2.Location = new Point(6, 12);
            label2.Name = "label2";
            label2.Size = new Size(269, 21);
            label2.TabIndex = 1;
            label2.Text = "🎉 TODAY'S WORKOUT COMPLETED!";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Noto Sans KR Medium", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            label3.ForeColor = Color.FromArgb(255, 224, 192);
            label3.Location = new Point(9, 42);
            label3.Name = "label3";
            label3.Size = new Size(0, 21);
            label3.TabIndex = 1;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Noto Sans KR Medium", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            label4.Location = new Point(170, 42);
            label4.Name = "label4";
            label4.Size = new Size(0, 21);
            label4.TabIndex = 1;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.Transparent;
            groupBox1.BackgroundImageLayout = ImageLayout.Stretch;
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.ForeColor = Color.FromArgb(255, 224, 192);
            groupBox1.Location = new Point(3, -3);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(399, 81);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.UseCompatibleTextRendering = true;
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.Transparent;
            groupBox2.Controls.Add(label5);
            groupBox2.Font = new Font("Noto Sans KR Medium", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            groupBox2.ForeColor = Color.FromArgb(255, 224, 192);
            groupBox2.Location = new Point(26, 120);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(156, 90);
            groupBox2.TabIndex = 3;
            groupBox2.TabStop = false;
            groupBox2.Text = "⏱️ 총 운동 시간";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(6, 22);
            label5.Name = "label5";
            label5.Size = new Size(0, 19);
            label5.TabIndex = 0;
            // 
            // groupBox3
            // 
            groupBox3.BackColor = Color.Transparent;
            groupBox3.Controls.Add(label6);
            groupBox3.Font = new Font("Noto Sans KR Medium", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            groupBox3.ForeColor = Color.FromArgb(255, 224, 192);
            groupBox3.Location = new Point(218, 120);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(156, 90);
            groupBox3.TabIndex = 3;
            groupBox3.TabStop = false;
            groupBox3.Text = "🏋️ 총 운동 볼륨";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(14, 22);
            label6.Name = "label6";
            label6.Size = new Size(0, 19);
            label6.TabIndex = 0;
            // 
            // groupBox4
            // 
            groupBox4.BackColor = Color.Transparent;
            groupBox4.Controls.Add(label7);
            groupBox4.Font = new Font("Noto Sans KR Medium", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            groupBox4.ForeColor = Color.FromArgb(255, 224, 192);
            groupBox4.Location = new Point(218, 247);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(156, 90);
            groupBox4.TabIndex = 3;
            groupBox4.TabStop = false;
            groupBox4.Text = "✅ 총 완료 세트";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(14, 22);
            label7.Name = "label7";
            label7.Size = new Size(0, 19);
            label7.TabIndex = 0;
            // 
            // groupBox5
            // 
            groupBox5.BackColor = Color.Transparent;
            groupBox5.Controls.Add(label8);
            groupBox5.Font = new Font("Noto Sans KR Medium", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            groupBox5.ForeColor = Color.FromArgb(255, 224, 192);
            groupBox5.Location = new Point(26, 247);
            groupBox5.Name = "groupBox5";
            groupBox5.Size = new Size(156, 90);
            groupBox5.TabIndex = 3;
            groupBox5.TabStop = false;
            groupBox5.Text = "🔥 평균 세트당 볼륨";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(6, 22);
            label8.Name = "label8";
            label8.Size = new Size(0, 19);
            label8.TabIndex = 0;
            // 
            // Exit
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(404, 481);
            Controls.Add(groupBox5);
            Controls.Add(groupBox4);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(label1);
            Controls.Add(btn_And);
            DoubleBuffered = true;
            Name = "Exit";
            Text = "Exit";
            Load += Exit_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            groupBox5.ResumeLayout(false);
            groupBox5.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btn_And;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private GroupBox groupBox4;
        private GroupBox groupBox5;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private SaveFileDialog saveFileDialog1;
    }
}