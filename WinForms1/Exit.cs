using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinForms1 {
    public partial class Exit : Form {

        private string Time;
        private int volume;
        private int per;
        private int sets;

        public Exit() {
            InitializeComponent();
        }
        public Exit(string elapsedTime, int totalVolume, int volumePer, int totalSets) {
            InitializeComponent();

            Time = elapsedTime;
            volume = totalVolume;
            per = volumePer;
            sets = totalSets;

            // 전달받은 운동시간과 수치들을 화면의 라벨(Label)에 출력합니다.
            label5.Text = "총: " + elapsedTime;
            label6.Text = "총:" + totalVolume + "KG";
            label8.Text = "총:" + volumePer + "KG";
            label7.Text = "총:" + totalSets + " 세트";
        }
        public int sum;

        private void btn_And_Click(object sender, EventArgs e) {
            try{
                SaveFileDialog saveFileDialog = new SaveFileDialog();

                saveFileDialog.DefaultExt = "txt";
                saveFileDialog.AddExtension = true;
                saveFileDialog.FileName = "운동기록";

                saveFileDialog.Filter = "text file (*.txt) | *.txt| All file (*.*) | *.*";
                if (saveFileDialog.ShowDialog() == DialogResult.OK) {
                    string logDate = label3.Text;
                    string routine = label4.Text;
                    string recordData = $"{logDate}{routine} | 시간: {Time} | 총볼륨: {volume}KG | 세트당: {per}KG | 세트: {sets}\r\n";


                    File.AppendAllText(saveFileDialog.FileName, recordData, Encoding.UTF8);

                    MessageBox.Show("원하는 위치에 기록이 성공적으로 저장되었습니다!", "저장 완료", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex){
                MessageBox.Show("저장 중 오류가 발생했습니다: " + ex.Message, "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void Exit_Load(object sender, EventArgs e) {
            string currentDate = DateTime.Now.ToString("- yyyy년 MM월 dd일 -");
            label3.Text = currentDate;
            DayOfWeek today = DateTime.Now.DayOfWeek;

            switch (DateTime.Now.DayOfWeek) {
                case DayOfWeek.Monday: {
                        label4.Text = "오늘의 가슴운동 루틴";
                        break;
                    }
                case DayOfWeek.Tuesday: {
                        label4.Text = "오늘의 등운동 루틴";
                        break;
                    }
                case DayOfWeek.Wednesday: {
                        label4.Text = "오늘의 어깨운동 루틴";
                        break;
                    }
                case DayOfWeek.Thursday: {
                        label4.Text = "오늘의 하체운동 루틴";
                        break;
                    }
                case DayOfWeek.Friday: {
                        label4.Text = "오늘의 팔운동 루틴";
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

        }

    }


