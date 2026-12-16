using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using tindadecomida.Models;

namespace tindadecomida.ViewModels;

public partial class MainViewModel : ObservableObject
{
    [ObservableProperty]
    private string montoInicial = string.Empty;

    [ObservableProperty]
    private string tasaInteres = string.Empty;

    [ObservableProperty]
    private string duracionAnios = string.Empty;

    [ObservableProperty]
    private string importeInteres = string.Empty;

    [ObservableProperty]
    private string importeTotal = string.Empty;

    [RelayCommand]
    private void Calcular()
    {
        if (!decimal.TryParse(MontoInicial, out var capital) ||
            !decimal.TryParse(TasaInteres, out var tasa) ||
            !decimal.TryParse(DuracionAnios, out var anios))
        {
            ImporteInteres = "Datos no válidos";
            ImporteTotal = string.Empty;
            return;
        }

        ImporteInteres = CalculadoraInteresSimple
            .CalcularInteresDelPeriodo(capital, tasa, anios).ToString("C2");
        ImporteTotal = CalculadoraInteresSimple
            .CalcularImporteTotalPagado(capital, tasa, anios).ToString("C2");
    }

    [RelayCommand]
    private void Limpiar()
    {
        MontoInicial = string.Empty;
        TasaInteres = string.Empty;
        DuracionAnios = string.Empty;
        ImporteInteres = string.Empty;
        ImporteTotal = string.Empty;
    }
}