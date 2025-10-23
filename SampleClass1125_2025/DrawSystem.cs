using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SampleClass1125_2025
{
    internal class DrawSystem
    {
        Graphics paint;
        public DrawSystem()
        {
            Console.WriteLine("Тыкни enter");
            Console.ReadLine();
            Console.Clear();
            paint = Graphics.FromHwnd(Process.GetCurrentProcess().MainWindowHandle);
        }

        internal void Clear()
        {
            paint.Clear(Color.Black);
        }

        internal void ClearTail(Snake snake)
        {
            SnakeCell snakeCell = snake.GetTail();
            paint.FillRectangle(Brushes.Black,
                snakeCell.X, snakeCell.Y,
                10, 10);
        }

        internal void Draw(Apple apple)
        {
            paint.FillEllipse(apple.Color,
                apple.X, apple.Y, 
                10, 10);
        }

        internal void DrawSnakeHead(Snake snake)
        {
            SnakeCell snakeCell = snake.GetHead();
            paint.FillRectangle(snakeCell.Color,
                snakeCell.X, snakeCell.Y,
                10, 10);
        }
    }
}
