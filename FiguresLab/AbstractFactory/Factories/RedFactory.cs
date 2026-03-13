using System.Windows.Media;
using FiguresLab.Models;

namespace FiguresLab.AbstractFactory.Factories
{
    public class RedFactory : IFigureFactory
    {
        public Circle CreateCircle()
        {
            return new Circle { Color = Colors.Red };
        }

        public Square CreateSquare()
        {
            return new Square { Color = Colors.Red };
        }

        public Triangle CreateTriangle()
        {
            return new Triangle { Color = Colors.Red };
        }
    }
}