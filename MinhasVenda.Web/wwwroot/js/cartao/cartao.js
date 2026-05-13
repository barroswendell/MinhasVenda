document.addEventListener("input", function (event) {
    if (event.target.name === "DiaFechamento" || event.target.name === "DiaVencimento") {
        const valor = Number(event.target.value || 0);
        if (valor > 31) {
            event.target.value = 31;
        }
    }
});
