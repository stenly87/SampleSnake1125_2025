using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SampleClass1125_2025
{
    internal class Apple
    {
        public int X { get; set; }
        public int Y { get; set; }

        public Brush Color { get; set; }

        public Apple(int x, int y)
        {
            Color = Brushes.Red;
            X = x;
            Y = y;
        }
    }
}
