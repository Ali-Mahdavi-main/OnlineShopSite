setTimeout(() => {
    const alarm = document.getElementById("auto-alarm")
    if (alarm) {
        alarm.classList.remove("show")
        setTimeout(() => alarm.remove(), 300);
    }
    }, 2000);