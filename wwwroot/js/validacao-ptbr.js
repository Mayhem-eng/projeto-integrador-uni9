// Carregado depois do jQuery Validation (ver _ValidationScriptsPartial).
// Validação de números no formato brasileiro ("39,90" ou "39.90").
(function ($) {
    if (!$ || !$.validator) {
        return;
    }

    function paraNumero(texto) {
        var t = String(texto).trim();
        if (t.indexOf(",") >= 0) {
            t = t.replace(/\./g, "").replace(",", ".");
        } else if (/^\d{1,3}(\.\d{3})+$/.test(t)) {
            t = t.replace(/\./g, "");
        }
        return /^\d+(\.\d+)?$/.test(t) ? Number(t) : NaN;
    }

    $.validator.methods.number = function (value, element) {
        return this.optional(element) || !isNaN(paraNumero(value));
    };

    var intervaloOriginal = $.validator.methods.range;
    $.validator.methods.range = function (value, element, param) {
        if (this.optional(element)) {
            return true;
        }
        if ($(element).attr("inputmode") === "decimal") {
            var n = paraNumero(value);
            return n >= Number(param[0]) && n <= Number(param[1]);
        }
        return intervaloOriginal.call(this, value, element, param);
    };
})(window.jQuery);
