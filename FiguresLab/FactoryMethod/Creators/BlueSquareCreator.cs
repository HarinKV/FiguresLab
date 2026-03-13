using System.Windows.Media;
using FiguresLab.Models;

namespace FiguresLab.FactoryMethod.Creators
{
    public class BlueSquareCreator : SquareCreator
    {
        public override Square CreateSquare()
        {
            return new Square { Color = Colors.Blue };
        }
    }
}