// @ts-check

async function connectToSignalR() {
    const connectionStatus = document.getElementById("connstatus");
    const connectionError = document.getElementById("connection-error");
    if (!connectionStatus || !connectionError) {
        return;
    }

    /** @type {Window & { signalR?: typeof import("../lib/microsoft/signalr/dist/esm/index.js") }} */
    const clientWindow = window;
    const signalRClient = clientWindow.signalR;
    if (!signalRClient) {
        connectionStatus.textContent = "SignalR client failed to load";
        return;
    }

    const hubUrl = connectionStatus.dataset.hubUrl;
    if (!hubUrl) {
        connectionStatus.textContent = "SignalR hub URL is missing";
        return;
    }

    try {
        const connection = new signalRClient.HubConnectionBuilder()
            .withUrl(hubUrl)
            .build();

        await connection.start();
        connectionStatus.textContent = connection.state;
    } catch (error) {
        connectionStatus.textContent = "Connection failed";
        connectionError.textContent = error instanceof Error ? error.message : String(error);
        connectionError.hidden = false;
        console.error(error);
    }
}

void connectToSignalR();
