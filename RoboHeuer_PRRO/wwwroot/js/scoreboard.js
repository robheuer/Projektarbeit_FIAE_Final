const scoreboardMenu = document.getElementById("scoreboardMenu");

scoreboardMenu.addEventListener('click', (e) => {
    for(let i of scoreboardMenu.children){
        if(!i.classList.contains("inactive")){
            i.classList.add("inactive");
        }
    }
    
    e.target.classList.remove("inactive")
});