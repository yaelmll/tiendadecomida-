using System;
using System.Collections.Generic;
using System.Text;

namespace tindadecomida.Models
{
    internal class CalculadoraInteresSimple
    {
        public static decimal Calculadoraperriodo (
            decimal capital, decimal TasaPorsentaje, decimal anios )
        {
            return capital * (TasaPorsentaje / 100m) * anios;
                }
        public static decimal alculadoraperriodo(
             decimal capital, decimal TasaPorsentaje, decimal anios)
        {
            return capital * Calculadoraperriodo(capital, TasaPorsentaje, anios);
        }
    }
}
