// @ts-check

(() => {
    /** @type {Window & { signalR?: typeof import("../lib/microsoft/signalr/dist/esm/index.js") }} */
    const clientWindow = window;
    const signalR = clientWindow.signalR;
    const hubUrl = document.currentScript instanceof HTMLScriptElement ? document.currentScript.dataset.hubUrl : null;
    const tokenUrl = document.currentScript instanceof HTMLScriptElement ? document.currentScript.dataset.tokenUrl : null;
    const regions = /** @type {NodeListOf<HTMLElement>} */ (
        document.querySelectorAll("[data-live-url][data-live-event][data-live-subscribe]")
    );
    if (!signalR || !hubUrl || !regions.length) {
        return;
    }

    const deleteDialog = document.querySelector("dialog[data-admin-delete-dialog]");
    const connection = new signalR.HubConnectionBuilder()
        .withUrl(hubUrl, {
            accessTokenFactory: async () => {
                if (!tokenUrl) {
                    return "";
                }
                const response = await fetch(tokenUrl, { credentials: "same-origin", cache: "no-store", redirect: "error" });
                if (!response.ok) {
                    throw new Error("Sign in again to receive live updates.");
                }
                const data = await response.json();
                return data.token;
            }
        })
        .withAutomaticReconnect()
        .build();
    let submitting = false;
    let retryTimer = 0;

    const subscriptions = Array.from(regions, element => {
        const { liveUrl, liveEvent, liveSubscribe, liveProductId } = element.dataset;
        if (!liveUrl || !liveEvent || !liveSubscribe) {
            return null;
        }

        let pending = false;
        let refreshing = false;
        const canRefresh = () => !submitting && !deleteDialog?.hasAttribute("open")
            && !element.hasAttribute("data-live-busy")
            && !element.contains(document.activeElement)
            && !element.querySelector("details[open]");

        const refresh = async () => {
            if (refreshing) {
                return;
            }

            refreshing = true;
            try {
                while (pending && canRefresh()) {
                    pending = false;
                    try {
                        const response = await fetch(liveUrl, { cache: "no-store", redirect: "error" });
                        if (!response.ok) {
                            throw new Error(`Live update returned HTTP ${response.status}.`);
                        }

                        const html = await response.text();
                        if (!canRefresh()) {
                            pending = true;
                            break;
                        }
                        element.innerHTML = html;
                    } catch (error) {
                        console.warn("Could not refresh a live section.", error);
                    }
                }
            } finally {
                refreshing = false;
            }
        };

        const requestRefresh = () => {
            pending = true;
            void refresh();
        };

        connection.on(liveEvent, requestRefresh);
        element.addEventListener("focusout", () => queueMicrotask(refresh));
        element.addEventListener("toggle", refresh, true);
        element.addEventListener("live-region-ready", () => queueMicrotask(refresh));
        deleteDialog?.addEventListener("close", refresh);
        return async () => {
            const args = liveProductId ? [Number(liveProductId)] : [];
            await connection.invoke(liveSubscribe, ...args);
            requestRefresh();
        };
    });

    const connectAndSubscribe = async () => {
        window.clearTimeout(retryTimer);
        try {
            if (connection.state === signalR.HubConnectionState.Disconnected) {
                await connection.start();
            }
            if (connection.state === signalR.HubConnectionState.Connected) {
                await Promise.all(subscriptions.map(subscribe => subscribe?.()));
            }
        } catch (error) {
            console.warn("Could not subscribe to live updates.", error);
            scheduleRetry();
        }
    };

    const scheduleRetry = () => {
        window.clearTimeout(retryTimer);
        retryTimer = window.setTimeout(connectAndSubscribe, 5000);
    };

    document.addEventListener("submit", event => {
        if (!event.defaultPrevented && event.target instanceof HTMLFormElement && event.target.method === "post") {
            submitting = true;
        }
    });
    window.addEventListener("pageshow", event => {
        if (event.persisted) {
            submitting = false;
            void connectAndSubscribe();
        }
    });

    connection.onreconnected(connectAndSubscribe);
    connection.onclose(scheduleRetry);
    void connectAndSubscribe();
})();
