const body = document.body;
const timeoutWindow = document.getElementById("timeout");
const resetTimeoutButton = document.getElementById("resetTimeout");
const secCounter = document.getElementById("secCounter");

const timeOutLimit = 6000;

let timer = setTimeout(isUserActive, timeOutLimit);
let interval;


body.addEventListener('click', renewTimer);

resetTimeoutButton.addEventListener('click', () => {
    timeoutWindow.classList.add("dn");
});

function renewTimer(){
    console.log("timer updated");
    clearTimeout(timer);
    clearInterval(interval);
    secCounter.textContent = "10";
    timer = setTimeout(isUserActive, timeOutLimit);
    if (!timeoutWindow.classList.contains("dn")){
        timeoutWindow.classList.add("dn")
    }
    
}

function toStartSite(){
    window.location.href = "/Home/Index";
}

function isUserActive() {
    timeoutWindow.classList.remove("dn")

    interval = setInterval(() => {

        let i = parseInt(secCounter.textContent);

        if (i > 0){
            console.log(i);

            i = i - 1;
            secCounter.textContent = i;
        }
        else{
            alert("to start");
            // toStartSite();
        }

    }, 1000);
}






