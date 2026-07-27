// Obtener estado inicial desde el contenedor DOM
let isMyTurn = document.getElementById("play-container").dataset.myTurn === "true";

function clickAttackCell(row, col) {
    if (!isMyTurn) {
        // No es su turno: no hace nada y muestra mensaje
        document.getElementById("attack-feedback").innerHTML = 
            "<span class='text-amber-600 font-bold'>¡No es su turno! Debe esperar a que juegue el oponente.</span>";
        return;
    }

    // Desactivar temporalmente los clics
    isMyTurn = false;
    document.getElementById("attack-feedback").textContent = "Procesando ataque...";

    const matchId = document.getElementById("play-container").dataset.matchId;

    $.ajax({
        url: '/Battleship/Attack',
        type: 'POST',
        data: {
            matchId: matchId,
            row: row,
            col: col
        },
        success: function (res) {
            if (res.success) {
                if (res.isFinished) {
                    alert("¡Felicitaciones! Ha hundido todos los barcos del enemigo. ¡Ha ganado la partida!");
                    window.location.reload();
                } else {
                    if (res.isHit) {
                        alert("¡Impacto! Has acertado a un barco enemigo.");
                    } else {
                        alert("Agua. El disparo cayó al mar.");
                    }
                    window.location.reload();
                }
            } else {
                alert(res.message);
                isMyTurn = true;
                document.getElementById("attack-feedback").textContent = "Haga clic en una celda vacía para atacar.";
            }
        },
        error: function () {
            alert("Ocurrió un error inesperado al enviar el ataque al servidor.");
            isMyTurn = true;
            document.getElementById("attack-feedback").textContent = "Haga clic en una celda vacía para atacar.";
        }
    });
}
