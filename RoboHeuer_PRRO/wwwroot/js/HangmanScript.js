import * as Help from "./HelpFunctions.js"; 

const words = [
  "haus","baum","auto","hund","katze","stuhl","tisch","fenster","tuer","wasser",
  "brot","apfel","milch","hand","fuss","kopf","auge","ohr","mund","nase",
  "sonne","mond","stern","himmel","regen","wind","schnee","feuer","erde","stein",
  "weg","berg","fluss","see","wald","feld","garten","blume","gras","blatt",
  "wurzel","zweig","frucht","beere","fisch","vogel","maus","pferd","kuh","schwein",
  "schaf","ziege","huhn","ente","biene","ameise","spinne","wurm","frosch","schlange",
  "loewe","tiger","baer","wolf","fuchs","hase","hirsch","eule","adler","kranich",
  "taube","rabe","schwan",

  "stadt","dorf","strasse","platz","bruecke","bahnhof","schule","lehrer","schueler","klasse",
  "buch","heft","stift","tafel","uhr","zeit","tag","nacht","morgen","abend",
  "woche","monat","jahr","arbeit","beruf","firma","buero","laden","markt","preis",
  "geld","konto","karte","telefon","computer","tastatur","mauspad","bildschirm","internet","email",
  "passwort","nummer","adresse","name","familie","mutter","vater","bruder","schwester","kind",
  "baby","freund","nachbar","gast","arzt","patient","krankenhaus","apotheke","medikament","schmerz",
  "ruhe","hilfe","frage","antwort","idee","plan","ziel",

  "denken","wissen","lernen","merken","vergessen","verstehen","erklaeren","sprechen","hoeren","sehen",
  "lesen","schreiben","laufen","gehen","fahren","reisen","bleiben","kommen","beginnen","enden",
  "suchen","finden","verlieren","gewinnen","spielen","arbeiten","schlafen","essen","trinken","kochen",
  "backen","putzen","waschen","ordnen","bauen","malen","zeichnen","singen","tanzen","lachen",
  "weinen","hoffen","glauben","lieben","hassen","fuerchten","wuenschen","traeumen","planen","entscheiden",
  "versuchen","scheitern","erfolgen","veraendern","wachsen","fallen","steigen","sinken","oeffnen","schliessen",
  "tragen","werfen","ziehen","druecken","halten",

  "energie","strom","licht","waerme","kaelte","luft","druck","kraft","tempo","richtung",
  "form","farbe","linie","punkt","flaeche","raum","tiefe","hoehe","breite","laenge",
  "gewicht","masse","zahl","rechnung","summe","produkt","gleichung","fehler","loesung","beispiel",
  "regel","system","ordnung","chaos","struktur","prozess","entwicklung","fortschritt","stillstand","veraenderung",
  "erfahrung","kenntnis","weisheit","logik","fantasie","kreativitaet","aufgabe","uebung","pruefung","ergebnis",
  "bewertung","note","zielsetzung","motivation","disziplin","routine","pause","konzentration","fokus","aufmerksamkeit",
  "geduld",

  "entscheidung","verantwortung","moeglichkeit","schwierigkeit","erleichterung","herausforderung","verbesserung","verschlechterung","zusammenhang","unterschied",
  "aehnlichkeit","vergleich","bedeutung","wirkung","ursache","folge","absicht","zufall","vertrauen","misstrauen",
  "ehrlichkeit","gerechtigkeit","freiheit","sicherheit","risiko","chance","gefahr","schutz","kontrolle","verlust",
  "gewinn","erfolg","misserfolg","zufriedenheit","enttaeuschung","hoffnung","angst","mut","zweifel","neugier",
  "interesse","leidenschaft","gewohnheit","tradition","kultur","sprache","kommunikation","information","nachricht","meinung",
  "diskussion","argument","beweis","fazit","schluss","entscheidungshilfe"
];

/*
window.addEventListener("click", () => {
    const data = {
        value: "строка, которую нужно сохранить"
    };

    const blob = new Blob(
        [JSON.stringify(data)],
        { type: "application/json" }
    );

    navigator.sendBeacon("/Hangman/BeforeLeave", blob);
});
*/
window.onbeforeunload = () => {
    const data = {
        value: "строка, которую нужно сохранить"
    };

    const blob = new Blob(
        [JSON.stringify(data)],
        { type: "application/json" }
    );

    navigator.sendBeacon("/Hangman/BeforeLeave", blob);
}

