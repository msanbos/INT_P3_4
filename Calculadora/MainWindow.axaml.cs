using System;
using System.Globalization;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace Calculadora;

public partial class MainWindow : Window
{
    private string _entrada = "0";   // número que se está escribiendo
    private double _acumulado;       // primer operando
    private char? _operacion;        // + - * /
    private bool _nuevaEntrada;      // true tras un operador o "="

    public MainWindow() => InitializeComponent();

    // ---- Manejadores de eventos (solo traducen) ----
    private void Digito_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is Button boton)
            EscribirDigito(boton.Content?.ToString() ?? "");        
    }
    private async void Operacion_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: string op })
            await PulsarOperacion(op[0]);        
    }
    private async void Igual_Click(object? sender, RoutedEventArgs e) => await PulsarIgual();
    private void C_Click(object? sender, RoutedEventArgs e) => BorrarTodo();
    private void CE_Click(object? sender, RoutedEventArgs e) => BorrarEntrada();
    private async void Window_KeyDown(object? sender, KeyEventArgs e)
    {
        switch (e.Key)
        {
            case >= Key.D0 and <= Key.D9:
                EscribirDigito(((int)e.Key - (int)Key.D0).ToString()); break;
            case >= Key.NumPad0 and <= Key.NumPad9:
                EscribirDigito(((int)e.Key - (int)Key.NumPad0).ToString()); break;
            case Key.OemPeriod or Key.Decimal or Key.OemComma:
                EscribirDigito("."); break;
            case Key.Add or Key.OemPlus:
                await PulsarOperacion('+'); break;
            case Key.Subtract or Key.OemMinus:
                await PulsarOperacion('-'); break;
            case Key.Multiply:
                await PulsarOperacion('*'); break;
            case Key.Divide:
                await PulsarOperacion('/'); break;
            case Key.Enter:
                await PulsarIgual(); break;
            case Key.Escape:
                BorrarTodo(); break;
            case Key.Back:
                BorrarEntrada(); break;
            default:
                return;          // otras teclas: no hacemos nada
        }
        e.Handled = true;        // la tecla ya está tratada        
    }

    // ---- Lógica (la usan ratón y teclado) ----
    private void EscribirDigito(string d)
    {
        if (_nuevaEntrada)                      // acabamos de pulsar un operador o =
        {
            _entrada = "0";
            _nuevaEntrada = false;
        }

        if (d == ".")
        {
            if (!_entrada.Contains('.')) _entrada += ".";    // un solo punto por número
        }
        else
        {
            _entrada = _entrada == "0" ? d : _entrada + d;  // 05 se convierte en 5
        }

        Pantalla.Text = _entrada;        
    }
    private async Task PulsarOperacion(char op)
    {
        if (_operacion != null && !_nuevaEntrada)
        {
            if (!await Calcular()) return;       // 2 + 3 + 4 = da 9
        }
        else if (_operacion == null)
        {
            _acumulado = double.Parse(_entrada, CultureInfo.InvariantCulture);
        }

        _operacion = op;
        _nuevaEntrada = true;        
    }
    private async Task PulsarIgual()
    {
        if (_operacion == null) return;          // nada pendiente
        if (!await Calcular()) return;           // división por cero
        _operacion = null;
        _nuevaEntrada = true;        
    }
    private async Task<bool> Calcular()
    {
        double b = double.Parse(_entrada, CultureInfo.InvariantCulture);

        if (_operacion == '/' && b == 0)
        {
            await new AvisoDivisionWindow().ShowDialog(this);   // paso 10
            BorrarTodo();
            return false;
        }

        _acumulado = _operacion switch
        {
            '+' => _acumulado + b,
            '-' => _acumulado - b,
            '*' => _acumulado * b,
            '/' => _acumulado / b,
            _   => b
        };
        _acumulado = Math.Round(_acumulado, 10);   // evita 0.1 + 0.2 = 0.30000000000000004

        _entrada = _acumulado.ToString(CultureInfo.InvariantCulture);
        Pantalla.Text = _entrada;
        _nuevaEntrada = true;
        return true;
    }   // false = división por cero
    private void BorrarEntrada()
    {
        _entrada = "0";
        Pantalla.Text = _entrada;        
    }
    private void BorrarTodo()
    {
        _entrada = "0";
        _acumulado = 0;
        _operacion = null;
        _nuevaEntrada = false;
        Pantalla.Text = "0";
    }
}