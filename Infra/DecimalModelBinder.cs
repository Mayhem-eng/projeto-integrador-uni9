using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Pizzaria.Infra
{
    /// <summary>Aceita "39,90", "39.90" e "1.234,50" em campos de dinheiro.</summary>
    public class DecimalModelBinder : IModelBinder
    {
        public Task BindModelAsync(ModelBindingContext contexto)
        {
            var valor = contexto.ValueProvider.GetValue(contexto.ModelName);
            if (valor == ValueProviderResult.None) return Task.CompletedTask;

            contexto.ModelState.SetModelValue(contexto.ModelName, valor);
            var texto = valor.FirstValue?.Trim();

            if (string.IsNullOrEmpty(texto))
            {
                if (Nullable.GetUnderlyingType(contexto.ModelType) is not null)
                    contexto.Result = ModelBindingResult.Success(null);
                return Task.CompletedTask;
            }

            if (TentarConverter(texto, out var numero))
                contexto.Result = ModelBindingResult.Success(numero);
            else
                contexto.ModelState.TryAddModelError(contexto.ModelName, "Informe um valor numérico válido.");

            return Task.CompletedTask;
        }

        public static bool TentarConverter(string texto, out decimal numero)
        {
            string normalizado;
            if (texto.Contains(','))
            {
                // Com vírgula: ponto só pode ser separador de milhar.
                if (!Regex.IsMatch(texto, @"^(\d+|\d{1,3}(\.\d{3})+),\d+$")) { numero = 0; return false; }
                normalizado = texto.Replace(".", "").Replace(',', '.');
            }
            else if (Regex.IsMatch(texto, @"^\d{1,3}(\.\d{3})+$"))
            {
                normalizado = texto.Replace(".", "");
            }
            else
            {
                normalizado = texto;
            }

            return decimal.TryParse(normalizado, NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture, out numero);
        }
    }

    public class DecimalModelBinderProvider : IModelBinderProvider
    {
        public IModelBinder? GetBinder(ModelBinderProviderContext contexto)
        {
            var tipo = contexto.Metadata.ModelType;
            return tipo == typeof(decimal) || tipo == typeof(decimal?) ? new DecimalModelBinder() : null;
        }
    }
}