// должно перенестись на сервер и прилетать от него.
/**
 * 
 */
class currentUser{
    #user;
    #wordToGuess;

    #letters;

    #isWin = false;

    #word = "";
    #letter = "";

    #counter = 1;
    #isGuess = false;

    #versuche = 0;

    #randomWord = words[Math.floor(Math.random() * words.length)];
    
    //------------------------ public metoden ----------------------------//

    Constructor(user, wordToGuess) {
        this.#user = user;
        this.#wordToGuess = wordToGuess;
    }

    getCurrentUser(){
        return this.#user;
    };

    getVersuche(){
        return this.#versuche;
    }

    newGame() {
            
        Help.removeMassageBlock();

        this.#randomWord = words[Math.floor(Math.random() * words.length)];

        this.#isWin = false;

        this.#word = "";
        this.#letter = "";

        this.#counter = 1;
        this.#isGuess = false;

        this.#versuche = 0;

        wordBlock.innerHTML = "";

        console.log(this.#randomWord);

        userTryOutCount.innerText = "Anzahl der Versuche: 0";

        for(let i in this.#randomWord){ 

            let spanblock = document.createElement('span');

            spanblock.innerHTML = '<p class="dn">' + this.#randomWord[i] + '</p>';

            wordBlock.appendChild(spanblock);
        }
        for(let i = 1; i < hanger.childElementCount; i++){
            hanger.children[i].classList.add('dn');
        }
        
        for(let i = 0; i < alphabet.childElementCount; i++){
            alphabet.children[i].firstChild.classList.remove('cross');
        }

        this.#existsLetterOpen();

        this.#letters = wordBlock.querySelectorAll('span')

        const howMany = Math.floor(Math.random() * 2);
        console.log(howMany + 1);
        for(let i = 0; i < howMany + 1; i++){
            const randomLetterToOpen = Math.floor(Math.random() * this.#randomWord.length);
            this.#letters[randomLetterToOpen].firstChild.classList.remove('dn');

            this.#existsLetterOpen(this.#letters[randomLetterToOpen].firstChild.textContent);

            for(let i in this.#randomWord){
                if(this.#letters[randomLetterToOpen].firstChild.textContent == this.#randomWord[i]){
                    this.#letters[i].firstChild.classList.remove('dn');
                }
            }

        }
    }
    sendScore(winnerState){
        const data = {       
            win: winnerState,
        };

        fetch("/Hangman/PostScore", {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify(data)
        })
        .then(async res => {
            console.log("Status:", res.status);
            const text = await res.text();
            console.log("Response:", text);

            if (!res.ok) throw new Error("Fehler beim Speichern");
            return JSON.parse(text);
        })
        .then(result => console.log("Gespeichert:", result))
        .catch(err => console.error(err)); 
    }

    guessButtonEvent(letter){
 
        this.#existsLetterOpen(letter);
 
        for(let i in this.#randomWord){
            if(this.#randomWord[i] === letter){
                this.#letters[i].firstChild.classList.remove('dn');
                this.#isGuess = true;
            }
        }
 
        for(let i = 0; i < alphabet.childElementCount; i++){
            if (alphabet.children[i].firstChild.textContent === letter){
                alphabet.children[i].firstChild.classList.add('cross');
            }
        }
 
        ++this.#versuche;
 
        this.#winCheck();
 
        if (!this.#isGuess){
            this.#hangmanDraw();
        };
 
        this.#isGuess = false;
    };

    //------------------------ public metoden ende ----------------------------//


    /**
    * Mallt ein teil fon Hangman wenn eingegebene Buchstabe nicht im Wort gibt.
    * Uberprüft ob die Anzahl der versuche nicht mehr als 6. Wenn nicht - GameOver.
    */
    #hangmanDraw(){
        if(this.#counter > 6){
            // alert("GameOver\nDas Wort war: " + randomWord + ".\nGl next time.");
            // setTimeout(() => {
            //     window.location.reload();
            // }, 2000);

            // p.textContent = "Anzahl der Versuche: " + versuche + "\n\n" + "Gesuchtes Wort war: " + randomWord; 
            Help.drawMsg(main, "New game", "GameOver", "Anzahl der Versuche: " + this.#versuche, "Gesuchtes Wort war: " + this.#randomWord);
        }

        hanger.children[this.#counter].classList.remove("dn");
        this.#counter++;
    }

    /**
     * Öffnet eine Buchstabe die übergeben wird im block "Word" 
     * @param {char} letter - letter as text.
     */
    #existsLetterOpen(letter){
        for(let i = 0; i < alphabet.childElementCount; i++){
            if (alphabet.children[i].firstChild.textContent === letter){
                alphabet.children[i].firstChild.classList.add('cross');
            }
        }
    }
    /**
    * Checkt ob alle Buchstaben "Guesst" wurden. if has class "dn". Reload page if win.
    */
    #winCheck(){
        for(let i of this.#letters)
        {
            if(i.firstChild.classList.contains('dn')){
                this.#isWin = false;
                return;
            }
        }

        this.#isWin = true;

        Help.drawMsg(main, "New game", "Glückwunsh!", "Anzahl der Versuche: " + this.#versuche , "Gesuchtes Wort war: " + this.#randomWord);
    }


}

const wordBlock = document.getElementById('word');
const hanger = document.getElementById('hanger');
const alphabet = document.getElementById('alphabet');
const lettersPeak = alphabet.querySelectorAll('span');
const newGamebtn = document.getElementById('newGamebtn');
const userTryOutCount = document.getElementById('tryCount');
const messegeWindowBtn = document.getElementById('messegeWindowBtn');
const main = document.getElementById('main');

let user = new currentUser("oleksii");

window.newGame = function(){
    user.newGame(); 
}

/**
 * Öffnet eine Buchstabe die übergeben wird im block "Word" 
 * @param {char} letter - letter as text.
 */
function existsLetterOpen(letter){
    for(let i = 0; i < alphabet.childElementCount; i++){
        if (alphabet.children[i].firstChild.textContent === letter){
            alphabet.children[i].firstChild.classList.add('cross');

        }
    }

}
/**
 * Mallt ein teil fon Hangman wenn eingegebene Buchstabe nicht im Wort gibt.
 * Uberprüft ob die Anzahl der versuche nicht mehr als 6. Wenn nicht - GameOver.
 */
const hangmanDraw = function(){
    if(counter > 6){
        user.sendScore(0);

        Help.drawMsg(main, "New game", "GameOver", "Anzahl der Versuche: " + versuche, "Gesuchtes Wort war: " + randomWord);
    }

    hanger.children[counter].classList.remove("dn");
    counter++;
}

/**
 * Checkt ob alle Buchstaben "Guesst" wurden. if has class "dn". Reload page if win.
 */
const winCheck = function(){
    for(let i of letters)
    {
        if(i.firstChild.classList.contains('dn')){
            isWin = false;
            return;
        }
    }

    isWin = true;

    user.sendScore(1);
    Help.drawMsg(main, "New game", "Glückwunsh!", "Anzahl der Versuche: " + versuche , "Gesuchtes Wort war: " + randomWord);
}
const guessButtonEvent = (letter) =>{

    existsLetterOpen(letter);

    for(let i in randomWord){
        if(randomWord[i] === letter){
            letters[i].firstChild.classList.remove('dn');
            isGuess = true;
        }
    }

    for(let i = 0; i < alphabet.childElementCount; i++){
        if (alphabet.children[i].firstChild.textContent === letter){
            alphabet.children[i].firstChild.classList.add('cross');
        }
    }



    ++versuche;

    winCheck();

    if (!isGuess){
        hangmanDraw();
    };

    isGuess = false;
};
newGamebtn.addEventListener('click', () =>{
    user.newGame();
});

messegeWindowBtn.addEventListener('click', newGame);

alphabet.addEventListener("click", (e) => {
    const letter = e.target.closest("p");

    if (!letter || !alphabet.contains(letter)) return;

    if(!letter.classList.contains('cross')){
        user.guessButtonEvent(letter.textContent);
    }

    letter.classList.add('cross');

    userTryOutCount.textContent = "Anzahl der Versuche: " + user.getVersuche();
});
main.addEventListener('click', (e) => {
    if (e.target.id === "rmModal")
        newGame();
});
<<<<<<< HEAD


    console.log("Начало вставки в дб");

    const totalScore = 245;
    const longestWord = 4;

    const data = {
        totalScore,
        longestWord
    }


//     fetch('/Hangman/InsertDataToHangman', {
//         method: 'POST',
//         headers: {
//              "Content-Type": "application/json"
//         },
//         body: JSON.stringify(data)
//     })
//         .then(r => {
//             if (!r.ok) throw new Error('Failed');
//             console.log('Inserted');
//         });
//     console.log("Конец вставки в дб");
    
// }
=======
>>>>>>> Develop
