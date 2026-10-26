using Drawing.Models;
using Drawing.ViewServices;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Drawing.Services
{
    internal class PictureBuilder
    {
        public int CurrentPictureIndex { get; set; } = 0;

        public int PictureCount => 5;

        public RectangleModel SourceBounds { get; } = new RectangleModel
        {
            X = -2,
            Y = -2,
            Width = 24,
            Height = 18,
        };

        public void DrawPicture(Painter painter)
        {
            switch (CurrentPictureIndex)
            {
                case 0: DrawHouse(painter); break;
                case 1: DrawCar(painter); break;
                case 2: DrawButterfly(painter); break;
                case 3: DrawFence(painter); break;
                case 4: DrawTree(painter); break;
                default: DrawHouse(painter); break;
            }
        }

        private void DrawHouse(Painter painter)
        {
            var pen = new Pen(Color.Black, 2);
            var wallBrush = Brushes.Peru;
            var roofBrush = Brushes.DarkRed;
            var windowBrush = Brushes.LightSkyBlue;
            var doorBrush = Brushes.SaddleBrown;

            // Walls
            var walls = new RectangleModel { X = 4, Y = 2, Width = 12, Height = 8 };
            painter.DrawRectangle(pen, wallBrush, walls);

            // Roof (triangle)
            var roofPoints = new[]
            {
                new PointModel { X = 3, Y = 10 },
                new PointModel { X = 10, Y = 16 },
                new PointModel { X = 17, Y = 10 },
            };
            painter.DrawPolygon(pen, roofBrush, roofPoints);

            // Door
            var door = new RectangleModel { X = 8.5, Y = 2, Width = 3, Height = 5 };
            painter.DrawRectangle(pen, doorBrush, door);

            // Windows
            var window1 = new RectangleModel { X = 5.5, Y = 6, Width = 2.5, Height = 2.5 };
            painter.DrawRectangle(pen, windowBrush, window1);

            var window2 = new RectangleModel { X = 12, Y = 6, Width = 2.5, Height = 2.5 };
            painter.DrawRectangle(pen, windowBrush, window2);

            // Chimney
            var chimney = new RectangleModel { X = 13, Y = 12, Width = 1.5, Height = 3 };
            painter.DrawRectangle(pen, Brushes.Gray, chimney);
        }

        private void DrawCar(Painter painter)
        {
            var pen = new Pen(Color.Black, 2);
            var bodyBrush = Brushes.RoyalBlue;
            var cabinBrush = Brushes.LightSteelBlue;
            var wheelBrush = Brushes.DimGray;
            var windowBrush = Brushes.LightCyan;

            // Body
            var body = new RectangleModel { X = 2, Y = 3, Width = 16, Height = 4 };
            painter.DrawRectangle(pen, bodyBrush, body);

            // Cabin
            var cabin = new RectangleModel { X = 5, Y = 7, Width = 8, Height = 3.5 };
            painter.DrawRectangle(pen, cabinBrush, cabin);

            // Windows
            var win1 = new RectangleModel { X = 5.5, Y = 7.3, Width = 3, Height = 2.5 };
            painter.DrawRectangle(pen, windowBrush, win1);
            var win2 = new RectangleModel { X = 9.5, Y = 7.3, Width = 3, Height = 2.5 };
            painter.DrawRectangle(pen, windowBrush, win2);

            // Wheels
            var wheel1 = new RectangleModel { X = 4, Y = 1.5, Width = 3, Height = 3 };
            painter.DrawEllipse(pen, wheelBrush, wheel1);
            var wheel2 = new RectangleModel { X = 13, Y = 1.5, Width = 3, Height = 3 };
            painter.DrawEllipse(pen, wheelBrush, wheel2);

            // Headlights
            var light = new RectangleModel { X = 17.5, Y = 4.5, Width = 1.2, Height = 1.2 };
            painter.DrawEllipse(pen, Brushes.Yellow, light);
        }

        private void DrawButterfly(Painter painter)
        {
            var pen = new Pen(Color.Black, 1.5f);
            var wingBrush1 = Brushes.MediumOrchid;
            var wingBrush2 = Brushes.Orchid;
            var bodyBrush = Brushes.DarkSlateGray;

            // Left upper wing
            var leftUpper = new[]
            {
                new PointModel { X = 10, Y = 9 },
                new PointModel { X = 4, Y = 14 },
                new PointModel { X = 2, Y = 10 },
                new PointModel { X = 5, Y = 7 },
                new PointModel { X = 10, Y = 8 },
            };
            painter.DrawPolygon(pen, wingBrush1, leftUpper);

            // Left lower wing
            var leftLower = new[]
            {
                new PointModel { X = 10, Y = 8 },
                new PointModel { X = 5, Y = 6 },
                new PointModel { X = 3, Y = 3 },
                new PointModel { X = 6, Y = 2 },
                new PointModel { X = 10, Y = 7 },
            };
            painter.DrawPolygon(pen, wingBrush2, leftLower);

            // Right upper wing
            var rightUpper = new[]
            {
                new PointModel { X = 10, Y = 9 },
                new PointModel { X = 16, Y = 14 },
                new PointModel { X = 18, Y = 10 },
                new PointModel { X = 15, Y = 7 },
                new PointModel { X = 10, Y = 8 },
            };
            painter.DrawPolygon(pen, wingBrush1, rightUpper);

            // Right lower wing
            var rightLower = new[]
            {
                new PointModel { X = 10, Y = 8 },
                new PointModel { X = 15, Y = 6 },
                new PointModel { X = 17, Y = 3 },
                new PointModel { X = 14, Y = 2 },
                new PointModel { X = 10, Y = 7 },
            };
            painter.DrawPolygon(pen, wingBrush2, rightLower);

            // Body
            var body = new RectangleModel { X = 9.3, Y = 3, Width = 1.4, Height = 8 };
            painter.DrawEllipse(pen, bodyBrush, body);

            // Antennae
            var ant1 = new[] { new PointModel { X = 9.5, Y = 11 }, new PointModel { X = 8, Y = 13.5 }, new PointModel { X = 7.5, Y = 13 } };
            painter.DrawPolygon(pen, null, ant1);
            var ant2 = new[] { new PointModel { X = 10.5, Y = 11 }, new PointModel { X = 12, Y = 13.5 }, new PointModel { X = 12.5, Y = 13 } };
            painter.DrawPolygon(pen, null, ant2);
        }

        private void DrawFence(Painter painter)
        {
            var pen = new Pen(Color.SaddleBrown, 2);
            var postBrush = Brushes.Peru;
            var boardBrush = Brushes.BurlyWood;

            // Horizontal boards
            for (int i = 0; i < 3; i++)
            {
                var board = new RectangleModel { X = 1, Y = 3 + i * 3.5, Width = 18, Height = 1.2 };
                painter.DrawRectangle(pen, boardBrush, board);
            }

            // Vertical posts
            for (int i = 0; i < 6; i++)
            {
                var post = new RectangleModel { X = 1.5 + i * 3.2, Y = 2, Width = 1.2, Height = 12 };
                painter.DrawRectangle(pen, postBrush, post);

                // Pointed top
                var top = new[]
                {
                    new PointModel { X = 1.5 + i * 3.2, Y = 14 },
                    new PointModel { X = 2.1 + i * 3.2, Y = 16 },
                    new PointModel { X = 2.7 + i * 3.2, Y = 14 },
                };
                painter.DrawPolygon(pen, postBrush, top);
            }
        }

        private void DrawTree(Painter painter)
        {
            var pen = new Pen(Color.DarkGreen, 2);
            var trunkBrush = Brushes.SaddleBrown;
            var leafBrush = Brushes.ForestGreen;
            var leafBrush2 = Brushes.LimeGreen;

            // Trunk
            var trunk = new RectangleModel { X = 9, Y = 1, Width = 2.5, Height = 7 };
            painter.DrawRectangle(pen, trunkBrush, trunk);

            // Foliage layers (circles / ellipses)
            var foliage1 = new RectangleModel { X = 5, Y = 6, Width = 10, Height = 8 };
            painter.DrawEllipse(pen, leafBrush, foliage1);

            var foliage2 = new RectangleModel { X = 6.5, Y = 10, Width = 7, Height = 6 };
            painter.DrawEllipse(pen, leafBrush2, foliage2);

            var foliage3 = new RectangleModel { X = 7.5, Y = 13, Width = 5, Height = 4 };
            painter.DrawEllipse(pen, leafBrush, foliage3);

            // Ground line
            var ground = new RectangleModel { X = 0, Y = 0.5, Width = 20, Height = 0.8 };
            painter.DrawRectangle(null, Brushes.DarkOliveGreen, ground);
        }
    }
}
