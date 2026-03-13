using System.Windows.Media;
using FiguresLab.Models;

namespace FiguresLab.FactoryMethod.Creators
{
    public class GreenCircleCreator : CircleCreator
    {
        public override Circle CreateCircle()
        {
            return new Circle { Color = Colors.Green };
        }
    }
}