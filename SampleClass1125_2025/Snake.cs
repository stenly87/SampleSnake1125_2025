using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SampleClass1125_2025
{
    internal class Snake
    {
        public Direction Direction { get; set; }
        List<SnakeCell> snakeCells = new();
        public Snake(int x, int y)
        {
            snakeCells.Add(
                new SnakeCell
                {
                    Color = Brushes.Magenta,
                    X = x,
                    Y = y
                });
        }

        internal SnakeCell GetHead()
        {
            return snakeCells[0];
        }

        internal void Move()
        {
            ReIndex();
            SetNewHeadPos();
        }

        private void SetNewHeadPos()
        {
            SnakeCell oldHead = GetHead();
            int x = oldHead.X, y = oldHead.Y;
            switch (Direction)
            {
                case Direction.North:
                    y -= 10;
                    break;
                case Direction.South:
                    y += 10;
                    break;
                case Direction.West: 
                    x -= 10;
                    break;
                case Direction.East:
                    x += 10;
                    break;
            }
            var headHead = new SnakeCell
            {
                Color = Brushes.Magenta,
                X = x,
                Y = y
            };
            snakeCells[0] = headHead;
        }

        private void ReIndex()
        {
            for (int i = snakeCells.Count - 1; i >= 0; i--)
            {
                if (i - 1 >= 0)
                    snakeCells[i] = snakeCells[i - 1];
            }
        }

        internal SnakeCell GetTail()
        {
            return snakeCells[^1];
        }

        internal void Grow()
        {
            SnakeCell lastTail = GetTail();
            var newTail = new SnakeCell
            {
                Color = lastTail.Color,
                X = lastTail.X,
                Y = lastTail.Y
            };
            snakeCells.Add(newTail);
        }
    }

    internal class SnakeCell
    {
        public Brush Color { get; set; }
        public int X { get; set; }
        public int Y { get; set; }
    }
}
