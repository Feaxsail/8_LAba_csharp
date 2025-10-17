
using System;

public struct Rectangle
{
    public int Width { get; set; }
    public int Height { get; set; }
    public Point Position { get; set; }

    public Rectangle(int width, int height, Point position)
    {
        Width = width;
        Height = height;
        Position = position;
    }

    public int CalculateArea()
    {
        return Width * Height;
    }

    public int CalculatePerimeter()
    {
        return 2 * (Width + Height);
    }

    public bool ContainsPoint(Point point)
    {
        return point.X >= Position.X && point.X <= Position.X + Width &&
               point.Y >= Position.Y && point.Y <= Position.Y + Height;
    }
}
