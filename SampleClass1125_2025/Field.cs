using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SampleClass1125_2025
{
    internal class Field
    {
        Random Random = new Random();
        private int maxWidth;
        private int maxHeight;

        public int MaxWidth { get => maxWidth;  }
        public int MaxHeight { get => maxHeight; }

        public Field(int maxWidth, int maxHeight)
        {
            this.maxHeight = maxHeight;
            this.maxWidth = maxWidth;
        }

        internal Apple GenerateApple()
        {
            int x = Random.Next(0, maxWidth) * 10;
            int y = Random.Next(0, maxHeight) * 10;
            return new Apple(x, y);
        }

        internal Snake GenerateSnake()
        {
            int x = Random.Next(0, maxWidth) * 10;
            int y = Random.Next(0, maxHeight) * 10;
            return new Snake(x, y);
        }
    }
}
