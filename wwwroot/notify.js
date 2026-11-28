// Browser notifications for due reminders (used via Blazor JS interop).
window.lifeNotify = (title, body) => {
    if ("Notification" in window && Notification.permission === "granted") {
        new Notification(title, { body: body });
    }
};

window.lifeRequestNotify = async () => {
    if (!("Notification" in window)) {
        alert("This browser does not support notifications.");
        return;
    }
    const result = await Notification.requestPermission();
    if (result === "granted") {
        new Notification("Life Manager", { body: "Notifications are on." });
    }
};
