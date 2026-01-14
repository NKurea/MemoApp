using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace MemoApp
{
    public partial class Form2 : Form
    {
        public string ReceiveTitle = "";

        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            // もし受け取ったタイトルが空でなければ（＝編集モードなら）
            if (ReceiveTitle != "")
            {
                // タイトルを表示
                textBoxTitle.Text = ReceiveTitle;

                // ファイルの中身を読み込んで表示
                string folderPath = Application.StartupPath + "\\Memos";
                string filePath = folderPath + "\\" + ReceiveTitle + ".txt";

                if (File.Exists(filePath))
                {
                    textBoxBody.Text = File.ReadAllText(filePath);
                }
            }
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (textBoxTitle.Text == "")
            {
                MessageBox.Show("タイトルを入力してください");
                return;
            }

            string folderPath = Application.StartupPath + "\\Memos";

            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            string filePath = folderPath + "\\" + textBoxTitle.Text + ".txt";

            File.WriteAllText(filePath, textBoxBody.Text);

            MessageBox.Show("保存しました！");
            this.Close();
        }

        private void textBoxTitle_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
