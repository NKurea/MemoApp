using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MemoApp;
using System.IO;

namespace WindowsFormsApp2
{
    public partial class Form1 : Form
    {
        string folderPath = Application.StartupPath + "\\Memos";
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Form2を開く
            Form2 f2 = new Form2 ();
            f2.ShowDialog();
            // 戻ってきたらリストを更新
            LoadMemoList();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadMemoList();
        }

        private void LoadMemoList()
        {
            listBox1.Items.Clear();
            if (!Directory.Exists(folderPath)) return;

            string[] files = Directory.GetFiles(folderPath, "*.txt");
            foreach (string file in files)
            {
                listBox1.Items.Add(Path.GetFileNameWithoutExtension(file));
            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // 何も選ばれていなければ何もしない
            if (listBox1.SelectedItem == null) return;

            // 選ばれた項目のタイトルを取得
            string selectedTitle = listBox1.SelectedItem.ToString();

            // Form2を作成
            Form2 f2 = new Form2();

            // ★重要：Form2にタイトルを渡す！
            f2.ReceiveTitle = selectedTitle;

            // Form2を開く
            f2.ShowDialog();

            // 戻ってきたらリストを更新
            LoadMemoList();
        }
    }
}
