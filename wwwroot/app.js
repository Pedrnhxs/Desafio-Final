const state = {
    token: localStorage.getItem("sprint3_token") || "",
    role: localStorage.getItem("sprint3_role") || "",
    email: localStorage.getItem("sprint3_email") || "",
    alunos: [],
    professores: [],
    disciplinas: [],
    notas: [],
    profilePhoto: localStorage.getItem("sprint3_profile_photo") || ""
};

const endpoints = {
    alunos: "/api/Aluno",
    professores: "/api/Professor",
    disciplinas: "/api/Disciplina",
    notas: "/api/Nota",
    login: "/api/Auth/login"
};

const pageTitles = {
    dashboard: "Dashboard",
    alunos: "Alunos",
    professores: "Professores",
    disciplinas: "Disciplinas",
    notas: "Notas",
    agradecimentos: "Agradecimentos"
};

const deleteTypes = {
    aluno: { collection: "alunos", label: "aluno", find: () => state.alunos },
    professor: { collection: "professores", label: "professor", find: () => state.professores },
    disciplina: { collection: "disciplinas", label: "disciplina", find: () => state.disciplinas },
    nota: { collection: "notas", label: "nota", find: () => state.notas }
};

const $ = selector => document.querySelector(selector);
const $$ = selector => Array.from(document.querySelectorAll(selector));

function authHeaders() {
    const headers = { "Content-Type": "application/json" };
    if (state.token) headers.Authorization = `Bearer ${state.token}`;
    return headers;
}

async function request(url, options = {}) {
    const response = await fetch(url, {
        ...options,
        headers: { ...authHeaders(), ...(options.headers || {}) }
    });

    if (response.status === 204) return null;

    const text = await response.text();
    let data = null;

    if (text) {
        try { data = JSON.parse(text); }
        catch { data = text; }
    }

    if (!response.ok) {
        const message = data?.mensagem || data?.message || data?.title || `Erro ${response.status}`;
        throw new Error(message);
    }

    return data;
}

function escapeHtml(value) {
    return String(value ?? "")
        .replaceAll("&", "&amp;")
        .replaceAll("<", "&lt;")
        .replaceAll(">", "&gt;")
        .replaceAll('"', "&quot;")
        .replaceAll("'", "&#039;");
}

function getRoleFromToken(token) {
    try {
        const payload = JSON.parse(atob(token.split(".")[1].replace(/-/g, "+").replace(/_/g, "/")));
        return payload["http://schemas.microsoft.com/ws/2008/06/identity/claims/role"] || payload.role || "";
    } catch {
        return "";
    }
}

function showAlert(message, type = "success") {
    const alertBox = $("#alertBox");
    alertBox.textContent = message;
    alertBox.className = `alert ${type}`;

    clearTimeout(showAlert.timer);
    showAlert.timer = setTimeout(() => alertBox.classList.add("hidden"), 4500);
}

function isAdmin() {
    return state.role === "Admin";
}

function isValidLoginEmail(email) {
    return email === "admin@sprint3.com" || /^[A-Za-z0-9._%+-]+@gmail\.com$/i.test(email);
}

function isValidCommonEmail(email) {
    return /^[A-Za-z0-9._%+-]+@gmail\.com$/i.test(email);
}

function canManageAcademic() {
    return state.role === "Admin" || state.role === "Professor";
}

function requireLoginMessage() {
    if (!state.token) showAlert("Faça login para carregar os dados da API.", "error");
}

