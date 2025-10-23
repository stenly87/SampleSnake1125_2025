using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SampleClass1125_2025
{
    internal class Game
    {
        int count = 0;
        bool playing = false;
        private readonly Field field;
        private readonly DrawSystem drawSystem;
        private Apple apple;
        private Snake snake;
        public Game(Field field, DrawSystem drawSystem)
        {
            this.field = field;
            this.drawSystem = drawSystem;
        }

        internal void Start()
        {
            playing = true;
            drawSystem.Clear();
            apple = field.GenerateApple();
            drawSystem.Draw(apple);
            snake = field.GenerateSnake();
            drawSystem.DrawSnakeHead(snake);

            // запуск метода в отдельном потоке
            Thread thread = new Thread(RunControl);
            thread.Start();
            // запуск цикла, где змейка будет двигаться
            RunSnake();
        }

        private void RunSnake()
        {
            while (playing)
            {
                Thread.Sleep(100);
                drawSystem.ClearTail(snake);
                snake.Move();
                drawSystem.DrawSnakeHead(snake);
                CheckIntersect();
            }
        }

        private void CheckIntersect()
        {
            var head = snake.GetHead();
            if (head.X == apple.X &&
                head.Y == apple.Y)
            {
                apple = field.GenerateApple();
                drawSystem.Draw(apple);
                count++;
                snake.Grow();
                Console.Title = $"Сожрано яблок: {count}";
            }
        }

        private void RunControl()
        {
            while (playing)
            {
                var key = Console.ReadKey();
                Console.SetCursorPosition(0, 0);
                switch (key.Key)
                { 
                    case ConsoleKey.UpArrow: snake.Direction = Direction.North; break;
                    case ConsoleKey.LeftArrow: snake.Direction = Direction.West; break;
                    case ConsoleKey.DownArrow: snake.Direction = Direction.South; break;
                    case ConsoleKey.RightArrow: snake.Direction = Direction.East; break;
                    case ConsoleKey.F: 
                        playing = false;
                        Console.Clear();
                        return;
                }
            }
        }
    }
}
