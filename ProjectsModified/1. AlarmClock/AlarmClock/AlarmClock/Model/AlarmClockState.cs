using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlarmClock.Model
{
    /// Один будильник
    internal class AlarmItem
    {
        public DateTime AlarmTime { get; set; }
        public string AlarmMessage { get; set; } = "";
        public bool IsActive { get; set; } = true;
        public bool IsAwakeActivated { get; set; }
    }

    internal class AlarmClockState
    {
        /// Список будильников
        public List<AlarmItem> Alarms { get; set; } = new List<AlarmItem>();

        /// Срабатывание сопровождается звуковым сигналом
        public bool IsSoundActive { get; set; } = true;

        /// Путь к файлу звука (положи свой файл alarm.wav рядом с exe)
        public string SoundFilePath { get; set; } = "alarm.wav";

        /// Путь к фоновой картинке (положи свой файл background.jpg в папку Images)
        public string BackgroundImagePath { get; set; } = "Images\\background.jpg";
    }
}
