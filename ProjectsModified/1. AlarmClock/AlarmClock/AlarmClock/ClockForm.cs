using AlarmClock.Forms;
using AlarmClock.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AlarmClock
{
    public partial class ClockForm : Form
    {
        private AlarmClockState _clockState = new AlarmClockState();
        private SoundPlayer _soundPlayer;

        public ClockForm()
        {
            InitializeComponent();
            TryLoadBackground();
            TryLoadSound();
        }

        private void TryLoadBackground()
        {
            // === КУДА КЛАСТЬ КАРТИНКУ ===
            // 1. Положи файл background.jpg в папку Images проекта
            // 2. Или рядом с .exe после сборки
            string[] candidates = {
                _clockState.BackgroundImagePath,
                Path.Combine(Application.StartupPath, "Images", "background.jpg"),
                Path.Combine(Application.StartupPath, "background.jpg"),
                Path.Combine(Application.StartupPath, "Images", "Image1.jpg") // fallback
            };

            foreach (var path in candidates)
            {
                if (File.Exists(path))
                {
                    try
                    {
                        this.BackgroundImage = Image.FromFile(path);
                        this.BackgroundImageLayout = ImageLayout.Stretch;
                        break;
                    }
                    catch { }
                }
            }
        }

        private void TryLoadSound()
        {
            // === КУДА КЛАСТЬ ЗВУК ===
            // Положи файл alarm.wav рядом с .exe (в bin\Debug\... или в корень проекта)
            string[] candidates = {
                _clockState.SoundFilePath,
                Path.Combine(Application.StartupPath, "alarm.wav"),
                Path.Combine(Application.StartupPath, "Muz.wav")
            };

            foreach (var path in candidates)
            {
                if (File.Exists(path))
                {
                    try
                    {
                        _soundPlayer = new SoundPlayer(path);
                        _soundPlayer.LoadAsync();
                        break;
                    }
                    catch { }
                }
            }
        }

        private void ClockTimer_Tick(object sender, EventArgs e)
        {
            DisplayLabel.Text = DateTime.Now.ToLongTimeString();

            // Проверяем все активные будильники
            foreach (var alarm in _clockState.Alarms.Where(a => a.IsActive && !a.IsAwakeActivated).ToList())
            {
                if (DateTime.Now.Minute == alarm.AlarmTime.Minute &&
                    DateTime.Now.Hour == alarm.AlarmTime.Hour)
                {
                    alarm.IsAwakeActivated = true;

                    var awakeForm = new AwakeForm { ClockState = _clockState, CurrentAlarm = alarm };
                    awakeForm.FormClosed += (s, args) =>
                    {
                        alarm.IsActive = false;
                        alarm.IsAwakeActivated = false;
                        UpdateView();
                    };

                    if (_clockState.IsSoundActive)
                    {
                        try
                        {
                            if (_soundPlayer != null)
                                _soundPlayer.PlayLooping();
                            else
                                SystemSounds.Beep.Play();
                        }
                        catch
                        {
                            SystemSounds.Beep.Play();
                        }
                    }

                    awakeForm.ShowDialog();

                    try { _soundPlayer?.Stop(); } catch { }
                }
            }
        }

        private void ExitButton_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void AboutButton_Click(object sender, EventArgs e)
        {
            var aboutForm = new AboutForm();
            aboutForm.ShowDialog();
        }

        private void SettingsButton_Click(object sender, EventArgs e)
        {
            // Открываем форму управления расписанием будильников
            var scheduleForm = new AlarmScheduleForm { ClockState = _clockState };
            if (scheduleForm.ShowDialog() == DialogResult.OK)
            {
                UpdateView();
            }
        }

        private void UpdateView()
        {
            var active = _clockState.Alarms.Where(a => a.IsActive).ToList();
            if (active.Any())
            {
                var times = string.Join(", ", active.Select(a => a.AlarmTime.ToShortTimeString()));
                Text = $"Будильник. Активно: {times}";
            }
            else
            {
                Text = "Будильник";
            }
        }
    }
}
