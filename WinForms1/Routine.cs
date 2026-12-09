using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using System.Windows.Forms;

namespace WinForms1 {

    public partial class Routine : Form {
        public Routine() {
            InitializeComponent();
        }



        private void AddExerciseToNextLabel(string exerciseName) {
            Label[] labels = { label1, label2, label3, label4, label5, label6 };

            foreach (Label lbl in labels) {
                if (string.IsNullOrEmpty(lbl.Text) || lbl.Text == "Label" || lbl.Text == "-") {

                    lbl.Text = exerciseName;
                    return;
                } else if (lbl.Text == exerciseName) {
                    MessageBox.Show("이미 등록된 운동이 존재합니다.");
                    return;
                }
            }
            MessageBox.Show("더 이상 추가할 수 없습니다.");
        }


        private void 벤치프레스ToolStripMenuItem_Click(object sender, EventArgs e) {
            AddExerciseToNextLabel("벤치프레스");
        }

        private void 덤벨플라이ToolStripMenuItem_Click(object sender, EventArgs e) {
            AddExerciseToNextLabel("덤벨플라이");
        }

        private void 랫풀다운ToolStripMenuItem_Click(object sender, EventArgs e) {
            AddExerciseToNextLabel("랫풀다운");
        }

        private void 바벨로우ToolStripMenuItem_Click(object sender, EventArgs e) {
            AddExerciseToNextLabel("바벨로우");
        }

        private void 바벨스쿼트ToolStripMenuItem_Click(object sender, EventArgs e) {
            AddExerciseToNextLabel("바벨스쿼트");
        }

        private void 레그프레스ToolStripMenuItem_Click(object sender, EventArgs e) {
            AddExerciseToNextLabel("레그프레스");
        }
        Stopwatch sw = new Stopwatch();
        private void btn_ExercisStart_Click(object sender, EventArgs e) {
            MessageBox.Show("시작하였습니다.");
            sw.Start();
            timer1.Interval = 1000;
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e) {
            lb_Time.Text = sw.Elapsed.ToString(@"hh\:mm\:ss");
        }

        private void btn_ExercisStop_Click(object sender, EventArgs e) {
            sw.Stop();
            MessageBox.Show("일시정지 되었습니다.");
        }

        public int totalVolume = 0, totalReps = 0, totalSets = 0, volumePer = 0;

        private void btn_ExercisExit_Click(object sender, EventArgs e) {
            sw.Stop();
            string elapsedTime = sw.Elapsed.ToString(@"hh\:mm\:ss");

            TextBox[] textBoxes = { textBox1, textBox2, textBox3, textBox4, textBox5, textBox6 };
            TextBox[] textBoxes2 = { textBox9, textBox7, textBox8, textBox10, textBox11, textBox12 };
            TextBox[] textBoxes3 = { textBox15, textBox13, textBox14, textBox16, textBox17, textBox18 };

            for (int i = 0; i < textBoxes.Length; i++) {
                int w = int.TryParse(textBoxes[i].Text, out int wVal) ? wVal : 0;
                int r = int.TryParse(textBoxes2[i].Text, out int rVal) ? rVal : 0;
                int s = int.TryParse(textBoxes3[i].Text, out int sVal) ? sVal : 0;

                totalVolume += (w * r * s);
                totalReps += (r * s);
                totalSets += s;
            }
            volumePer = totalVolume / totalReps;
            Exit ex = new Exit(elapsedTime, totalVolume, volumePer, totalSets);
            ex.ShowDialog(this);
            ex.Dispose();
            Close();

        }

        private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e) {

        }

        private void Routine_Load(object sender, EventArgs e) {
            string currentDate = DateTime.Now.ToString("🏋️ 오늘 목표:");
            label25.Text = currentDate;
            DayOfWeek today = DateTime.Now.DayOfWeek;

            switch (DateTime.Now.DayOfWeek) {
                case DayOfWeek.Monday: {
                        label26.Text = "가슴운동";
                        break;
                    }
                case DayOfWeek.Tuesday: {
                        label26.Text = "등운동";
                        break;
                    }
                case DayOfWeek.Wednesday: {
                        label26.Text = "어깨운동";
                        break;
                    }
                case DayOfWeek.Thursday: {
                        label26.Text = "하체운동";
                        break;
                    }
                case DayOfWeek.Friday: {
                        label26.Text = "팔운동";
                        break;
                    }
                case DayOfWeek.Saturday: {
                        label26.Text = "휴식";
                        break;
                    }
                case DayOfWeek.Sunday: {
                        label26.Text = "휴식";
                        break;
                    }
            }
        }

    }
}


