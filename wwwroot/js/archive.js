//Вывод датчиков из архива
async function loadArchiveSensors() {
    const response = await fetch('/archive');
    const sensorsJson = await response.json();
    const archiveSensors = document.getElementById('archivedSensors');
    archiveSensors.innerHTML = '';
    if (sensorsJson.length === 0)
        return archiveSensors.textContent = 'Архив пуст';

    for (const sensor of sensorsJson) {
        const item = document.createElement('div');
        item.textContent = `Имя: ${sensor.name}, Последнее значение влажности: ${sensor.lastCurrentValue}%`;
        archiveSensors.appendChild(item);
    }
}

document.getElementById('refreshBtn').addEventListener('click', loadArchiveSensors);
loadArchiveSensors();