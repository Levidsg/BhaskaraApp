using System;
using Microsoft.Maui.Controls;

namespace Bhaskara;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private void OnCalcularClicked(object sender, EventArgs e)
    {
        if (!double.TryParse(EntryA.Text, out double a) ||
            !double.TryParse(EntryB.Text, out double b) ||
            !double.TryParse(EntryC.Text, out double c))
        {
            LabelDelta.Text = "";
            LabelResultado.Text = "Preencha todos os campos com números válidos.";
            return;
        }

        if (a == 0)
        {
            LabelDelta.Text = "";
            LabelResultado.Text = "O coeficiente A não pode ser zero.";
            return;
        }

        double delta = (b * b) - (4 * a * c);
        LabelDelta.Text = $"Delta = {delta}";

        if (delta < 0)
        {
            LabelResultado.Text = "A equação não possui raízes reais";
        }
        else if (delta == 0)
        {
            double x = -b / (2 * a);
            LabelResultado.Text = $"X = {x}";
        }
        else
        {
            double raizDelta = Math.Sqrt(delta);
            double x1 = (-b + raizDelta) / (2 * a);
            double x2 = (-b - raizDelta) / (2 * a);
            LabelResultado.Text = $"X1 = {x1}\nX2 = {x2}";
        }
    }
}