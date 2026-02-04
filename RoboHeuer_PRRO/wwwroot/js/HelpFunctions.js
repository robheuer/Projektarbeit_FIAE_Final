

/**
 * "Errstellt ein Endgame-Messege Window mit übergebenen texten." 
 * @param {HTMLElement} main - Verweis auf main block.
 * @param {string} btnText - Text für das Button. id = rmModal.
 * @param {string} h1 - Text für heading.
 * @param {...string} p - Params. Nimmt mehrere strings für p tags.
 */
function drawMsg(main, btnText, h1, ...p){
    let msgWindow = document.createElement('div');
        msgWindow.classList.add('messegeWindow');

    let mask = document.createElement('div');
        mask.classList.add('mask');

    let textWrapper = document.createElement('div');
        textWrapper.classList.add('text_wrapper');

    let h = document.createElement('h1');

    let btn = document.createElement('button');
        btn.textContent = btnText;
        btn.id = "rmModal";
        btn.disabled = true;

    h.textContent = h1;

    textWrapper.appendChild(h);

    for(let e of p){
        let p = document.createElement('p');
        p.textContent = e;
        textWrapper.appendChild(p);
    }

    textWrapper.appendChild(btn);
    msgWindow.appendChild(textWrapper);
    msgWindow.appendChild(mask);
    main.prepend(msgWindow);

    setTimeout(() => {
        btn.disabled = false;
    }, 4000);
}
/**
 * Entfernt Alle messegeWindow auf der seite.
*/
function removeMassageBlock(){
    const messegeWindow = document.getElementsByClassName('messegeWindow');

    for(let i = 0; i < messegeWindow.length; i++){
        messegeWindow[0].remove();
    }
}
function done(){
    alert("Done");
}

function playWinSound() {
    const win_sound = new Audio("/mp3/win_sound.mp3");
    win_sound.volume = 0.2;
    win_sound.play();
}

function playLoseSound() {
    const lose_sound = new Audio("/mp3/lose_sound.mp3");
    lose_sound.volume = 0.2;
    lose_sound.play();
}
//////robo
// Nachricht an Android senden
function sendMessageToAndroid(topic, message) {
    if (window.androidApp && window.androidApp.postMessage) {
        const data = JSON.stringify({ topic: topic, message: message });
        window.androidApp.postMessage(data);
        console.log("Message sent to Android:", data);
    } else {
        console.error("Android interface is not available.");
    }
}

// Composition starten
function startCompositionByName(name) {
    const data = JSON.stringify({ action: "startCompositionByName", name: name });
    window.androidApp.postMessage(data);
}



// Nachricht von Android empfangen
function receiveMessageFromAndroid(message) {
    console.log("Message received from Android:", message);
    document.getElementById("output").innerText = message;
}

// MQTT-Nachricht im Feld aktualisieren
function updateFieldFromMQTT(message) {
    console.log("MQTT message received:", message);
    document.getElementById("mqttData").innerText = message;
}
///////robo ende 



export{
    done,
    drawMsg,
    removeMassageBlock,
    playWinSound,
    playLoseSound,
    startCompositionByName
}