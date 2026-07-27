// Variables locales para el posicionamiento
let activeShipType = null;
let activeShipLength = 0;
let activeShipName = "";
let activeRow = null;
let activeCol = null;

function selectShipType(type, length, name) {
    activeShipType = type;
    activeShipLength = length;
    activeShipName = name;

    // Resetear clases de seleccion previa
    document.querySelectorAll(".ship-select-btn").forEach(btn => {
        btn.classList.remove("ring-2", "ring-brand");
        btn.textContent = "Seleccionar";
    });

    // Remarcar boton actual
    const eventBtn = window.event.target;
    eventBtn.classList.add("ring-2", "ring-brand");
    eventBtn.textContent = "Seleccionado";

    // Actualizar instrucciones
    document.getElementById("status-instructions").innerHTML = 
        `Posicionando <span class="font-bold text-slate-800">${name}</span> (largo: ${length} celdas). Haga clic en el origen del tablero.`;
}

function clickSetupCell(row, col) {
    if (activeShipType === null) {
        alert("Por favor, seleccione un barco a la izquierda antes de elegir la celda de origen.");
        return;
    }

    // Guardar coordenadas de origen
    activeRow = row;
    activeCol = col;

    // Mostrar modal
    document.getElementById("modal-ship-name").textContent = activeShipName;
    document.getElementById("modal-origin-coords").textContent = `Fila ${row}, Columna ${col}`;
    document.getElementById("modal-error-msg").classList.add("hidden");
    document.getElementById("direction-modal").classList.remove("hidden");
}

function closeDirectionModal() {
    document.getElementById("direction-modal").classList.add("hidden");
}

function submitPosition(direction) {
    const errorMsgDiv = document.getElementById("modal-error-msg");
    errorMsgDiv.classList.add("hidden");

    const matchId = document.getElementById("setup-board-container").dataset.matchId;

    $.ajax({
        url: '/Battleship/PositionShip',
        type: 'POST',
        data: {
            matchId: matchId,
            shipType: activeShipType,
            row: activeRow,
            col: activeCol,
            direction: direction
        },
        success: function (res) {
            if (res.success) {
                // Recargar para actualizar el tablero
                window.location.reload();
            } else {
                errorMsgDiv.textContent = res.message;
                errorMsgDiv.classList.remove("hidden");
            }
        },
        error: function () {
            errorMsgDiv.textContent = "Ocurrió un error al procesar el posicionamiento en el servidor.";
            errorMsgDiv.classList.remove("hidden");
        }
    });
}
