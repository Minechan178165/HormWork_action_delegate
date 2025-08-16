using System;
using System.Windows.Forms;

namespace HormWork_action_delegate
{
    public partial class Form1 : Form
    {
        // Action デリゲートの定義
        private Action updateLabelAction;

        public Form1()
        {
            InitializeComponent();

            // フォームのロードイベントを登録
            this.Load += Form1_Load;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Action にラベル更新処理を代入
            updateLabelAction = () =>
            {
                label1.Text = "ラベルが更新されました！";
            };
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Action を呼び出してラベル更新
            updateLabelAction?.Invoke();
        }
    }
}