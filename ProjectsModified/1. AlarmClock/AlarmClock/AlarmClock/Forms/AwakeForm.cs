using AlarmClock.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AlarmClock.Forms
{
    public partial class AwakeForm : Form
    {
        private const string ImageFolderName = "Images";

        private string[] _imageFileNames;

        private int _imageIndex;

        internal AlarmClockState ClockState { get; set; }

        internal AlarmItem CurrentAlarm { get; set; }

        public AwakeForm()
        {
            InitializeComponent();
        }

        private void AwakeForm_Load(object sender, EventArgs e)
        {
            if (CurrentAlarm != null)
            {
                AlarmMessageLabel.Text = CurrentAlarm.AlarmMessage;
            }
            else if (ClockState != null)
            {
                AlarmMessageLabel.Text = "Будильник!";
            }
            InitializeImages();
        }

        private void InitializeImages()
        {
            try
            {
                if (Directory.Exists(ImageFolderName))
                {
                    _imageFileNames = Directory.EnumerateFiles(ImageFolderName).ToArray();
                    if (_imageFileNames.Length > 0)
                    {
                        _imageIndex = 0;
                        AwakePictureBox.Load(_imageFileNames[_imageIndex]);
                    }
                }
            }
            catch { }
        }

        private void AwakeTimer_Tick(object sender, EventArgs e)
        {
            if (_imageFileNames == null || _imageFileNames.Length == 0) return;

            _imageIndex++;
            if (_imageIndex >= _imageFileNames.Length)
            {
                _imageIndex = 0;
            }

            try
            {
                AwakePictureBox.Load(_imageFileNames[_imageIndex]);
            }
            catch { }
        }
    }
}
