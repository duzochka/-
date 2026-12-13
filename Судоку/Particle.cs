using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Судоку
{
    public class Particle
    {
        public Ellipse Shape { get; set; }
        public double X { get; set; }
        public double Y { get; set; }
        public double Vx { get; set; }
        public double Vy { get; set; }
        public double Radius { get; set; }
        public Particle(double x, double y, double radius, Color color, Random rnd)
        {
            X = x;
            Y = y;
            Radius = radius;

            double speed = rnd.NextDouble() * 3 + 1;
            double angle = rnd.NextDouble() * Math.PI * 2;
            Vx = Math.Cos(angle) * speed;
            Vy = Math.Sin(angle) * speed;

            Shape = new Ellipse
            {
                Width = radius * 2,
                Height = radius * 2,
                Fill = new SolidColorBrush(color) { Opacity = 0.6 }
            };
        }
        public void Update(double maxWidth, double maxHeight)
        {
            X += Vx;
            Y += Vy;

            if (X <= 0) { X = 0; Vx = -Vx; }
            if (X + Radius * 2 >= maxWidth) { X = maxWidth - Radius * 2; Vx = -Vx; }

            if (Y <= 0) { Y = 0; Vy = -Vy; }
            if (Y + Radius * 2 >= maxHeight) { Y = maxHeight - Radius * 2; Vy = -Vy; }

            Canvas.SetLeft(Shape, X);
            Canvas.SetTop(Shape, Y);
        }
    }
}
