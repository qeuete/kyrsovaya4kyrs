document.addEventListener('DOMContentLoaded', function () {
    const ctx = document.getElementById('salesChart').getContext('2d');

    // Генерация цветов для графика
    const generateColors = (count) => {
        const colors = [];
        for (let i = 0; i < count; i++) {
            const hue = (i * 137.5) % 360; // Золотой угол
            colors.push(`hsla(${hue}, 70%, 65%, 0.8)`);
        }
        return colors;
    };

    const salesChart = new Chart(ctx, {
        type: 'bar',
        data: {
            labels: [@Html.Raw(string.Join(",", Model.TopProducts.Select(p => $"\"{p.ProductName}\"")))],
            datasets: [{
                label: 'Количество продаж (шт.)',
                data: [@string.Join(",", Model.TopProducts.Select(p => p.Quantity))],
                backgroundColor: generateColors(@Model.TopProducts.Count()),
                borderColor: 'rgba(255, 255, 255, 0.8)',
                borderWidth: 2,
                borderRadius: 8,
                hoverBackgroundColor: generateColors(@Model.TopProducts.Count())
                    .map(color => color.replace('0.8', '1')),
            }]
        },
        options: {
            responsive: true,
            plugins: {
                legend: {
                    position: 'top',
                    labels: { font: { size: 14 } }
                },
                tooltip: {
                    backgroundColor: 'rgba(0, 0, 0, 0.8)',
                    titleFont: { size: 16 },
                    bodyFont: { size: 14 }
                }
            },
            scales: {
                y: {
                    beginAtZero: true,
                    grid: { color: 'rgba(0, 0, 0, 0.05)' }
                },
                x: {
                    grid: { display: false }
                }
            }
        }
    });
});
