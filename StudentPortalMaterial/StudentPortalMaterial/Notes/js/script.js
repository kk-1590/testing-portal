document.getElementById("viewPDF").onclick = function () {
    


if (window.self === window.top) {
    if (!("keyboard" in navigator)) {
        console.log("Sorry !! you can't use compiler in other than Chrome and Microsoft Edge");
        //alert("Your browser does not support the Keyboard Lock API.");
    }
}


const keyboardButton = document.querySelector("#keyboard");

const ENTER_FULLSCREEN = "Enter full screen";
const LEAVE_FULLSCREEN = "Leave full screen";
const ACTIVATE_KEYBOARD_LOCK = "Activate keyboard lock";
const DEACTIVATE_KEYBOARD_LOCK = "Dectivate keyboard lock";

const LOCKED_KEYS = ["MetaLeft", "MetaRight", "Tab", "KeyN", "KeyT", "Escape"];

let lock = false;



document.addEventListener('copy', function (event) {
    event.preventDefault(); // Prevent the default paste behavior
});

document.addEventListener('paste', function (event) {
    event.preventDefault(); // Prevent the default paste behavior
});

document.addEventListener('contextmenu', function (event) {
    event.preventDefault(); // Prevent the default right-click behavior
});


document.addEventListener('dragstart', function (event) {
    event.preventDefault();
});

document.addEventListener('drop', function (event) {
    event.preventDefault();
});

keyboardButton.addEventListener("click", async () => {
    try {
        if (!lock) {
            await navigator.keyboard.lock();
            lock = true;
            console.log("calling lock true");
            return;
        }
        navigator.keyboard.unlock();        
        lock = false;
    } catch (err) {
        lock = false;        
        alert(`${err.name}: ${err.message}`);
    }
});

document.addEventListener("fullscreenchange", () => {    
    lock = false;    
});

}