function renderAuth() {
    const authInfo = $("#authInfo");
    const logoutButton = $("#logoutButton");
    const apiStatus = $("#apiStatus");
    const userNameHeader = $("#userNameHeader");
    const sideName = $("#sideName");
    const sideEmail = $("#sideEmail");

    if (state.token) {
        const role = state.role || "Usuário";
        authInfo.innerHTML = `Logado como <strong>${escapeHtml(role)}</strong><br>${escapeHtml(state.email)}`;
        authInfo.classList.remove("muted");
        logoutButton.classList.remove("hidden");
        apiStatus.textContent = role.toUpperCase();
        userNameHeader.textContent = state.email.toUpperCase();
        sideName.textContent = state.email.toUpperCase();
        sideEmail.textContent = state.email;
    } else {
        authInfo.textContent = "Não autenticado.";
        authInfo.classList.add("muted");
        logoutButton.classList.add("hidden");
        apiStatus.textContent = "Não autenticado";
        userNameHeader.textContent = "USUÁRIO NÃO AUTENTICADO";
        sideName.textContent = "SISTEMA ACADÊMICO";
        sideEmail.textContent = "-";
    }

    renderProfilePhoto();
    renderPermissions();
}

function renderPermissions() {
    $$(".permission-admin").forEach(element => element.classList.toggle("hidden", !isAdmin()));
    $$(".permission-professor").forEach(element => element.classList.toggle("hidden", !canManageAcademic()));

    $$('[data-readonly="admin"]').forEach(element => element.classList.toggle("hidden", isAdmin()));
    $$('[data-readonly="professor"]').forEach(element => element.classList.toggle("hidden", canManageAcademic()));
}

function setPage(page) {
    $$(".nav-item").forEach(button => button.classList.toggle("active", button.dataset.page === page));
    $$(".page").forEach(section => section.classList.toggle("active", section.id === page));
    const pageTitle = $("#pageTitle");
    if (pageTitle) pageTitle.textContent = pageTitles[page] || "Sprint3";

    if (!state.token) {
        requireLoginMessage();
        return;
    }

    if (page === "dashboard") loadDashboard();
    if (page === "alunos") loadAlunos();
    if (page === "professores") loadProfessores();
    if (page === "disciplinas") loadDisciplinas();
    if (page === "notas") loadNotas();
}

async function login(email, senha) {
    email = email.trim().toLowerCase();

    if (!isValidLoginEmail(email)) {
        throw new Error("Use admin@sprint3.com para administrador ou um e-mail terminado em @gmail.com para os demais usuários.");
    }

    const data = await request(endpoints.login, {
        method: "POST",
        body: JSON.stringify({ email, senha })
    });

    state.token = data.token;
    state.email = email;
    state.role = getRoleFromToken(data.token);

    localStorage.setItem("sprint3_token", state.token);
    localStorage.setItem("sprint3_email", state.email);
    localStorage.setItem("sprint3_role", state.role);

    renderAuth();
    showAlert("Login realizado com sucesso.");
    await loadAll();
}

function logout() {
    state.token = "";
    state.email = "";
    state.role = "";
    state.alunos = [];
    state.professores = [];
    state.disciplinas = [];
    state.notas = [];

    localStorage.removeItem("sprint3_token");
    localStorage.removeItem("sprint3_email");
    localStorage.removeItem("sprint3_role");

    renderAuth();
    renderAllTables();
    renderDashboard();
    showAlert("Você saiu do sistema.");
}

async function loadAll() {
    await Promise.allSettled([
        loadAlunos(false),
        loadProfessores(false),
        loadDisciplinas(false),
        loadNotas(false)
    ]);

    renderDashboard();
    renderSelects();
}

async function loadDashboard() {
    await loadAll();
}

async function loadAlunos(showMessage = true) {
    try {
        state.alunos = await request(endpoints.alunos);
        renderAlunos();
        renderDashboard();
        renderSelects();
    } catch (error) {
        state.alunos = [];
        renderAlunos();
        if (showMessage) showAlert(`Erro ao carregar alunos: ${error.message}`, "error");
    }
}

async function loadProfessores(showMessage = true) {
    try {
        state.professores = await request(endpoints.professores);
        renderProfessores();
        renderDashboard();
        renderSelects();
    } catch (error) {
        state.professores = [];
        renderProfessores();
        if (showMessage) showAlert(`Erro ao carregar professores: ${error.message}`, "error");
    }
}

