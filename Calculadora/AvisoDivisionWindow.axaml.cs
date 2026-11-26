using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Interactivity;

namespace Calculadora;

public partial class AvisoDivisionWindow : Window
{
    public AvisoDivisionWindow() => InitializeComponent();

    private void Aceptar_Click(object? sender, RoutedEventArgs e) => Close();
}
