const API_URL = "http://localhost:50586/api/Reservations";

// 1. STATO DELL'APPLICAZIONE (Single Source of Truth)
const state = {
    currentView: "list", // "list" oppure "create"
    reservations: [],
    loading: false,
    feedback: null // { type: "error" | "success", message: string }
};

// Aggiorna lo stato e ridisegna automaticamente la pagina
function setState(partialState) {
    Object.assign(state, partialState);
    render();
}

// 2. LIVELLO API (Comunica via JSON con il tuo Backend C#)
const api = {
    async request(url, options = {}) {
        const response = await fetch(url, {
            headers: { "Content-Type": "application/json" },
            ...options
        });

        const text = await response.text();
        const data = text ? JSON.parse(text) : null;

        if (!response.ok) {
            // Legge il messaggio di errore del tuo ProblemDetails C#
            throw new Error(data?.detail || `Errore HTTP ${response.status}`);
        }
        return data;
    },

    getAll: () => api.request(API_URL),
    create: (payload) => api.request(API_URL, { method: "POST", body: JSON.stringify(payload) }),
    confirm: (id) => api.request(`${API_URL}/${id}/confirm`, { method: "POST" }),
    cancel: (id) => api.request(`${API_URL}/${id}/cancel`, { method: "POST" }),
    delete: (id) => api.request(`${API_URL}/${id}`, { method: "DELETE" })
};

// 3. AZIONI UTENTE
async function loadReservations() {
    setState({ loading: true });
    try {
        const list = await api.getAll();
        setState({ reservations: list, loading: false });
    } catch (err) {
        setState({ loading: false, feedback: { type: "error", message: err.message } });
    }
}

async function handleCreateSubmit(event) {
    event.preventDefault(); // Blocca il ricaricamento pagina del browser!
    const formData = new FormData(event.target);

    const payload = {
        resourceId: formData.get("resourceId"),
        userId: "3fa85f64-5717-4562-b3fc-2c963f66afa6",
        startUtc: new Date(formData.get("startUtc")).toISOString(),
        endUtc: new Date(formData.get("endUtc")).toISOString(),
        totalPrice: Number(formData.get("totalPrice")),
        currency: "EUR"
    };

    try {
        await api.create(payload);
        setState({
            currentView: "list",
            feedback: { type: "success", message: "Prenotazione creata con successo!" }
        });
        await loadReservations();
    } catch (err) {
        setState({ feedback: { type: "error", message: err.message } });
    }
}

async function handleRowAction(actionFn, successMsg) {
    try {
        await actionFn();
        setState({ feedback: { type: "success", message: successMsg } });
        await loadReservations();
    } catch (err) {
        setState({ feedback: { type: "error", message: err.message } });
    }
}

// 4. RENDERER (Disegna l'HTML in base allo stato attuale)
function render() {
    const app = document.getElementById("app");

    // Date precompilate per comodità (domani ore 10:00 - 11:00)
    const tomorrow = new Date(Date.now() + 86400000);
    const defaultStart = `${tomorrow.toISOString().slice(0, 10)}T10:00`;
    const defaultEnd = `${tomorrow.toISOString().slice(0, 10)}T11:00`;

    app.innerHTML = `
        <div class="container">
            <header>
                <h1>Smart Coworking</h1>
                <nav>
                    <button class="${state.currentView === 'list' ? 'active' : ''}" onclick="setState({ currentView: 'list', feedback: null })">
                        Prenotazioni (${state.reservations.length})
                    </button>
                    <button class="${state.currentView === 'create' ? 'active' : ''}" onclick="setState({ currentView: 'create', feedback: null })">
                        + Nuova Prenotazione
                    </button>
                </nav>
            </header>

            ${state.feedback ? `
                <div class="alert ${state.feedback.type}">
                    <span>${state.feedback.message}</span>
                    <button onclick="setState({ feedback: null })" style="background:none;border:none;cursor:pointer;font-weight:bold;">✕</button>
                </div>
            ` : ""}

            ${state.currentView === "create" ? `
                <div class="card">
                    <h2>Nuova Prenotazione</h2>
                    <form id="createForm">
                        <label>Sala Riunioni
                            <select name="resourceId">
                                <option value="11111111-1111-1111-1111-111111111111">Sala Galileo (Piano 1)</option>
                                <option value="22222222-2222-2222-2222-222222222222">Sala Leonardo (Piano 2)</option>
                            </select>
                        </label>
                        <label>Inizio
                            <input type="datetime-local" name="startUtc" value="${defaultStart}" required />
                        </label>
                        <label>Fine
                            <input type="datetime-local" name="endUtc" value="${defaultEnd}" required />
                        </label>
                        <label>Prezzo (€)
                            <input type="number" name="totalPrice" value="40" min="1" required />
                        </label>
                        <button type="submit" class="primary">Prenota Ora</button>
                    </form>
                </div>
            ` : `
                <div class="card">
                    <div style="display:flex; justify-content:space-between; align-items:center;">
                        <h2>Elenco Prenotazioni</h2>
                        <button onclick="loadReservations()">Aggiorna</button>
                    </div>
                    ${state.loading ? `<p>Caricamento...</p>` : `
                        <table>
                            <thead>
                                <tr>
                                    <th>Inizio</th>
                                    <th>Fine</th>
                                    <th>Prezzo</th>
                                    <th>Penale</th>
                                    <th>Stato</th>
                                    <th>Azioni</th>
                                </tr>
                            </thead>
                            <tbody>
                                ${state.reservations.length === 0 ? `
                                    <tr><td colspan="6" style="text-align:center;">Nessuna prenotazione trovata.</td></tr>
                                ` : state.reservations.map(r => `
                                    <tr>
                                        <td>${new Date(r.startUtc).toLocaleString()}</td>
                                        <td>${new Date(r.endUtc).toLocaleString()}</td>
                                        <td>${r.totalPrice} ${r.currency}</td>
                                        <td>${r.penaltyAmount} ${r.currency}</td>
                                        <td><span class="badge ${r.status}">${r.status}</span></td>
                                        <td>
                                            <button class="confirm" onclick="handleRowAction(() => api.confirm('${r.id}'), 'Prenotazione confermata!')"
                                                ${r.status !== 'Pending' ? 'disabled' : ''}>Conferma</button>
                                            <button class="cancel" onclick="handleRowAction(() => api.cancel('${r.id}'), 'Prenotazione cancellata!')"
                                                ${r.status === 'Cancelled' ? 'disabled' : ''}>Cancella</button>
                                            <button class="delete" onclick="handleRowAction(() => api.delete('${r.id}'), 'Eliminata dal sistema')">Elimina</button>
                                        </td>
                                    </tr>
                                `).join("")}
                            </tbody>
                        </table>
                    `}
                </div>
            `}
        </div>
    `;

    // Collega l'evento submit se siamo nella vista di creazione
    const form = document.getElementById("createForm");
    if (form) form.addEventListener("submit", handleCreateSubmit);
}

// Avvio iniziale
loadReservations();