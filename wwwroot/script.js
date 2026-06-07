const lobby = document.getElementById("lobby");
const game = document.getElementById("game");
const roomsList = document.getElementById("roomsList");
const btnCreateRoom = document.getElementById("btnCreateRoom");

let tabuleiro = ["", "", "", "", "", "", "", "", ""];
let vez = "";

let estadoJogo = {
    salaID: null,
    simbolo: null
};

// botão criar sala
btnCreateRoom.addEventListener("click", () => {
    criarSala().then(salaID => {
        entrarNaSala(salaID);
    });
});

// atualizar lista de salas
function atualizarList() {
    fetch("/atualizarSalaList")
        .then(res => res.json())
        .then(dados => {
            roomsList.innerHTML = "";

            dados.forEach(salaID => {
                const div = document.createElement("div");
                div.classList.add("room");
                div.textContent = salaID;

                div.addEventListener("click", () => {
                    entrarNaSala(salaID);
                });

                roomsList.appendChild(div);
            });
        });
}


// função criar sala
function criarSala() {
    return fetch("/criarSala", { method: "POST" })
        .then(res => res.json())
        .then(dados => dados.salaID); // ✅ retornando salaID
}


function entrarNaSala(salaID) {
    return fetch("/entrarSala", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ salaID })
    })
        .then(res => res.json())
        .then(dados => {
            estadoJogo.salaID = dados.salaID;
            estadoJogo.simbolo = dados.simbolo;

            lobby.classList.add("hidden");
            game.classList.remove("hidden");

            console.log("Estado atualizado:", estadoJogo);
        });
}



//JOGO
const cells = document.querySelectorAll(".cell");
cells.forEach(cell => {
    cells.forEach(cell => {
    cell.addEventListener("click", () => {
        fetch("/jogada", {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({ 
                posicao: Number(cell.id),
                simbolo: estadoJogo.simbolo,
                salaID: estadoJogo.salaID
            })
        });
    });
});

});

function pedirAtualizarJogo()
{
    fetch("/atualizarSalaJogo", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({
            salaID: estadoJogo.salaID
        }) 
    })
    .then((res) => {
            return res.json();
        })
        .then((dados) => {
            tabuleiro = dados.tabuleiro;
            vez = dados.vez;

            for (let i = 0; i < tabuleiro.length; i++) {
            cells[i].textContent = tabuleiro[i] ?? "";  
            }
        })
}


setInterval(() => {
    atualizarList();
    pedirAtualizarJogo();
    
}, 1000);
