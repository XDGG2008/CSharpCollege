using Drawing.Services;
using Drawing.ViewServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Drawing
{
    public partial class DrawingForm : Form
    {
        private PictureBuilder _builder = new PictureBuilder();
        private Button _prevButton;
        private Button _nextButton;
        private Label _titleLabel;

        public DrawingForm()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            this.Text = "Рисование — Домик";

            // Кнопки навигации
            _prevButton = new Button
            {
                Text = "◄ Предыдущий",
                Size = new Size(140, 35),
                Location = new Point(20, 10),
                Font = new Font("Segoe UI", 10F)
            };
            _prevButton.Click += (s, e) =>
            {
                _builder.CurrentPictureIndex = (_builder.CurrentPictureIndex - 1 + _builder.PictureCount) % _builder.PictureCount;
                UpdateTitle();
                Refresh();
            };
            this.Controls.Add(_prevButton);

            _nextButton = new Button
            {
                Text = "Следующий ►",
                Size = new Size(140, 35),
                Location = new Point(170, 10),
                Font = new Font("Segoe UI", 10F)
            };
            _nextButton.Click += (s, e) =>
            {
                _builder.CurrentPictureIndex = (_builder.CurrentPictureIndex + 1) % _builder.PictureCount;
                UpdateTitle();
                Refresh();
            };
            this.Controls.Add(_nextButton);

            _titleLabel = new Label
            {
                AutoSize = true,
                Location = new Point(330, 15),
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                Text = "Домик (1/5)"
            };
            this.Controls.Add(_titleLabel);
        }

        private void UpdateTitle()
        {
            string[] names = { "Домик", "Машина", "Бабочка", "Забор", "Дерево" };
            int idx = _builder.CurrentPictureIndex;
            _titleLabel.Text = $"{names[idx]} ({idx + 1}/5)";
            this.Text = "Рисование — " + names[idx];
        }

        private void DrawingForm_Paint(object sender, PaintEventArgs e)
        {
            // Оставляем место сверху под кнопки
            var drawArea = new Rectangle(0, 55, ClientSize.Width, ClientSize.Height - 55);
            e.Graphics.Clear(Color.White);

            var painter = new Painter();
            // Передаём builder в painter
            painter.Paint(drawArea, e.Graphics, _builder);
        }

        private void DrawingForm_Resize(object sender, EventArgs e)
        {
            // Кнопки остаются на месте
            if (_nextButton != null)
            {
                _nextButton.Location = new Point(Math.Max(170, ClientSize.Width - 160), 10);
            }
            Refresh();
        }
    }
}
