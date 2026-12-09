using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinForms1 {
    public partial class LoadRecords : Form {
        public LoadRecords() {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e) {

        }

        private void btn_Open_Click(object sender, EventArgs e) {
            if (openFileDialog1.ShowDialog() == DialogResult.OK) {
                string filePath = openFileDialog1.FileName;
                string str = File.ReadAllText(filePath);
                string formattedstr = str.Replace("-", Environment.NewLine + "-").Trim();
                textBox1.Text = formattedstr;
            
            }   
        }
    }
}
