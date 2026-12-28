//Обновление и вывод информации о датчике на странице
async function loadSensors() {
    const response = await fetch('/garden');
    const sensorsJson = await response.json();
    const sensors = document.getElementById('sensors');
    sensors.innerHTML = '';
    for (const sensor of sensorsJson) {
        const item = document.createElement('div');
        const deleteBtn = document.createElement('button');
        //Перемещение датчика в архив
        deleteBtn.textContent = 'Переместить в архив';
        deleteBtn.addEventListener('click', async () => {
            await fetch(`/garden/${sensor.name}`, {method: 'DELETE'});
            await loadSensors();
        });

        item.textContent = `${sensor.name}, ${sensor.currentValue}, ${sensor.isPumpRequired}, ${sensor.isActive}`;
        item.appendChild(deleteBtn);
        sensors.appendChild(item);
    }
}

document.getElementById('refreshBtn').addEventListener('click', loadSensors);
loadSensors();
setInterval(loadSensors, 5000);

//Форма создания нового датчика
const createForm = document.getElementById('createForm');
createForm.addEventListener('submit', async (event) => {
    event.preventDefault();

    const sensorName = document.getElementById('sensorName').value;
    const sensorValue = Number(document.getElementById('sensorValue').value);
    const messageText = document.getElementById('message');
    const response = await fetch('/garden', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json'
        },
        body: JSON.stringify({ name: sensorName, currentValue: sensorValue })
    })
    
    if (!response.ok) {
        const errorText = await response.text();
        messageText.textContent = errorText;
    } else {
        messageText.textContent = '';
        createForm.reset();
        await loadSensors();
    }
});