async function loadDisciplinas(showMessage = true) {
    try {
        state.disciplinas = await request(endpoints.disciplinas);
        renderDisciplinas();
        renderDashboard();
        renderSelects();
    } catch (error) {
        state.disciplinas = [];
        renderDisciplinas();
        if (showMessage) showAlert(`Erro ao carregar disciplinas: ${error.message}`, "error");
    }
}

async function loadNotas(showMessage = true) {
    try {
        state.notas = await request(endpoints.notas);
        renderNotas();
        renderDashboard();
    } catch (error) {
        state.notas = [];
        renderNotas();
        if (showMessage) showAlert(`Erro ao carregar notas: ${error.message}`, "error");
    }
}

function renderDashboard() {
    $("#countAlunos").textContent = `${state.alunos.length} registros`;
    $("#countProfessores").textContent = `${state.professores.length} registros`;
    $("#countDisciplinas").textContent = `${state.disciplinas.length} registros`;
    $("#countNotas").textContent = `${state.notas.length} registros`;
}

function renderAllTables() {
    renderAlunos();
    renderProfessores();
    renderDisciplinas();
    renderNotas();
    renderSelects();
}

function formatList(items) {
    if (!items || items.length === 0) return "-";
    return items.map(escapeHtml).join(", ");
}

function situationClass(situacao) {
    const normalized = String(situacao || "").toLowerCase();
    if (normalized.includes("aprov")) return "success";
    if (normalized.includes("reprov")) return "danger";
    return "warning";
}

function renderAlunos() {
    const search = $("#buscaAluno")?.value?.toLowerCase() || "";
    const alunos = state.alunos.filter(aluno => aluno.nome?.toLowerCase().includes(search));
    const tbody = $("#alunosTable");

    tbody.innerHTML = alunos.map(aluno => `
        <tr>
            <td>${aluno.id}</td>
            <td><strong>${escapeHtml(aluno.nome)}</strong></td>
            <td>${escapeHtml(aluno.email)}</td>
            <td>${formatList(aluno.notas)}</td>
            <td>${Number(aluno.media ?? 0).toFixed(2)}</td>
            <td><span class="tag ${situationClass(aluno.situacao)}">${escapeHtml(aluno.situacao || "-")}</span></td>
            <td>${renderActions("aluno", aluno.id, isAdmin())}</td>
        </tr>
    `).join("") || emptyRow(7, "Nenhum aluno encontrado.");
}

function renderProfessores() {
    const tbody = $("#professoresTable");
    tbody.innerHTML = state.professores.map(professor => `
        <tr>
            <td>${professor.id}</td>
            <td><strong>${escapeHtml(professor.nome)}</strong></td>
            <td>${escapeHtml(professor.email)}</td>
            <td>${formatList(professor.disciplinas)}</td>
            <td>${renderActions("professor", professor.id, isAdmin())}</td>
        </tr>
    `).join("") || emptyRow(5, "Nenhum professor encontrado.");
}

function renderDisciplinas() {
    const tbody = $("#disciplinasTable");
    tbody.innerHTML = state.disciplinas.map(disciplina => `
        <tr>
            <td>${disciplina.id}</td>
            <td><strong>${escapeHtml(disciplina.nome)}</strong></td>
            <td>${escapeHtml(disciplina.professorNome)} <span class="muted">#${disciplina.professorId}</span></td>
            <td>${renderActions("disciplina", disciplina.id, canManageAcademic())}</td>
        </tr>
    `).join("") || emptyRow(4, "Nenhuma disciplina encontrada.");
}

