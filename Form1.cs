using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Будильник
{
    public partial class AlarmForm : Form
        
    {



        DateTime alarmTime;
        SoundPlayer player;
        bool alarmEnabled = false;
        public AlarmForm()
        {
            InitializeComponent();
            player = new SoundPlayer("alarm.wav");
            timer1.Interval = 1000;
            timer1.Start();
           
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            alarmTime = DateTime.Today.Add(dateTimePicker1.Value.TimeOfDay);

            if (alarmTime < DateTime.Now)
                alarmTime = alarmTime.AddDays(1);
            alarmEnabled = true;
            lblStatus.Text = $"Будильник на {alarmTime:HH:mm}";
            
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            player.Stop();           // зупиняємо звук
            lblStatus.Text = "Будильник зупинено 🛑";
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lblCurrentTime.Text = DateTime.Now.ToString("HH:mm:ss");
            lblDate.Text = DateTime.Now.ToString("dd.MM.yyyy");

            if (alarmEnabled && DateTime.Now >= alarmTime)
            {
                alarmEnabled = false;
                lblStatus.Text = "🔔 ПРОКИДАЙСЯ!!!";
                player.PlayLooping();
            }

        }

        private void dateTimePicker_ValueChanged(object sender, EventArgs e)
        {
            // Показуємо користувачу, який час обрано
            lblStatus.Text = "Обраний час: " + dateTimePicker1.Value.ToString("HH:mm");
        }

        private void IbICurrentTime_Click(object sender, EventArgs e)
        {

        }
    }
}
