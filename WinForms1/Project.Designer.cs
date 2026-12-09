namespace WinForms1
{
    partial class Project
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
        private void InitializeComponent() {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Project));
            btn_30s = new Button();
            btn_60s = new Button();
            btn_90s = new Button();
            label1 = new Label();
            btnMakeRoutine = new Button();
            btn_LoadRecentRoutine = new Button();
            label2 = new Label();
            label4 = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            lb_timer = new Label();
            btnPlay = new Button();
            axWindowsMediaPlayer1 = new AxWMPLib.AxWindowsMediaPlayer();
            btnStop = new Button();
            label3 = new Label();
            btn_Guide = new Button();
            panel1 = new Panel();
            label5 = new Label();
            panel2 = new Panel();
            ((System.ComponentModel.ISupportInitialize)axWindowsMediaPlayer1).BeginInit();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // btn_30s
            // 
            btn_30s.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btn_30s.BackColor = Color.Transparent;
            btn_30s.FlatAppearance.BorderColor = Color.FromArgb(0, 0, 0, 0);
            btn_30s.FlatStyle = FlatStyle.Flat;
            btn_30s.Font = new Font("Noto Sans KR Medium", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            btn_30s.ForeColor = Color.FromArgb(255, 224, 192);
            btn_30s.Location = new Point(253, 3);
            btn_30s.Name = "btn_30s";
            btn_30s.Size = new Size(75, 34);
            btn_30s.TabIndex = 3;
            btn_30s.Text = "30초";
            btn_30s.UseVisualStyleBackColor = false;
            btn_30s.Click += btn_30s_Click;
            // 
            // btn_60s
            // 
            btn_60s.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btn_60s.BackColor = Color.Transparent;
            btn_60s.FlatAppearance.BorderColor = Color.FromArgb(0, 0, 0, 0);
            btn_60s.FlatStyle = FlatStyle.Flat;
            btn_60s.Font = new Font("Noto Sans KR Medium", 9F, FontStyle.Bold, GraphicsUnit.Point);
            btn_60s.ForeColor = Color.FromArgb(255, 224, 192);
            btn_60s.Location = new Point(349, 3);
            btn_60s.Name = "btn_60s";
            btn_60s.Size = new Size(75, 34);
            btn_60s.TabIndex = 3;
            btn_60s.Text = "60초";
            btn_60s.UseVisualStyleBackColor = false;
            btn_60s.Click += btn_60s_Click;
            // 
            // btn_90s
            // 
            btn_90s.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btn_90s.BackColor = Color.Transparent;
            btn_90s.FlatAppearance.BorderColor = Color.FromArgb(0, 0, 0, 0);
            btn_90s.FlatStyle = FlatStyle.Flat;
            btn_90s.Font = new Font("Noto Sans KR Medium", 9F, FontStyle.Bold, GraphicsUnit.Point);
            btn_90s.ForeColor = Color.FromArgb(255, 224, 192);
            btn_90s.Location = new Point(445, 3);
            btn_90s.Name = "btn_90s";
            btn_90s.Size = new Size(75, 34);
            btn_90s.TabIndex = 3;
            btn_90s.Text = "90초";
            btn_90s.UseVisualStyleBackColor = false;
            btn_90s.Click += btn_90s_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Noto Sans KR", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label1.ForeColor = Color.FromArgb(255, 224, 192);
            label1.Location = new Point(3, 9);
            label1.Name = "label1";
            label1.Size = new Size(153, 24);
            label1.TabIndex = 4;
            label1.Text = "⏱️ 빠른 휴식 타이머:";
            // 
            // btnMakeRoutine
            // 
            btnMakeRoutine.BackColor = Color.Gray;
            btnMakeRoutine.Font = new Font("Noto Sans KR Medium", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnMakeRoutine.ForeColor = Color.FromArgb(255, 224, 192);
            btnMakeRoutine.Location = new Point(162, 351);
            btnMakeRoutine.Name = "btnMakeRoutine";
            btnMakeRoutine.Size = new Size(208, 52);
            btnMakeRoutine.TabIndex = 1;
            btnMakeRoutine.Text = "+ 커스텀 운동 시작";
            btnMakeRoutine.UseVisualStyleBackColor = false;
            btnMakeRoutine.Click += btnMakeRoutine_Click;
            // 
            // btn_LoadRecentRoutine
            // 
            btn_LoadRecentRoutine.BackColor = Color.Gray;
            btn_LoadRecentRoutine.Font = new Font("Noto Sans KR Medium", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btn_LoadRecentRoutine.ForeColor = Color.FromArgb(255, 224, 192);
            btn_LoadRecentRoutine.Location = new Point(162, 409);
            btn_LoadRecentRoutine.Name = "btn_LoadRecentRoutine";
            btn_LoadRecentRoutine.Size = new Size(208, 52);
            btn_LoadRecentRoutine.TabIndex = 1;
            btn_LoadRecentRoutine.Text = "⚡ 최근 기록 불러오기";
            btn_LoadRecentRoutine.UseVisualStyleBackColor = false;
            btn_LoadRecentRoutine.Click += btn_LoadRecentRoutine_Click_1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Noto Sans KR Medium", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            label2.ForeColor = Color.FromArgb(255, 224, 192);
            label2.Location = new Point(12, 199);
            label2.Name = "label2";
            label2.Size = new Size(0, 19);
            label2.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Noto Sans KR Medium", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            label4.ForeColor = Color.FromArgb(255, 224, 192);
            label4.Location = new Point(12, 218);
            label4.Name = "label4";
            label4.Size = new Size(0, 19);
            label4.TabIndex = 5;
            // 
            // timer1
            // 
            timer1.Tick += timer1_Tick;
            // 
            // lb_timer
            // 
            lb_timer.AutoSize = true;
            lb_timer.BackColor = Color.Transparent;
            lb_timer.Font = new Font("Noto Sans KR", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            lb_timer.ForeColor = Color.FromArgb(255, 224, 192);
            lb_timer.Location = new Point(162, 11);
            lb_timer.Name = "lb_timer";
            lb_timer.Size = new Size(0, 21);
            lb_timer.TabIndex = 5;
            // 
            // btnPlay
            // 
            btnPlay.BackColor = Color.Transparent;
            btnPlay.FlatAppearance.BorderColor = Color.FromArgb(0, 0, 0, 0);
            btnPlay.FlatStyle = FlatStyle.Flat;
            btnPlay.Font = new Font("Noto Sans KR", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            btnPlay.ForeColor = Color.FromArgb(255, 224, 192);
            btnPlay.Location = new Point(316, 12);
            btnPlay.Name = "btnPlay";
            btnPlay.Size = new Size(45, 30);
            btnPlay.TabIndex = 7;
            btnPlay.Text = "▶";
            btnPlay.UseVisualStyleBackColor = false;
            btnPlay.Click += btnPlay_Click;
            // 
            // axWindowsMediaPlayer1
            // 
            axWindowsMediaPlayer1.Enabled = true;
            axWindowsMediaPlayer1.Location = new Point(0, 559);
            axWindowsMediaPlayer1.Name = "axWindowsMediaPlayer1";
            axWindowsMediaPlayer1.OcxState = (AxHost.State)resources.GetObject("axWindowsMediaPlayer1.OcxState");
            axWindowsMediaPlayer1.Size = new Size(10, 10);
            axWindowsMediaPlayer1.TabIndex = 6;
            // 
            // btnStop
            // 
            btnStop.BackColor = Color.Transparent;
            btnStop.FlatAppearance.BorderColor = Color.FromArgb(0, 0, 0, 0);
            btnStop.FlatStyle = FlatStyle.Flat;
            btnStop.Font = new Font("Noto Sans KR", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            btnStop.ForeColor = Color.FromArgb(255, 224, 192);
            btnStop.Location = new Point(367, 11);
            btnStop.Name = "btnStop";
            btnStop.Size = new Size(45, 35);
            btnStop.TabIndex = 8;
            btnStop.Text = "⏹";
            btnStop.UseVisualStyleBackColor = false;
            btnStop.Click += btnStop_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Noto Sans KR", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label3.ForeColor = Color.FromArgb(255, 224, 192);
            label3.Location = new Point(232, 14);
            label3.Name = "label3";
            label3.Size = new Size(78, 24);
            label3.TabIndex = 4;
            label3.Text = "🎵 BGM:";
            // 
            // btn_Guide
            // 
            btn_Guide.BackColor = Color.Transparent;
            btn_Guide.FlatAppearance.BorderColor = Color.FromArgb(0, 0, 0, 0);
            btn_Guide.FlatStyle = FlatStyle.Flat;
            btn_Guide.Font = new Font("Noto Sans KR", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            btn_Guide.ForeColor = Color.FromArgb(255, 224, 192);
            btn_Guide.Location = new Point(416, 14);
            btn_Guide.Name = "btn_Guide";
            btn_Guide.Size = new Size(109, 27);
            btn_Guide.TabIndex = 9;
            btn_Guide.Text = "🎥운동 가이드";
            btn_Guide.UseVisualStyleBackColor = false;
            btn_Guide.Click += btn_Guide_Click;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top;
            panel1.BackColor = Color.Transparent;
            panel1.Controls.Add(label5);
            panel1.Controls.Add(btn_Guide);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(btnStop);
            panel1.Controls.Add(btnPlay);
            panel1.Font = new Font("Noto Sans KR Medium", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            panel1.Location = new Point(0, -5);
            panel1.Name = "panel1";
            panel1.Size = new Size(525, 46);
            panel1.TabIndex = 10;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Noto Sans KR", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label5.ForeColor = Color.FromArgb(255, 224, 192);
            label5.Location = new Point(12, 14);
            label5.Name = "label5";
            label5.Size = new Size(132, 24);
            label5.TabIndex = 4;
            label5.Text = "🏋️ FITROUTINE";
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.Bottom;
            panel2.BackColor = Color.Transparent;
            panel2.Controls.Add(label1);
            panel2.Controls.Add(lb_timer);
            panel2.Controls.Add(btn_30s);
            panel2.Controls.Add(btn_60s);
            panel2.Controls.Add(btn_90s);
            panel2.Font = new Font("Noto Sans KR Medium", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            panel2.Location = new Point(0, 523);
            panel2.Name = "panel2";
            panel2.Size = new Size(525, 46);
            panel2.TabIndex = 11;
            // 
            // Project
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Menu;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(525, 571);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(axWindowsMediaPlayer1);
            Controls.Add(label4);
            Controls.Add(label2);
            Controls.Add(btn_LoadRecentRoutine);
            Controls.Add(btnMakeRoutine);
            DoubleBuffered = true;
            Name = "Project";
            Text = "Project";
            Load += Project_Load;
            ((System.ComponentModel.ISupportInitialize)axWindowsMediaPlayer1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private ToolStripMenuItem ToolStripMakeRoutine;
        private Button btn_30s;
        private Button btn_60s;
        private Button btn_90s;
        private Label label1;
        private Button btnMakeRoutine;
        private Button btn_LoadRecentRoutine;
        private Label label2;
        private Label label4;
        private System.Windows.Forms.Timer timer1;
        private Label lb_timer;
        private Button btnPlay;
        private AxWMPLib.AxWindowsMediaPlayer axWindowsMediaPlayer1;
        private Button btnStop;
        private Label label3;
        private Button btn_Guide;
        private Panel panel1;
        private Label label5;
        private Panel panel2;
    }
}