function renderNotas() {
    const tbody = $("#notasTable");
    tbody.innerHTML = state.notas.map(nota => `
        <tr>
            <td>${nota.id}</td>
            <td>${escapeHtml(nota.alunoNome)} <span class="muted">#${nota.alunoId}</span></td>
            <td>${escapeHtml(nota.disciplinaNome)} <span class="muted">#${nota.disciplinaId}</span></td>
            <td><span class="tag">${Number(nota.valor).toFixed(1)}</span></td>
            <td>${renderActions("nota", nota.id, canManageAcademic())}</td>
        </tr>
    `).join("") || emptyRow(5, "Nenhuma nota encontrada.");
}

function renderActions(type, id, enabled) {
    if (!enabled) return "<span class='muted'>Sem permissão</span>";
    return `
        <div class="row-actions">
            <button type="button" class="btn secondary" data-edit="${type}" data-id="${id}">Editar</button>
            <button type="button" class="btn danger" data-delete="${type}" data-id="${id}">Excluir</button>
        </div>
    `;
}

function emptyRow(colspan, message) {
    return `<tr><td colspan="${colspan}" class="muted">${escapeHtml(message)}</td></tr>`;
}

function renderSelects() {
    const professorOptions = '<option value="">Selecione um professor</option>' +
        state.professores.map(p => `<option value="${p.id}">${escapeHtml(p.nome)} - #${p.id}</option>`).join("");

    const alunoOptions = '<option value="">Selecione um aluno</option>' +
        state.alunos.map(a => `<option value="${a.id}">${escapeHtml(a.nome)} - #${a.id}</option>`).join("");

    const disciplinaOptions = '<option value="">Selecione uma disciplina</option>' +
        state.disciplinas.map(d => `<option value="${d.id}">${escapeHtml(d.nome)} - #${d.id}</option>`).join("");

    $("#disciplinaProfessorId").innerHTML = professorOptions;
    $("#notaAlunoId").innerHTML = alunoOptions;
    $("#notaDisciplinaId").innerHTML = disciplinaOptions;
}

function clearForm(formId) {
    const form = $(`#${formId}`);
    form.reset();
    form.querySelectorAll("input[type='hidden']").forEach(input => input.value = "");
}

async function submitAluno(event) {
    event.preventDefault();
    const id = $("#alunoId").value;
    const email = $("#alunoEmail").value.trim().toLowerCase();

    if (!isValidCommonEmail(email)) {
        showAlert("O e-mail do aluno deve terminar em @gmail.com.", "error");
        return;
    }

    const body = {
        nome: $("#alunoNome").value.trim(),
        email
    };

    const saved = await saveEntity("alunos", id, body, "Aluno salvo com sucesso.");
    if (saved) {
        clearForm("alunoForm");
        await loadAlunos();
    }
}

async function submitProfessor(event) {
    event.preventDefault();
    const id = $("#professorId").value;
    const email = $("#professorEmail").value.trim().toLowerCase();

    if (!isValidCommonEmail(email)) {
        showAlert("O e-mail do professor deve terminar em @gmail.com.", "error");
        return;
    }

    const body = {
        nome: $("#professorNome").value.trim(),
        email
    };

    const saved = await saveEntity("professores", id, body, "Professor salvo com sucesso.");
    if (saved) {
        clearForm("professorForm");
        await loadProfessores();
        await loadDisciplinas(false);
    }
}

async function submitDisciplina(event) {
    event.preventDefault();
    const id = $("#disciplinaId").value;
    const body = {
        nome: $("#disciplinaNome").value.trim(),
        professorId: Number($("#disciplinaProfessorId").value)
    };

    const saved = await saveEntity("disciplinas", id, body, "Disciplina salva com sucesso.");
    if (saved) {
        clearForm("disciplinaForm");
        await loadDisciplinas();
        await loadProfessores(false);
    }
}

async function submitNota(event) {
    event.preventDefault();
    const id = $("#notaId").value;
    const body = {
        valor: Number($("#notaValor").value),
        alunoId: Number($("#notaAlunoId").value),
        disciplinaId: Number($("#notaDisciplinaId").value)
    };

    const saved = await saveEntity("notas", id, body, "Nota salva com sucesso.");
    if (saved) {
        clearForm("notaForm");
        await loadNotas();
        await loadAlunos(false);
    }
}

