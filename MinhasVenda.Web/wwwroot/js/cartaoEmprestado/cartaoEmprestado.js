(function () {
    const parseDecimal = (value) => Number(String(value || "0").replace(/\./g, "").replace(",", ".")) || 0;
    const formatDecimal = (value) => value.toFixed(2).replace(".", ",");

    function atualizarRestante() {
        const utilizado = document.querySelector(".js-valor-utilizado");
        const pago = document.querySelector(".js-valor-pago");
        const restante = document.querySelector(".js-valor-restante");

        if (!utilizado || !pago || !restante) {
            return;
        }

        const valorUtilizado = parseDecimal(utilizado.value);
        const valorPago = Math.min(parseDecimal(pago.value), valorUtilizado);
        restante.value = formatDecimal(Math.max(valorUtilizado - valorPago, 0));
    }

    document.addEventListener("input", function (event) {
        if (event.target.matches(".js-valor-utilizado, .js-valor-pago")) {
            atualizarRestante();
        }
    });

    atualizarRestante();
})();
