using System.Windows.Media;
using FiguresLab.Models;

namespace FiguresLab.FactoryMethod.Creators
{
    public class GreenTriangleCreator : TriangleCreator
    {
        public override Triangle CreateTriangle()
        {
            return new Triangle { Color = Colors.Green };
        }
    }
}