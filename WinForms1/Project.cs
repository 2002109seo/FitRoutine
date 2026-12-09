using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace WinForms1 {
    public partial class Project : Form {
        public Project() {
            InitializeComponent();
        }


        private void Project_Load(object sender, EventArgs e) {
            string currentDate = DateTime.Now.ToString("📅 yyyy년 MM월 dd일");
            label2.Text = currentDate;
            DayOfWeek today = DateTime.Now.DayOfWeek;

            switch (DateTime.Now.DayOfWeek) {
                case DayOfWeek.Monday: {
                        label4.Text = "가슴운동";
                        break;
                    }
                case DayOfWeek.Tuesday: {
                        label4.Text = "등운동";
                        break;
                    }
                case DayOfWeek.Wednesday: {
                        label4.Text = "어깨운동";
                        break;
                    }
                case DayOfWeek.Thursday: {
                        label4.Text = "하체운동";
                        break;
                    }
                case DayOfWeek.Friday: {
                        label4.Text = "팔운동";
                        break;
                    }
                case DayOfWeek.Saturday: {
                        label4.Text = "휴식";
                        break;
                    }
                case DayOfWeek.Sunday: {
                        label4.Text = "휴식";
                        break;
                    }
            }
        }
        private int ramainingSecond = 0;
        private void btn_30s_Click(object sender, EventArgs e) {
            ramainingSecond = 30;
            lb_timer.Text = "00:30";

            timer1.Interval = 1000;
            timer1.Start();

        }

        private void timer1_Tick(object sender, EventArgs e) {
            if (ramainingSecond > 0) {
                ramainingSecond--;

                TimeSpan time = TimeSpan.FromSeconds(ramainingSecond);
                lb_timer.Text = time.ToString(@"mm\:ss");
            } else {
                timer1.Stop();
                MessageBox.Show("!휴식시간 종료!");
            }
        }

        private void btn_60s_Click(object sender, EventArgs e) {
            ramainingSecond = 60;
            lb_timer.Text = "01:00";

            timer1.Interval = 1000;
            timer1.Start();
        }

        private void btn_90s_Click(object sender, EventArgs e) {
            ramainingSecond = 90;
            lb_timer.Text = "01:30";

            timer1.Interval = 1000;
            timer1.Start();
        }

        private void btn_LoadRecentRoutine_Click_1(object sender, EventArgs e) {
            LoadRecords load = new LoadRecords();
            load.ShowDialog();

            load.Dispose();
        }

        private void btnMakeRoutine_Click(object sender, EventArgs e) {
            Routine rte = new Routine();
            rte.ShowDialog();

            rte.Dispose();
        }

        private void btnPlay_Click(object sender, EventArgs e) {
            axWindowsMediaPlayer1.URL = "ENG Lyrics).mp4";
            axWindowsMediaPlayer1.Ctlcontrols.play();
        }

        private void btnStop_Click(object sender, EventArgs e) {
            axWindowsMediaPlayer1.Ctlcontrols.stop();
        }
  
        private void btn_Guide_Click(object sender, EventArgs e) {
            string YoutubeURL = "https://www.youtube.com/watch?v=Jd6VXpOd5rQ";
           
            Process.Start(new ProcessStartInfo { FileName = YoutubeURL, UseShellExecute = true });

        }
    }
}

