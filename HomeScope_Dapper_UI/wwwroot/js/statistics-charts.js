(() => {
    if (!window.Chart) return;
    const primary = '#a64827', sage = '#73836a', ink = '#221e1a', muted = '#605953', grid = '#dcd5cb';
    function create(canvasId, horizontal) {
        const canvas = document.getElementById(canvasId);
        if (!canvas) return;
        const labels = JSON.parse(canvas.dataset.labels), values = JSON.parse(canvas.dataset.values);
        const maximum = Math.max(0, ...values), leader = values.indexOf(maximum);
        const colors = values.map((value, index) => horizontal ? (index === leader ? primary : sage) : (/rent/i.test(labels[index]) ? sage : primary));
        const countAxis = { beginAtZero: true, suggestedMax: maximum + Math.max(1, Math.ceil(maximum * .2)), ticks: { precision: 0, color: muted, font: { family: 'Manrope' } }, grid: { color: grid, drawBorder: false } };
        const labelAxis = { ticks: { color: muted, font: { family: 'Manrope' }, autoSkip: false }, grid: { display: false, drawBorder: false } };
        new Chart(canvas.getContext('2d'), {
            type: 'bar',
            data: { labels, datasets: [{ label: 'Listings', data: values, backgroundColor: colors, borderWidth: 0, maxBarThickness: horizontal ? 20 : 100 }] },
            options: { responsive: true, maintainAspectRatio: false, indexAxis: horizontal ? 'y' : 'x', animation: false,
                layout: { padding: { top: 18, right: 24 } },
                scales: { x: horizontal ? countAxis : labelAxis, y: horizontal ? labelAxis : countAxis },
                plugins: { legend: { display: false }, tooltip: { backgroundColor: ink, titleFont: { family: 'Manrope' }, bodyFont: { family: 'Manrope' }, displayColors: false } }
            },
            plugins: [{ afterDatasetsDraw(chart) {
                const ctx = chart.ctx;
                ctx.save(); ctx.fillStyle = ink; ctx.font = '600 12px Manrope';
                chart.getDatasetMeta(0).data.forEach((bar, index) => {
                    const p = bar.tooltipPosition();
                    ctx.textAlign = horizontal ? 'left' : 'center'; ctx.textBaseline = horizontal ? 'middle' : 'bottom';
                    ctx.fillText(String(values[index]), horizontal ? p.x + 8 : p.x, horizontal ? p.y : p.y - 7);
                });
                ctx.restore();
            } }]
        });
    }
    const start = () => { create('category-chart', true); create('listing-type-chart', false); };
    if (document.readyState === 'loading') document.addEventListener('DOMContentLoaded', start, { once: true }); else start();
})();
