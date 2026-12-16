using System;
using System.Collections.Generic;
using System.Text;

namespace tindadecomida.Models;
public static class CalculadoraInteresSimple
{
    // I = P × r × t  (la tasa llega en porcentaje, por eso se divide entre 100)
    public static decimal CalcularInteresDelPeriodo(
        decimal capital, decimal tasaPorcentaje, decimal anios)
    {
        return capital * (tasaPorcentaje / 100m) * anios;
    }

    // Monto final = capital + interés
    public static decimal CalcularImporteTotalPagado(
        decimal capital, decimal tasaPorcentaje, decimal anios)
    {
        return capital + CalcularInteresDelPeriodo(capital, tasaPorcentaje, anios);
    }
}