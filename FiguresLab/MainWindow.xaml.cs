using System.Windows;
using System.Windows.Controls;
using FiguresLab.AbstractFactory.Factories;
using FiguresLab.Models;

namespace FiguresLab
{
    public partial class MainWindow : Window
    {
        // Текущая абстрактная фабрика - только одна иерархия!
        private IFigureFactory _currentFactory;

        public MainWindow()
        {
            InitializeComponent();

            // Инициализация с выбранной по умолчанию темой (Красная)
            UpdateFactory("Красная");
        }

        // Обновление фабрики при изменении темы
        private void UpdateFactory(string theme)
        {
            switch (theme)
            {
                case "Красная":
                    _currentFactory = new RedFactory();
                    break;

                case "Синяя":
                    _currentFactory = new BlueFactory();
                    break;

                case "Зелёная":
                    _currentFactory = new GreenFactory();
                    break;
            }
        }

        // Обработчик изменения выбора в ComboBox
        private void ThemeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ThemeComboBox.SelectedItem is ComboBoxItem selectedItem)
            {
                string theme = selectedItem.Content.ToString();
                UpdateFactory(theme);

            }
        }

        // Добавление круга
        private void AddCircleBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_currentFactory != null)
            {
                Circle circle = _currentFactory.CreateCircle();
                FiguresPanel.Children.Add(circle.CreateUIElement());
            }
        }

        // Добавление квадрата
        private void AddSquareBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_currentFactory != null)
            {
                Square square = _currentFactory.CreateSquare();
                FiguresPanel.Children.Add(square.CreateUIElement());
            }
        }

        // Добавление треугольника
        private void AddTriangleBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_currentFactory != null)
            {
                Triangle triangle = _currentFactory.CreateTriangle();
                FiguresPanel.Children.Add(triangle.CreateUIElement());
            }
        }

        // Очистка панели
        private void ClearBtn_Click(object sender, RoutedEventArgs e)
        {
            FiguresPanel.Children.Clear();
        }
    }
}