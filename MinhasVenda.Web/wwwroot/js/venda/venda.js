(function () {
    const parseDecimal = (value) => Number(String(value || "0").replace(/\./g, "").replace(",", ".")) || 0;
    const formatDecimal = (value) => value.toFixed(2).replace(".", ",");

    function atualizarRestante() {
        const total = document.querySelector(".js-valor-total");
        const pago = document.querySelector(".js-valor-pago");
        const restante = document.querySelector(".js-valor-restante");
        const teveEntrada = document.querySelector(".js-teve-entrada");
        const entradaWrapper = document.querySelector(".js-entrada-wrapper");

        if (!total || !pago || !restante) {
            return;
        }

        if (entradaWrapper && teveEntrada) {
            entradaWrapper.classList.toggle("d-none", !teveEntrada.checked);
            if (!teveEntrada.checked) {
                pago.value = "0,00";
            }
        }

        const valorTotal = parseDecimal(total.value);
        const valorPago = Math.min(parseDecimal(pago.value), valorTotal);
        restante.value = formatDecimal(Math.max(valorTotal - valorPago, 0));
    }

    document.addEventListener("input", function (event) {
        if (event.target.matches(".js-valor-total, .js-valor-pago, .js-teve-entrada")) {
            atualizarRestante();
        }
    });

    atualizarRestante();
})();
