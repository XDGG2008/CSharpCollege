using AlarmClock.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AlarmClock.Forms
{
    public partial class SettingsForm : Form
    {
        internal AlarmClockState ClockState { get; set; }
        internal AlarmItem CurrentAlarm { get; set; }


        public SettingsForm()
        {
            InitializeComponent();
        }

        private void SettingsForm_Load(object sender, EventArgs e)
        {
            IsSoundActiveCheckBox.Checked = ClockState.IsSoundActive;

            if (CurrentAlarm != null)
            {
                AlarmTimeTextBox.Text = CurrentAlarm.AlarmTime.ToShortTimeString();
                AlarmMessageTextBox.Text = CurrentAlarm.AlarmMessage;
                IsAlarmActiveCheckBox.Checked = CurrentAlarm.IsActive;
            }
            else
            {
                AlarmTimeTextBox.Text = DateTime.Now.AddHours(1).ToShortTimeString();
                AlarmMessageTextBox.Text = "";
                IsAlarmActiveCheckBox.Checked = true;
            }
        }


        private void OkButton_Click(object sender, EventArgs e)
        {
            if (!TimeSpan.TryParse(AlarmTimeTextBox.Text, out var alarmTime))
            {
                MessageBox.Show("Время задано неверно", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DateTime targetDateTime;
            if (alarmTime > DateTime.Now.TimeOfDay)
            {
                targetDateTime = DateTime.Today + alarmTime;
            }
            else
            {
                targetDateTime = DateTime.Today.AddDays(1) + alarmTime;
            }

            if (CurrentAlarm != null)
            {
                CurrentAlarm.AlarmTime = targetDateTime;
                CurrentAlarm.AlarmMessage = AlarmMessageTextBox.Text;
                CurrentAlarm.IsActive = IsAlarmActiveCheckBox.Checked;
            }
            else
            {
                var newAlarm = new AlarmItem
                {
                    AlarmTime = targetDateTime,
                    AlarmMessage = AlarmMessageTextBox.Text,
                    IsActive = IsAlarmActiveCheckBox.Checked
                };
                ClockState.Alarms.Add(newAlarm);
            }

            ClockState.IsSoundActive = IsSoundActiveCheckBox.Checked;

            DialogResult = DialogResult.OK;
        }

    }
}
