using System;
using System.Collections.Generic;
using System.Text;

namespace dotNetPractice
{
    public abstract class Shape
    {
        public abstract double Area();
        public abstract double Primeter();
    }

    public class Square : Shape
    {
        private double side;

        public Square(double side)
        {
            this.side = side;
        }
        public override double Area()
        {
            return side * side;
        }

        public override double Primeter()
        {
            return side * 4;

        }
    }

    public class Rectangle : Shape
    {
        double width;
        double height;
        public Rectangle(double width, double height)
        {
            this.width = width;
            this.height = height;
        }

        public override double Area()
        {
            return width * height;
        }

        public override double Primeter()
        {
            return 2*(width * height);
        }
    }
}