async function saveEntity(collection, id, body, message) {
    try {
        await request(id ? `${endpoints[collection]}/${id}` : endpoints[collection], {
            method: id ? "PUT" : "POST",
            body: JSON.stringify(body)
        });
        showAlert(message);
        return true;
    } catch (error) {
        showAlert(error.message, "error");
        return false;
    }
}

function getDeleteItemDescription(type, id) {
    const config = deleteTypes[type];
    const item = config?.find().find(entry => entry.id === Number(id));

    if (!item) return `${config?.label || "registro"} #${id}`;
    if (type === "nota") return `Nota #${item.id}: ${item.alunoNome} - ${item.disciplinaNome} (${Number(item.valor).toFixed(1)})`;

    return `${config.label} #${item.id}: ${item.nome}`;
}

function confirmDelete(type, id) {
    const config = deleteTypes[type];
    const modal = $("#deleteModal");
    const title = $("#deleteModalTitle");
    const text = $("#deleteModalText");
    const item = $("#deleteModalItem");
    const cancelButton = $("#cancelDeleteButton");
    const confirmButton = $("#confirmDeleteButton");

    if (!modal || !title || !text || !item || !cancelButton || !confirmButton) return Promise.resolve(false);

    title.textContent = "Confirmar exclus\u00e3o";
    text.textContent = `Tem certeza que deseja excluir este ${config?.label || "registro"}? Essa a\u00e7\u00e3o n\u00e3o pode ser desfeita.`;
    item.textContent = getDeleteItemDescription(type, id);
    modal.classList.remove("hidden");
    confirmButton.focus();

    return new Promise(resolve => {
        const close = confirmed => {
            modal.classList.add("hidden");
            confirmButton.removeEventListener("click", onConfirm);
            cancelButton.removeEventListener("click", onCancel);
            modal.removeEventListener("click", onBackdrop);
            document.removeEventListener("keydown", onKeydown);
            resolve(confirmed);
        };
        const onConfirm = () => close(true);
        const onCancel = () => close(false);
        const onBackdrop = event => {
            if (event.target === modal) close(false);
        };
        const onKeydown = event => {
            if (event.key === "Escape") close(false);
        };

        confirmButton.addEventListener("click", onConfirm);
        cancelButton.addEventListener("click", onCancel);
        modal.addEventListener("click", onBackdrop);
        document.addEventListener("keydown", onKeydown);
    });
}

async function deleteEntity(type, id) {
    const config = deleteTypes[type];
    if (!config || !await confirmDelete(type, id)) return;

    try {
        await request(`${endpoints[config.collection]}/${id}`, { method: "DELETE" });
        showAlert("Registro excluído com sucesso.");
        await loadAll();
    } catch (error) {
        showAlert(error.message, "error");
    }
}

async function refreshCollection(collection) {
    if (!state.token) {
        requireLoginMessage();
        return;
    }

    if (collection === "all") await loadAll();
    if (collection === "alunos") await loadAlunos();
    if (collection === "professores") await loadProfessores();
    if (collection === "disciplinas") await loadDisciplinas();
    if (collection === "notas") await loadNotas();
}

function editEntity(type, id) {
    if (type === "aluno") {
        const item = state.alunos.find(x => x.id === Number(id));
        if (!item) return;
        $("#alunoId").value = item.id;
        $("#alunoNome").value = item.nome;
        $("#alunoEmail").value = item.email;
        setPage("alunos");
    }

    if (type === "professor") {
        const item = state.professores.find(x => x.id === Number(id));
        if (!item) return;
        $("#professorId").value = item.id;
        $("#professorNome").value = item.nome;
        $("#professorEmail").value = item.email;
        setPage("professores");
    }

    if (type === "disciplina") {
        const item = state.disciplinas.find(x => x.id === Number(id));
        if (!item) return;
        $("#disciplinaId").value = item.id;
        $("#disciplinaNome").value = item.nome;
        $("#disciplinaProfessorId").value = item.professorId;
        setPage("disciplinas");
    }

    if (type === "nota") {
        const item = state.notas.find(x => x.id === Number(id));
        if (!item) return;
        $("#notaId").value = item.id;
        $("#notaAlunoId").value = item.alunoId;
        $("#notaDisciplinaId").value = item.disciplinaId;
        $("#notaValor").value = item.valor;
        setPage("notas");
    }
}

