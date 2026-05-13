const moeda = new Intl.NumberFormat("pt-BR", {
    style: "currency",
    currency: "BRL"
});

function obterDados(canvas) {
    return {
        labels: (canvas.dataset.labels || "").split("|"),
        values: (canvas.dataset.values || "")
            .split("|")
            .map(function (value) {
                return Number(String(value).replace(",", ".")) || 0;
            })
    };
}

function prepararCanvas(canvas) {
    const escala = window.devicePixelRatio || 1;
    const largura = canvas.clientWidth || canvas.parentElement.clientWidth;
    const altura = Number(canvas.getAttribute("height")) || 260;

    canvas.width = largura * escala;
    canvas.height = altura * escala;

    const ctx = canvas.getContext("2d");
    ctx.setTransform(escala, 0, 0, escala, 0, 0);
    ctx.clearRect(0, 0, largura, altura);

    return { ctx, largura, altura };
}

function desenharBarras(canvas) {
    const { labels, values } = obterDados(canvas);
    const { ctx, largura, altura } = prepararCanvas(canvas);
    const maximo = Math.max.apply(null, values.concat([1]));
    const cores = ["#2f8b78", "#6f49d8", "#c95775"];
    const margem = 36;
    const larguraBarra = Math.min(72, (largura - margem * 2) / values.length * .55);
    const espacamento = (largura - margem * 2) / values.length;
    const areaGrafico = altura - 88;

    ctx.font = "600 13px system-ui, -apple-system, Segoe UI, sans-serif";
    ctx.textAlign = "center";

    values.forEach(function (value, index) {
        const x = margem + espacamento * index + espacamento / 2;
        const alturaBarra = Math.max(4, (value / maximo) * areaGrafico);
        const y = altura - 52 - alturaBarra;

        ctx.fillStyle = "rgba(111, 73, 216, .08)";
        ctx.fillRect(x - larguraBarra / 2, altura - 52 - areaGrafico, larguraBarra, areaGrafico);

        ctx.fillStyle = cores[index % cores.length];
        ctx.fillRect(x - larguraBarra / 2, y, larguraBarra, alturaBarra);

        ctx.fillStyle = "#211d2d";
        ctx.fillText(moeda.format(value), x, Math.max(18, y - 10));

        ctx.fillStyle = "#746a80";
        ctx.fillText(labels[index] || "", x, altura - 22);
    });
}

function desenharDonut(canvas) {
    const { labels, values } = obterDados(canvas);
    const { ctx, largura, altura } = prepararCanvas(canvas);
    const total = values.reduce(function (soma, value) { return soma + value; }, 0);
    const cores = ["#6f49d8", "#c95775", "#2f8b78"];
    const centroX = largura / 2;
    const centroY = altura / 2 - 8;
    const raio = Math.min(largura, altura) * .28;
    let inicio = -Math.PI / 2;

    if (total <= 0) {
        ctx.strokeStyle = "#e7deef";
        ctx.lineWidth = 26;
        ctx.beginPath();
        ctx.arc(centroX, centroY, raio, 0, Math.PI * 2);
        ctx.stroke();
    } else {
        values.forEach(function (value, index) {
            const fim = inicio + (value / total) * Math.PI * 2;
            ctx.strokeStyle = cores[index % cores.length];
            ctx.lineWidth = 26;
            ctx.beginPath();
            ctx.arc(centroX, centroY, raio, inicio, fim);
            ctx.stroke();
            inicio = fim;
        });
    }

    ctx.fillStyle = "#211d2d";
    ctx.font = "800 18px system-ui, -apple-system, Segoe UI, sans-serif";
    ctx.textAlign = "center";
    ctx.fillText(moeda.format(total), centroX, centroY + 5);

    ctx.font = "600 12px system-ui, -apple-system, Segoe UI, sans-serif";
    labels.forEach(function (label, index) {
        const x = 20 + (index % 2) * (largura / 2);
        const y = altura - 46 + Math.floor(index / 2) * 22;
        ctx.fillStyle = cores[index % cores.length];
        ctx.fillRect(x, y - 10, 10, 10);
        ctx.fillStyle = "#746a80";
        ctx.textAlign = "left";
        ctx.fillText(label + ": " + moeda.format(values[index] || 0), x + 16, y);
    });
}

function desenharGraficos() {
    document.querySelectorAll(".dashboard-chart").forEach(function (canvas) {
        if (canvas.dataset.chart === "donut") {
            desenharDonut(canvas);
            return;
        }

        desenharBarras(canvas);
    });
}

document.querySelectorAll(".summary-card, .metric-card, .chart-card").forEach(function (card) {
    card.classList.add("h-100");
});

document.addEventListener("DOMContentLoaded", desenharGraficos);
window.addEventListener("resize", desenharGraficos);
