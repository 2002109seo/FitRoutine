namespace WinForms1 {
    partial class LoadRecords {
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
            openFileDialog1 = new OpenFileDialog();
            label1 = new Label();
            textBox1 = new TextBox();
            btn_Open = new Button();
            SuspendLayout();
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Noto Sans KR Medium", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            label1.ForeColor = Color.White;
            label1.Location = new Point(12, 25);
            label1.Name = "label1";
            label1.Size = new Size(126, 21);
            label1.TabIndex = 0;
            label1.Text = "⚡ 최근 운동 기록";
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.FromArgb(30, 30, 30);
            textBox1.BorderStyle = BorderStyle.FixedSingle;
            textBox1.Font = new Font("Noto Sans KR", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            textBox1.ForeColor = Color.White;
            textBox1.Location = new Point(12, 63);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.ScrollBars = ScrollBars.Vertical;
            textBox1.Size = new Size(430, 386);
            textBox1.TabIndex = 1;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // btn_Open
            // 
            btn_Open.BackColor = Color.Transparent;
            btn_Open.FlatAppearance.BorderColor = Color.FromArgb(0, 0, 0, 0);
            btn_Open.FlatStyle = FlatStyle.Flat;
            btn_Open.Font = new Font("Noto Sans KR Medium", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            btn_Open.ForeColor = Color.White;
            btn_Open.Location = new Point(312, 19);
            btn_Open.Name = "btn_Open";
            btn_Open.Size = new Size(130, 34);
            btn_Open.TabIndex = 2;
            btn_Open.Text = "[📁파일 불러오기]";
            btn_Open.UseVisualStyleBackColor = false;
            btn_Open.Click += btn_Open_Click;
            // 
            // LoadRecords
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(454, 461);
            Controls.Add(btn_Open);
            Controls.Add(textBox1);
            Controls.Add(label1);
            DoubleBuffered = true;
            Name = "LoadRecords";
            Text = "LoadRecords";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private OpenFileDialog openFileDialog1;
        private Label label1;
        private TextBox textBox1;
        private Button btn_Open;
    }
}