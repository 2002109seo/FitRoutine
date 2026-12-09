namespace WinForms1
{
    partial class Routine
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Routine));
            splitContainer1 = new SplitContainer();
            label26 = new Label();
            label25 = new Label();
            menuStrip1 = new MenuStrip();
            종목선택ToolStripMenuItem = new ToolStripMenuItem();
            가슴ToolStripMenuItem = new ToolStripMenuItem();
            벤치프레스ToolStripMenuItem = new ToolStripMenuItem();
            덤벨플라이ToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator2 = new ToolStripSeparator();
            등ToolStripMenuItem = new ToolStripMenuItem();
            랫풀다운ToolStripMenuItem = new ToolStripMenuItem();
            바벨로우ToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            하체ToolStripMenuItem = new ToolStripMenuItem();
            바벨스쿼트ToolStripMenuItem = new ToolStripMenuItem();
            레그프레스ToolStripMenuItem = new ToolStripMenuItem();
            lb_Time = new Label();
            groupBox1 = new GroupBox();
            label24 = new Label();
            label6 = new Label();
            btn_ExercisExit = new Button();
            label18 = new Label();
            btn_ExercisStart = new Button();
            btn_ExercisStop = new Button();
            label12 = new Label();
            label5 = new Label();
            textBox6 = new TextBox();
            textBox18 = new TextBox();
            label23 = new Label();
            textBox12 = new TextBox();
            textBox3 = new TextBox();
            label17 = new Label();
            label4 = new Label();
            label11 = new Label();
            label3 = new Label();
            textBox5 = new TextBox();
            textBox11 = new TextBox();
            label22 = new Label();
            textBox17 = new TextBox();
            textBox2 = new TextBox();
            label16 = new Label();
            label2 = new Label();
            label10 = new Label();
            textBox7 = new TextBox();
            textBox4 = new TextBox();
            textBox10 = new TextBox();
            textBox8 = new TextBox();
            textBox16 = new TextBox();
            label1 = new Label();
            textBox1 = new TextBox();
            label21 = new Label();
            label7 = new Label();
            textBox14 = new TextBox();
            textBox13 = new TextBox();
            label15 = new Label();
            label13 = new Label();
            label9 = new Label();
            label19 = new Label();
            textBox15 = new TextBox();
            textBox9 = new TextBox();
            label8 = new Label();
            label14 = new Label();
            label20 = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            menuStrip1.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.BackColor = Color.Gray;
            splitContainer1.Panel1.Controls.Add(label26);
            splitContainer1.Panel1.Controls.Add(label25);
            splitContainer1.Panel1.Controls.Add(menuStrip1);
            splitContainer1.Panel1.Controls.Add(lb_Time);
            splitContainer1.Panel1.Paint += splitContainer1_Panel1_Paint;
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.BackgroundImage = (Image)resources.GetObject("splitContainer1.Panel2.BackgroundImage");
            splitContainer1.Panel2.BackgroundImageLayout = ImageLayout.Stretch;
            splitContainer1.Panel2.Controls.Add(groupBox1);
            splitContainer1.Size = new Size(610, 555);
            splitContainer1.SplitterDistance = 202;
            splitContainer1.TabIndex = 0;
            // 
            // label26
            // 
            label26.AutoSize = true;
            label26.BackColor = Color.Transparent;
            label26.Font = new Font("Noto Sans KR Medium", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            label26.ForeColor = Color.FromArgb(255, 224, 192);
            label26.Location = new Point(92, 31);
            label26.Name = "label26";
            label26.Size = new Size(0, 19);
            label26.TabIndex = 2;
            // 
            // label25
            // 
            label25.AutoSize = true;
            label25.BackColor = Color.Transparent;
            label25.Font = new Font("Noto Sans KR Medium", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            label25.ForeColor = Color.FromArgb(255, 224, 192);
            label25.Location = new Point(12, 31);
            label25.Name = "label25";
            label25.Size = new Size(0, 19);
            label25.TabIndex = 2;
            // 
            // menuStrip1
            // 
            menuStrip1.Font = new Font("Noto Sans KR Medium", 9F, FontStyle.Bold, GraphicsUnit.Point);
            menuStrip1.Items.AddRange(new ToolStripItem[] { 종목선택ToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(202, 25);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // 종목선택ToolStripMenuItem
            // 
            종목선택ToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { 가슴ToolStripMenuItem, toolStripSeparator2, 등ToolStripMenuItem, toolStripSeparator1, 하체ToolStripMenuItem });
            종목선택ToolStripMenuItem.Name = "종목선택ToolStripMenuItem";
            종목선택ToolStripMenuItem.Size = new Size(84, 21);
            종목선택ToolStripMenuItem.Text = "📂종목 선택";
            // 
            // 가슴ToolStripMenuItem
            // 
            가슴ToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { 벤치프레스ToolStripMenuItem, 덤벨플라이ToolStripMenuItem });
            가슴ToolStripMenuItem.Name = "가슴ToolStripMenuItem";
            가슴ToolStripMenuItem.Size = new Size(180, 22);
            가슴ToolStripMenuItem.Text = "Push";
            // 
            // 벤치프레스ToolStripMenuItem
            // 
            벤치프레스ToolStripMenuItem.Name = "벤치프레스ToolStripMenuItem";
            벤치프레스ToolStripMenuItem.Size = new Size(131, 22);
            벤치프레스ToolStripMenuItem.Text = "벤치프레스";
            벤치프레스ToolStripMenuItem.Click += 벤치프레스ToolStripMenuItem_Click;
            // 
            // 덤벨플라이ToolStripMenuItem
            // 
            덤벨플라이ToolStripMenuItem.Name = "덤벨플라이ToolStripMenuItem";
            덤벨플라이ToolStripMenuItem.Size = new Size(131, 22);
            덤벨플라이ToolStripMenuItem.Text = "덤벨플라이";
            덤벨플라이ToolStripMenuItem.Click += 덤벨플라이ToolStripMenuItem_Click;
            // 
            // toolStripSeparator2
            // 
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new Size(177, 6);
            // 
            // 등ToolStripMenuItem
            // 
            등ToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { 랫풀다운ToolStripMenuItem, 바벨로우ToolStripMenuItem });
            등ToolStripMenuItem.Name = "등ToolStripMenuItem";
            등ToolStripMenuItem.Size = new Size(180, 22);
            등ToolStripMenuItem.Text = "Pull";
            // 
            // 랫풀다운ToolStripMenuItem
            // 
            랫풀다운ToolStripMenuItem.Name = "랫풀다운ToolStripMenuItem";
            랫풀다운ToolStripMenuItem.Size = new Size(120, 22);
            랫풀다운ToolStripMenuItem.Text = "랫풀다운";
            랫풀다운ToolStripMenuItem.Click += 랫풀다운ToolStripMenuItem_Click;
            // 
            // 바벨로우ToolStripMenuItem
            // 
            바벨로우ToolStripMenuItem.Name = "바벨로우ToolStripMenuItem";
            바벨로우ToolStripMenuItem.Size = new Size(120, 22);
            바벨로우ToolStripMenuItem.Text = "바벨로우";
            바벨로우ToolStripMenuItem.Click += 바벨로우ToolStripMenuItem_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(177, 6);
            // 
            // 하체ToolStripMenuItem
            // 
            하체ToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { 바벨스쿼트ToolStripMenuItem, 레그프레스ToolStripMenuItem });
            하체ToolStripMenuItem.Name = "하체ToolStripMenuItem";
            하체ToolStripMenuItem.Size = new Size(180, 22);
            하체ToolStripMenuItem.Text = "Leg";
            // 
            // 바벨스쿼트ToolStripMenuItem
            // 
            바벨스쿼트ToolStripMenuItem.Name = "바벨스쿼트ToolStripMenuItem";
            바벨스쿼트ToolStripMenuItem.Size = new Size(131, 22);
            바벨스쿼트ToolStripMenuItem.Text = "바벨스쿼트";
            바벨스쿼트ToolStripMenuItem.Click += 바벨스쿼트ToolStripMenuItem_Click;
            // 
            // 레그프레스ToolStripMenuItem
            // 
            레그프레스ToolStripMenuItem.Name = "레그프레스ToolStripMenuItem";
            레그프레스ToolStripMenuItem.Size = new Size(131, 22);
            레그프레스ToolStripMenuItem.Text = "레그프레스";
            레그프레스ToolStripMenuItem.Click += 레그프레스ToolStripMenuItem_Click;
            // 
            // lb_Time
            // 
            lb_Time.AutoSize = true;
            lb_Time.BackColor = Color.Transparent;
            lb_Time.Font = new Font("Noto Sans KR Medium", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            lb_Time.ForeColor = Color.FromArgb(255, 224, 192);
            lb_Time.Location = new Point(12, 57);
            lb_Time.Name = "lb_Time";
            lb_Time.Size = new Size(0, 21);
            lb_Time.TabIndex = 1;
            // 
            // groupBox1
            // 
            groupBox1.BackgroundImage = (Image)resources.GetObject("groupBox1.BackgroundImage");
            groupBox1.BackgroundImageLayout = ImageLayout.Stretch;
            groupBox1.Controls.Add(label24);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(btn_ExercisExit);
            groupBox1.Controls.Add(label18);
            groupBox1.Controls.Add(btn_ExercisStart);
            groupBox1.Controls.Add(btn_ExercisStop);
            groupBox1.Controls.Add(label12);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(textBox6);
            groupBox1.Controls.Add(textBox18);
            groupBox1.Controls.Add(label23);
            groupBox1.Controls.Add(textBox12);
            groupBox1.Controls.Add(textBox3);
            groupBox1.Controls.Add(label17);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label11);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(textBox5);
            groupBox1.Controls.Add(textBox11);
            groupBox1.Controls.Add(label22);
            groupBox1.Controls.Add(textBox17);
            groupBox1.Controls.Add(textBox2);
            groupBox1.Controls.Add(label16);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label10);
            groupBox1.Controls.Add(textBox7);
            groupBox1.Controls.Add(textBox4);
            groupBox1.Controls.Add(textBox10);
            groupBox1.Controls.Add(textBox8);
            groupBox1.Controls.Add(textBox16);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(textBox1);
            groupBox1.Controls.Add(label21);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(textBox14);
            groupBox1.Controls.Add(textBox13);
            groupBox1.Controls.Add(label15);
            groupBox1.Controls.Add(label13);
            groupBox1.Controls.Add(label9);
            groupBox1.Controls.Add(label19);
            groupBox1.Controls.Add(textBox15);
            groupBox1.Controls.Add(textBox9);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(label14);
            groupBox1.Controls.Add(label20);
            groupBox1.Font = new Font("Noto Sans KR Medium", 9F, FontStyle.Bold, GraphicsUnit.Point);
            groupBox1.ForeColor = Color.FromArgb(255, 224, 192);
            groupBox1.Location = new Point(-1, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(402, 625);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "My Routine";
            // 
            // label24
            // 
            label24.AutoSize = true;
            label24.BackColor = Color.Transparent;
            label24.Font = new Font("Noto Sans KR Medium", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            label24.ForeColor = Color.FromArgb(255, 224, 192);
            label24.Location = new Point(296, 383);
            label24.Name = "label24";
            label24.Size = new Size(33, 19);
            label24.TabIndex = 4;
            label24.Text = "세트";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Noto Sans KR", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            label6.Location = new Point(111, 359);
            label6.Name = "label6";
            label6.Size = new Size(0, 21);
            label6.TabIndex = 0;
            // 
            // btn_ExercisExit
            // 
            btn_ExercisExit.BackColor = Color.Gray;
            btn_ExercisExit.Font = new Font("Noto Sans KR Medium", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            btn_ExercisExit.ForeColor = Color.FromArgb(255, 224, 192);
            btn_ExercisExit.Location = new Point(291, 491);
            btn_ExercisExit.Name = "btn_ExercisExit";
            btn_ExercisExit.Size = new Size(85, 61);
            btn_ExercisExit.TabIndex = 0;
            btn_ExercisExit.Text = "⏹️ 종료";
            btn_ExercisExit.UseVisualStyleBackColor = false;
            btn_ExercisExit.Click += btn_ExercisExit_Click;
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.BackColor = Color.Transparent;
            label18.Font = new Font("Noto Sans KR Medium", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            label18.ForeColor = Color.FromArgb(255, 224, 192);
            label18.Location = new Point(230, 383);
            label18.Name = "label18";
            label18.Size = new Size(21, 19);
            label18.TabIndex = 4;
            label18.Text = "회";
            // 
            // btn_ExercisStart
            // 
            btn_ExercisStart.BackColor = Color.Gray;
            btn_ExercisStart.Font = new Font("Noto Sans KR Medium", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            btn_ExercisStart.ForeColor = Color.FromArgb(255, 224, 192);
            btn_ExercisStart.Location = new Point(59, 491);
            btn_ExercisStart.Name = "btn_ExercisStart";
            btn_ExercisStart.Size = new Size(85, 61);
            btn_ExercisStart.TabIndex = 0;
            btn_ExercisStart.Text = "▶ 시작";
            btn_ExercisStart.UseVisualStyleBackColor = false;
            btn_ExercisStart.Click += btn_ExercisStart_Click;
            // 
            // btn_ExercisStop
            // 
            btn_ExercisStop.BackColor = Color.Gray;
            btn_ExercisStop.Font = new Font("Noto Sans KR Medium", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            btn_ExercisStop.ForeColor = Color.FromArgb(255, 224, 192);
            btn_ExercisStop.Location = new Point(175, 491);
            btn_ExercisStop.Name = "btn_ExercisStop";
            btn_ExercisStop.Size = new Size(85, 61);
            btn_ExercisStop.TabIndex = 0;
            btn_ExercisStop.Text = "⏸️ 정지";
            btn_ExercisStop.UseVisualStyleBackColor = false;
            btn_ExercisStop.Click += btn_ExercisStop_Click;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.BackColor = Color.Transparent;
            label12.Font = new Font("Noto Sans KR Medium", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            label12.ForeColor = Color.FromArgb(255, 224, 192);
            label12.Location = new Point(150, 383);
            label12.Name = "label12";
            label12.Size = new Size(27, 19);
            label12.TabIndex = 4;
            label12.Text = "KG";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Noto Sans KR", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            label5.Location = new Point(111, 293);
            label5.Name = "label5";
            label5.Size = new Size(0, 21);
            label5.TabIndex = 0;
            // 
            // textBox6
            // 
            textBox6.BackColor = Color.Gray;
            textBox6.ForeColor = Color.FromArgb(255, 224, 192);
            textBox6.Location = new Point(111, 383);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(33, 25);
            textBox6.TabIndex = 3;
            // 
            // textBox18
            // 
            textBox18.BackColor = Color.Gray;
            textBox18.ForeColor = Color.FromArgb(255, 224, 192);
            textBox18.Location = new Point(257, 383);
            textBox18.Name = "textBox18";
            textBox18.Size = new Size(33, 25);
            textBox18.TabIndex = 3;
            // 
            // label23
            // 
            label23.AutoSize = true;
            label23.BackColor = Color.Transparent;
            label23.Font = new Font("Noto Sans KR Medium", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            label23.ForeColor = Color.FromArgb(255, 224, 192);
            label23.Location = new Point(296, 321);
            label23.Name = "label23";
            label23.Size = new Size(33, 19);
            label23.TabIndex = 4;
            label23.Text = "세트";
            // 
            // textBox12
            // 
            textBox12.BackColor = Color.Gray;
            textBox12.ForeColor = Color.FromArgb(255, 224, 192);
            textBox12.Location = new Point(191, 383);
            textBox12.Name = "textBox12";
            textBox12.Size = new Size(33, 25);
            textBox12.TabIndex = 3;
            // 
            // textBox3
            // 
            textBox3.BackColor = Color.Gray;
            textBox3.ForeColor = Color.FromArgb(255, 224, 192);
            textBox3.Location = new Point(111, 197);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(33, 25);
            textBox3.TabIndex = 3;
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.BackColor = Color.Transparent;
            label17.Font = new Font("Noto Sans KR Medium", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            label17.ForeColor = Color.FromArgb(255, 224, 192);
            label17.Location = new Point(230, 321);
            label17.Name = "label17";
            label17.Size = new Size(21, 19);
            label17.TabIndex = 4;
            label17.Text = "회";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Noto Sans KR", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            label4.Location = new Point(111, 230);
            label4.Name = "label4";
            label4.Size = new Size(0, 21);
            label4.TabIndex = 0;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.BackColor = Color.Transparent;
            label11.Font = new Font("Noto Sans KR Medium", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            label11.ForeColor = Color.FromArgb(255, 224, 192);
            label11.Location = new Point(150, 321);
            label11.Name = "label11";
            label11.Size = new Size(27, 19);
            label11.TabIndex = 4;
            label11.Text = "KG";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Noto Sans KR", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            label3.Location = new Point(111, 165);
            label3.Name = "label3";
            label3.Size = new Size(0, 21);
            label3.TabIndex = 0;
            // 
            // textBox5
            // 
            textBox5.BackColor = Color.Gray;
            textBox5.ForeColor = Color.FromArgb(255, 224, 192);
            textBox5.Location = new Point(111, 321);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(33, 25);
            textBox5.TabIndex = 3;
            // 
            // textBox11
            // 
            textBox11.BackColor = Color.Gray;
            textBox11.ForeColor = Color.FromArgb(255, 224, 192);
            textBox11.Location = new Point(191, 321);
            textBox11.Name = "textBox11";
            textBox11.Size = new Size(33, 25);
            textBox11.TabIndex = 3;
            // 
            // label22
            // 
            label22.AutoSize = true;
            label22.BackColor = Color.Transparent;
            label22.Font = new Font("Noto Sans KR Medium", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            label22.ForeColor = Color.FromArgb(255, 224, 192);
            label22.Location = new Point(296, 259);
            label22.Name = "label22";
            label22.Size = new Size(33, 19);
            label22.TabIndex = 4;
            label22.Text = "세트";
            // 
            // textBox17
            // 
            textBox17.BackColor = Color.Gray;
            textBox17.ForeColor = Color.FromArgb(255, 224, 192);
            textBox17.Location = new Point(257, 321);
            textBox17.Name = "textBox17";
            textBox17.Size = new Size(33, 25);
            textBox17.TabIndex = 3;
            // 
            // textBox2
            // 
            textBox2.BackColor = Color.Gray;
            textBox2.ForeColor = Color.FromArgb(255, 224, 192);
            textBox2.Location = new Point(111, 135);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(33, 25);
            textBox2.TabIndex = 3;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.BackColor = Color.Transparent;
            label16.Font = new Font("Noto Sans KR Medium", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            label16.ForeColor = Color.FromArgb(255, 224, 192);
            label16.Location = new Point(230, 259);
            label16.Name = "label16";
            label16.Size = new Size(21, 19);
            label16.TabIndex = 4;
            label16.Text = "회";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Noto Sans KR", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            label2.Location = new Point(111, 101);
            label2.Name = "label2";
            label2.Size = new Size(0, 21);
            label2.TabIndex = 0;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.BackColor = Color.Transparent;
            label10.Font = new Font("Noto Sans KR Medium", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            label10.ForeColor = Color.FromArgb(255, 224, 192);
            label10.Location = new Point(150, 259);
            label10.Name = "label10";
            label10.Size = new Size(27, 19);
            label10.TabIndex = 4;
            label10.Text = "KG";
            // 
            // textBox7
            // 
            textBox7.BackColor = Color.Gray;
            textBox7.ForeColor = Color.FromArgb(255, 224, 192);
            textBox7.Location = new Point(191, 135);
            textBox7.Name = "textBox7";
            textBox7.Size = new Size(33, 25);
            textBox7.TabIndex = 3;
            // 
            // textBox4
            // 
            textBox4.BackColor = Color.Gray;
            textBox4.ForeColor = Color.FromArgb(255, 224, 192);
            textBox4.Location = new Point(111, 259);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(33, 25);
            textBox4.TabIndex = 3;
            // 
            // textBox10
            // 
            textBox10.BackColor = Color.Gray;
            textBox10.ForeColor = Color.FromArgb(255, 224, 192);
            textBox10.Location = new Point(191, 259);
            textBox10.Name = "textBox10";
            textBox10.Size = new Size(33, 25);
            textBox10.TabIndex = 3;
            // 
            // textBox8
            // 
            textBox8.BackColor = Color.Gray;
            textBox8.ForeColor = Color.FromArgb(255, 224, 192);
            textBox8.Location = new Point(191, 197);
            textBox8.Name = "textBox8";
            textBox8.Size = new Size(33, 25);
            textBox8.TabIndex = 3;
            // 
            // textBox16
            // 
            textBox16.BackColor = Color.Gray;
            textBox16.ForeColor = Color.FromArgb(255, 224, 192);
            textBox16.Location = new Point(257, 259);
            textBox16.Name = "textBox16";
            textBox16.Size = new Size(33, 25);
            textBox16.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Noto Sans KR", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(111, 49);
            label1.Name = "label1";
            label1.Size = new Size(0, 21);
            label1.TabIndex = 0;
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.Gray;
            textBox1.ForeColor = Color.FromArgb(255, 224, 192);
            textBox1.Location = new Point(111, 73);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(33, 25);
            textBox1.TabIndex = 3;
            // 
            // label21
            // 
            label21.AutoSize = true;
            label21.BackColor = Color.Transparent;
            label21.Font = new Font("Noto Sans KR Medium", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            label21.ForeColor = Color.FromArgb(255, 224, 192);
            label21.Location = new Point(296, 197);
            label21.Name = "label21";
            label21.Size = new Size(33, 19);
            label21.TabIndex = 4;
            label21.Text = "세트";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Transparent;
            label7.Font = new Font("Noto Sans KR Medium", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            label7.ForeColor = Color.FromArgb(255, 224, 192);
            label7.Location = new Point(150, 73);
            label7.Name = "label7";
            label7.Size = new Size(27, 19);
            label7.TabIndex = 4;
            label7.Text = "KG";
            // 
            // textBox14
            // 
            textBox14.BackColor = Color.Gray;
            textBox14.ForeColor = Color.FromArgb(255, 224, 192);
            textBox14.Location = new Point(257, 197);
            textBox14.Name = "textBox14";
            textBox14.Size = new Size(33, 25);
            textBox14.TabIndex = 3;
            // 
            // textBox13
            // 
            textBox13.BackColor = Color.Gray;
            textBox13.ForeColor = Color.FromArgb(255, 224, 192);
            textBox13.Location = new Point(257, 135);
            textBox13.Name = "textBox13";
            textBox13.Size = new Size(33, 25);
            textBox13.TabIndex = 3;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.BackColor = Color.Transparent;
            label15.Font = new Font("Noto Sans KR Medium", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            label15.ForeColor = Color.FromArgb(255, 224, 192);
            label15.Location = new Point(230, 197);
            label15.Name = "label15";
            label15.Size = new Size(21, 19);
            label15.TabIndex = 4;
            label15.Text = "회";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.BackColor = Color.Transparent;
            label13.Font = new Font("Noto Sans KR Medium", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            label13.ForeColor = Color.FromArgb(255, 224, 192);
            label13.Location = new Point(230, 73);
            label13.Name = "label13";
            label13.Size = new Size(21, 19);
            label13.TabIndex = 4;
            label13.Text = "회";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.BackColor = Color.Transparent;
            label9.Font = new Font("Noto Sans KR Medium", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            label9.ForeColor = Color.FromArgb(255, 224, 192);
            label9.Location = new Point(150, 197);
            label9.Name = "label9";
            label9.Size = new Size(27, 19);
            label9.TabIndex = 4;
            label9.Text = "KG";
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.BackColor = Color.Transparent;
            label19.Font = new Font("Noto Sans KR Medium", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            label19.ForeColor = Color.FromArgb(255, 224, 192);
            label19.Location = new Point(296, 73);
            label19.Name = "label19";
            label19.Size = new Size(33, 19);
            label19.TabIndex = 4;
            label19.Text = "세트";
            // 
            // textBox15
            // 
            textBox15.BackColor = Color.Gray;
            textBox15.ForeColor = Color.FromArgb(255, 224, 192);
            textBox15.Location = new Point(257, 73);
            textBox15.Name = "textBox15";
            textBox15.Size = new Size(33, 25);
            textBox15.TabIndex = 3;
            // 
            // textBox9
            // 
            textBox9.BackColor = Color.Gray;
            textBox9.ForeColor = Color.FromArgb(255, 224, 192);
            textBox9.Location = new Point(191, 73);
            textBox9.Name = "textBox9";
            textBox9.Size = new Size(33, 25);
            textBox9.TabIndex = 3;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.Transparent;
            label8.Font = new Font("Noto Sans KR Medium", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            label8.ForeColor = Color.FromArgb(255, 224, 192);
            label8.Location = new Point(150, 135);
            label8.Name = "label8";
            label8.Size = new Size(27, 19);
            label8.TabIndex = 4;
            label8.Text = "KG";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.BackColor = Color.Transparent;
            label14.Font = new Font("Noto Sans KR Medium", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            label14.ForeColor = Color.FromArgb(255, 224, 192);
            label14.Location = new Point(230, 135);
            label14.Name = "label14";
            label14.Size = new Size(21, 19);
            label14.TabIndex = 4;
            label14.Text = "회";
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.BackColor = Color.Transparent;
            label20.Font = new Font("Noto Sans KR Medium", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            label20.ForeColor = Color.FromArgb(255, 224, 192);
            label20.Location = new Point(296, 135);
            label20.Name = "label20";
            label20.Size = new Size(33, 19);
            label20.TabIndex = 4;
            label20.Text = "세트";
            // 
            // timer1
            // 
            timer1.Tick += timer1_Tick;
            // 
            // Routine
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(610, 555);
            Controls.Add(splitContainer1);
            MainMenuStrip = menuStrip1;
            Name = "Routine";
            Text = "Routine";
            Load += Routine_Load;
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel1.PerformLayout();
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer splitContainer1;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem 종목선택ToolStripMenuItem;
        private ToolStripMenuItem 가슴ToolStripMenuItem;
        private ToolStripMenuItem 벤치프레스ToolStripMenuItem;
        private ToolStripMenuItem 덤벨플라이ToolStripMenuItem;
        private ToolStripMenuItem 등ToolStripMenuItem;
        private ToolStripMenuItem 랫풀다운ToolStripMenuItem;
        private ToolStripMenuItem 바벨로우ToolStripMenuItem;
        private ToolStripMenuItem 하체ToolStripMenuItem;
        private ToolStripMenuItem 바벨스쿼트ToolStripMenuItem;
        private ToolStripMenuItem 레그프레스ToolStripMenuItem;
        private Label lb_Time;
        private System.Windows.Forms.Timer timer1;
        private GroupBox groupBox1;
        private Label label24;
        private Label label18;
        private Label label12;
        private Label label23;
        private Label label17;
        private Label label11;
        private Label label22;
        private Label label16;
        private Label label10;
        private Label label21;
        private Label label15;
        private Label label9;
        private Label label20;
        private Label label14;
        private Label label8;
        private Label label19;
        private Label label13;
        private Label label7;
        private TextBox textBox18;
        private TextBox textBox12;
        private TextBox textBox6;
        private Label label6;
        private Button btn_ExercisExit;
        private Button btn_ExercisStart;
        private Button btn_ExercisStop;
        private Label label5;
        private Label label4;
        private TextBox textBox17;
        private TextBox textBox11;
        private TextBox textBox5;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox textBox16;
        private TextBox textBox10;
        private TextBox textBox4;
        private TextBox textBox15;
        private TextBox textBox14;
        private TextBox textBox9;
        private TextBox textBox8;
        private TextBox textBox13;
        private TextBox textBox1;
        private TextBox textBox7;
        private TextBox textBox3;
        private TextBox textBox2;
        private Label label25;
        private Label label26;
        private ToolStripSeparator toolStripSeparator2;
        private ToolStripSeparator toolStripSeparator1;
    }
}