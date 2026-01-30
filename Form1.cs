using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab3
{
    public partial class Form1 : Form
    {
        private TextBox txtX, txtY;
        private Label lblResult;

        public Form1()
        {
            SetupForm();
        }

        private void SetupForm()
        {
            this.Text = "Калькулятор формулы №18";
            this.Size = new Size(400, 300);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Формула
            Label lblFormula = new Label();
            lblFormula.Text = "Формула: 2 * (5 * x + 6 * y) / 5";
            lblFormula.Location = new Point(50, 30);
            lblFormula.Size = new Size(300, 30);
            lblFormula.Font = new Font("Arial", 12, FontStyle.Bold);
            lblFormula.ForeColor = Color.Blue;

            // Поле X
            Label lblX = new Label();
            lblX.Text = "X =";
            lblX.Location = new Point(50, 80);
            lblX.Size = new Size(50, 25);

            txtX = new TextBox();
            txtX.Location = new Point(100, 80);
            txtX.Size = new Size(100, 25);
            txtX.Text = "0";

            // Поле Y
            Label lblY = new Label();
            lblY.Text = "Y =";
            lblY.Location = new Point(50, 120);
            lblY.Size = new Size(50, 25);

            txtY = new TextBox();
            txtY.Location = new Point(100, 120);
            txtY.Size = new Size(100, 25);
            txtY.Text = "0";

            // Кнопка
            Button btnCalc = new Button();
            btnCalc.Text = "=";
            btnCalc.Location = new Point(120, 160);
            btnCalc.Size = new Size(60, 40);
            btnCalc.Font = new Font("Arial", 14, FontStyle.Bold);
            btnCalc.BackColor = Color.LightBlue;
            btnCalc.Click += BtnCalc_Click;

            // Результат
            lblResult = new Label();
            lblResult.Text = "Результат: ";
            lblResult.Location = new Point(50, 220);
            lblResult.Size = new Size(300, 30);
            lblResult.Font = new Font("Arial", 12, FontStyle.Bold);
            lblResult.ForeColor = Color.DarkGreen;

            // Добавляем элементы
            this.Controls.AddRange(new Control[] {
                lblFormula, lblX, txtX, lblY, txtY, btnCalc, lblResult
            });
        }

        private void BtnCalc_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtX.Text, out double x) &&
                double.TryParse(txtY.Text, out double y))
            {
                double result = 2 * (5 * x + 6 * y) / 5;
                lblResult.Text = $"Результат: {result:F4}";
            }
            else
            {
                MessageBox.Show("Введите числа в оба поля");
            }
        }
    }
}

    
    
