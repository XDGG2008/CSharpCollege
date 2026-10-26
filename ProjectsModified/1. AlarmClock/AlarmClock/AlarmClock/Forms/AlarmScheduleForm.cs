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
    public partial class AlarmScheduleForm : Form
    {
        internal AlarmClockState ClockState { get; set; }

        private ListBox _listBox;
        private TextBox _timeBox;
        private TextBox _messageBox;
        private CheckBox _soundCheck;

        public AlarmScheduleForm()
        {
            InitializeComponentManual();
        }

        private void InitializeComponentManual()
        {
            this.Text = "Расписание будильников";
            this.Size = new Size(420, 420);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;

            var label = new Label { Text = "Список будильников:", Location = new Point(15, 15), AutoSize = true };
            this.Controls.Add(label);

            _listBox = new ListBox
            {
                Location = new Point(15, 40),
                Size = new Size(370, 150)
            };
            this.Controls.Add(_listBox);

            var timeLabel = new Label { Text = "Время (ЧЧ:ММ):", Location = new Point(15, 205), AutoSize = true };
            this.Controls.Add(timeLabel);

            _timeBox = new TextBox { Location = new Point(140, 202), Size = new Size(80, 25), Text = "07:00" };
            this.Controls.Add(_timeBox);

            var msgLabel = new Label { Text = "Сообщение:", Location = new Point(15, 240), AutoSize = true };
            this.Controls.Add(msgLabel);

            _messageBox = new TextBox { Location = new Point(140, 237), Size = new Size(245, 25), Text = "Пора вставать!" };
            this.Controls.Add(_messageBox);

            _soundCheck = new CheckBox { Text = "Звук включён", Location = new Point(15, 275), AutoSize = true, Checked = true };
            this.Controls.Add(_soundCheck);

            var addBtn = new Button { Text = "Добавить", Location = new Point(15, 310), Size = new Size(100, 30) };
            addBtn.Click += AddBtn_Click;
            this.Controls.Add(addBtn);

            var removeBtn = new Button { Text = "Удалить", Location = new Point(125, 310), Size = new Size(100, 30) };
            removeBtn.Click += (s, e) =>
            {
                if (_listBox.SelectedIndex >= 0 && _listBox.SelectedIndex < ClockState.Alarms.Count)
                {
                    ClockState.Alarms.RemoveAt(_listBox.SelectedIndex);
                    RefreshList();
                }
            };
            this.Controls.Add(removeBtn);

            var okBtn = new Button { Text = "OK", Location = new Point(250, 310), Size = new Size(80, 30), DialogResult = DialogResult.OK };
            this.Controls.Add(okBtn);

            var cancelBtn = new Button { Text = "Отмена", Location = new Point(340, 310), Size = new Size(80, 30), DialogResult = DialogResult.Cancel };
            this.Controls.Add(cancelBtn);

            this.AcceptButton = okBtn;
            this.CancelButton = cancelBtn;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (ClockState != null)
            {
                _soundCheck.Checked = ClockState.IsSoundActive;
                RefreshList();
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (DialogResult == DialogResult.OK && ClockState != null)
            {
                ClockState.IsSoundActive = _soundCheck.Checked;
            }
            base.OnFormClosing(e);
        }

        private void AddBtn_Click(object sender, EventArgs e)
        {
            if (!TimeSpan.TryParse(_timeBox.Text, out var ts))
            {
                MessageBox.Show("Неверный формат времени. Используйте ЧЧ:ММ", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var alarmTime = DateTime.Today + ts;
            if (alarmTime <= DateTime.Now)
            {
                alarmTime = alarmTime.AddDays(1);
            }

            ClockState.Alarms.Add(new AlarmItem
            {
                AlarmTime = alarmTime,
                AlarmMessage = _messageBox.Text,
                IsActive = true
            });

            RefreshList();
        }

        private void RefreshList()
        {
            _listBox.Items.Clear();
            foreach (var a in ClockState.Alarms)
            {
                var status = a.IsActive ? "✓" : "✗";
                _listBox.Items.Add($"{status} {a.AlarmTime.ToShortTimeString()} — {a.AlarmMessage}");
            }
        }
    }
}