function setupProfilePhoto() {
    const input = $("#profilePhotoInput");
    if (!input) return;

    input.addEventListener("change", event => {
        const file = event.target.files?.[0];
        if (!file) return;

        if (!file.type.startsWith("image/")) {
            showAlert("Selecione um arquivo de imagem válido.", "error");
            return;
        }

        const reader = new FileReader();
        reader.onload = () => {
            state.profilePhoto = String(reader.result);
            localStorage.setItem("sprint3_profile_photo", state.profilePhoto);
            renderProfilePhoto();
            showAlert("Foto aplicada com sucesso.");
        };
        reader.readAsDataURL(file);
    });
}

function renderProfilePhoto() {
    const wrapper = $(".photo-upload");
    const image = $("#profilePhoto");
    if (!wrapper || !image) return;

    if (state.profilePhoto) {
        image.src = state.profilePhoto;
        wrapper.classList.add("has-image");
    } else {
        image.removeAttribute("src");
        wrapper.classList.remove("has-image");
    }
}

function setupEvents() {
    setupProfilePhoto();
    $$(".nav-item, [data-page]").forEach(button => button.addEventListener("click", () => setPage(button.dataset.page)));
    setupThanksReveal();

    $("#loginForm").addEventListener("submit", async event => {
        event.preventDefault();
        try {
            await login($("#loginEmail").value.trim(), $("#loginSenha").value);
        } catch (error) {
            showAlert(error.message, "error");
        }
    });

    $$(".quick-logins button").forEach(button => {
        button.addEventListener("click", () => {
            $("#loginEmail").value = button.dataset.email;
            $("#loginSenha").value = "123456";
        });
    });

    $("#logoutButton").addEventListener("click", logout);
    $("#alunoForm").addEventListener("submit", submitAluno);
    $("#professorForm").addEventListener("submit", submitProfessor);
    $("#disciplinaForm").addEventListener("submit", submitDisciplina);
    $("#notaForm").addEventListener("submit", submitNota);
    $("#buscaAluno").addEventListener("input", renderAlunos);

    $$('[data-clear]').forEach(button => button.addEventListener("click", () => clearForm(button.dataset.clear)));
    $$('[data-refresh]').forEach(button => button.addEventListener("click", () => refreshCollection(button.dataset.refresh)));

    document.addEventListener("click", event => {
        const editButton = event.target.closest("[data-edit]");
        const deleteButton = event.target.closest("[data-delete]");

        if (editButton) editEntity(editButton.dataset.edit, editButton.dataset.id);
        if (deleteButton) deleteEntity(deleteButton.dataset.delete, deleteButton.dataset.id);
    });
}

function setupThanksReveal() {
    const images = $$(".thanks-image");
    if (!images.length) return;

    if (!("IntersectionObserver" in window)) {
        images.forEach(image => image.classList.add("visible"));
        return;
    }

    const observer = new IntersectionObserver(entries => {
        entries.forEach(entry => {
            if (entry.isIntersecting) {
                entry.target.classList.add("visible");
                observer.unobserve(entry.target);
            }
        });
    }, { threshold: 0.25 });

    images.forEach(image => observer.observe(image));
}

async function init() {
    setupEvents();
    renderAuth();
    renderAllTables();

    if (!state.token) {
        requireLoginMessage();
        return;
    }

    await loadAll();
}

init();
