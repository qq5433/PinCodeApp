using System;
using System.Windows.Forms;

namespace PinCodeApp
{
    public partial class MainForm : Form
    {
        private string secretPin = "1234";
        private string currentPin = "";
        private Label[] pinLabels;
        private Button[] numberButtons;
        private Button btnEnter;
        private Button btnClearAll;
        private Button btnClearLast;

        public MainForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Ввод пин-кода";
            this.Size = new System.Drawing.Size(400, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            pinLabels = new Label[4];
            for (int i = 0; i < 4; i++)
            {
                pinLabels[i] = new Label();
                pinLabels[i].Size = new System.Drawing.Size(50, 50);
                pinLabels[i].Location = new System.Drawing.Point(60 + i * 70, 50);
                pinLabels[i].BorderStyle = BorderStyle.FixedSingle;
                pinLabels[i].Font = new System.Drawing.Font("Arial", 20, System.Drawing.FontStyle.Bold);
                pinLabels[i].TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
                pinLabels[i].Text = "";
                pinLabels[i].BackColor = System.Drawing.Color.White;
                this.Controls.Add(pinLabels[i]);
            }

            UpdateHighlight();

            int[] numbers1 = { 1, 2, 3, 4 };
            for (int i = 0; i < 4; i++)
            {
                Button btn = new Button();
                btn.Text = numbers1[i].ToString();
                btn.Size = new System.Drawing.Size(50, 50);
                btn.Location = new System.Drawing.Point(60 + i * 70, 140);
                btn.Font = new System.Drawing.Font("Arial", 14, System.Drawing.FontStyle.Bold);
                btn.Click += NumberButton_Click;
                this.Controls.Add(btn);
            }

            int[] numbers2 = { 5, 6, 7, 8 };
            for (int i = 0; i < 4; i++)
            {
                Button btn = new Button();
                btn.Text = numbers2[i].ToString();
                btn.Size = new System.Drawing.Size(50, 50);
                btn.Location = new System.Drawing.Point(60 + i * 70, 210);
                btn.Font = new System.Drawing.Font("Arial", 14, System.Drawing.FontStyle.Bold);
                btn.Click += NumberButton_Click;
                this.Controls.Add(btn);
            }

            Button btnX = new Button();
            btnX.Text = "X";
            btnX.Size = new System.Drawing.Size(50, 50);
            btnX.Location = new System.Drawing.Point(60, 280);
            btnX.Font = new System.Drawing.Font("Arial", 14, System.Drawing.FontStyle.Bold);
            btnX.BackColor = System.Drawing.Color.LightCoral;
            btnX.Click += BtnClearAll_Click;
            this.Controls.Add(btnX);

            Button btn9 = new Button();
            btn9.Text = "9";
            btn9.Size = new System.Drawing.Size(50, 50);
            btn9.Location = new System.Drawing.Point(130, 280);
            btn9.Font = new System.Drawing.Font("Arial", 14, System.Drawing.FontStyle.Bold);
            btn9.Click += NumberButton_Click;
            this.Controls.Add(btn9);

            Button btn0 = new Button();
            btn0.Text = "0";
            btn0.Size = new System.Drawing.Size(50, 50);
            btn0.Location = new System.Drawing.Point(200, 280);
            btn0.Font = new System.Drawing.Font("Arial", 14, System.Drawing.FontStyle.Bold);
            btn0.Click += NumberButton_Click;
            this.Controls.Add(btn0);

            Button btnClearLast = new Button();
            btnClearLast.Text = "<";
            btnClearLast.Size = new System.Drawing.Size(50, 50);
            btnClearLast.Location = new System.Drawing.Point(270, 280);
            btnClearLast.Font = new System.Drawing.Font("Arial", 14, System.Drawing.FontStyle.Bold);
            btnClearLast.BackColor = System.Drawing.Color.LightYellow;
            btnClearLast.Click += BtnClearLast_Click;
            this.Controls.Add(btnClearLast);

            Button btnEnter = new Button();
            btnEnter.Text = "В В О Д";
            btnEnter.Size = new System.Drawing.Size(260, 50);
            btnEnter.Location = new System.Drawing.Point(60, 360);
            btnEnter.Font = new System.Drawing.Font("Arial", 14, System.Drawing.FontStyle.Bold);
            btnEnter.BackColor = System.Drawing.Color.LightGreen;
            btnEnter.Click += BtnEnter_Click;
            this.Controls.Add(btnEnter);
        }

        private void NumberButton_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (currentPin.Length < 4)
            {
                currentPin += btn.Text;
                pinLabels[currentPin.Length - 1].Text = btn.Text;
                UpdateHighlight();
            }
        }

        private void BtnClearLast_Click(object sender, EventArgs e)
        {
            if (currentPin.Length > 0)
            {
                pinLabels[currentPin.Length - 1].Text = "";
                currentPin = currentPin.Substring(0, currentPin.Length - 1);
                UpdateHighlight();
            }
        }

        private void BtnClearAll_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < 4; i++)
            {
                pinLabels[i].Text = "";
            }
            currentPin = "";
            UpdateHighlight();
        }

        private void BtnEnter_Click(object sender, EventArgs e)
        {
            if (currentPin.Length < 4)
            {
                MessageBox.Show("Введите все 4 цифры пин-кода.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (currentPin == secretPin)
            {
                MessageBox.Show("Доступ разрешён.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                BtnClearAll_Click(null, null);
            }
            else
            {
                MessageBox.Show("В доступе отказано.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);

                BtnClearAll_Click(null, null);
            }
        }

        private void UpdateHighlight()
        {
            for (int i = 0; i < 4; i++)
            {
                if (i == currentPin.Length)
                {
                    pinLabels[i].BackColor = System.Drawing.Color.LightBlue;
                }
                else
                {
                    pinLabels[i].BackColor = System.Drawing.Color.White;
                }
            }
        }
    }
}