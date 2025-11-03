using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Homework
{
    public partial class Form1 : Form
    {
        private int timeLeft = 10;
        private int clickCount = 0;
        private bool gameRunning = false;
        public Form1()
        {
            InitializeComponent();
            UpdateLabels();
        }

        private void UpdateLabels()
        {
            labelTime.Text = $"Время: {timeLeft}";
            
            labelClicks.Text = $"Нажатий: {clickCount}";
        }

        private void buttonClick_Click(object sender, EventArgs e)
        {
            if (!gameRunning)
            {
                
                gameRunning = true;
                timer1.Start();
            }

            clickCount++;
            UpdateLabels();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timeLeft--;
            UpdateLabels();

            if (timeLeft <= 0)
            {
                timer1.Stop();
                buttonClick.Enabled = false;
                MessageBox.Show($"Игра окончена! Ваш результат: {clickCount} кликов");
            }
        }

        private void buttonRestart_Click(object sender, EventArgs e)
        {
            timeLeft = 10;
            clickCount = 0;
            gameRunning = false;
            buttonClick.Enabled = true;
            UpdateLabels();
        }
    }
}
