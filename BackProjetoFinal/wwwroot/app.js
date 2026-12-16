const API_BASE_URL = "https://localhost:7157";

let todosIngredientes = [];
let todosPratos = [];
let todosGrupos = [];
let todasRefeicoes = [];
let pratoEmMontagem = [];
let todasObservacoesAdmin = [];
let observacoesDoCliente = []; // Armazena { ingredientesId, observacaoQuantidade }
let todosClientes = [];

// =========================================================
// SISTEMA DE POP-UPS (SUBSTITUI ALERT E CONFIRM NATIVOS)
// =========================================================
function mostrarPopup(mensagem, tipo = "info", titulo = "") {
    // Detecta automaticamente sucesso ou erro caso o tipo não seja informado explicitamente
    const msgLimpa = String(mensagem).replace(/^✅\s*|^🥗\s*/g, "");
    if (tipo === "auto") {
        if (mensagem.includes("✅") || mensagem.includes("🥗") || mensagem.toLowerCase().includes("sucesso")) {
            tipo = "success";
        } else if (mensagem.toLowerCase().includes("erro") || mensagem.toLowerCase().includes("inválido") || mensagem.toLowerCase().includes("não foi possível")) {
            tipo = "error";
        } else {
            tipo = "warning";
        }
    }

    const titulosPadrao = {
        success: "Sucesso!",
        error: "Ops! Algo deu errado",
        warning: "Atenção",
        info: "Aviso"
    };

    return Swal.fire({
        icon: tipo,
        title: titulo || titulosPadrao[tipo] || "Aviso",
        text: msgLimpa,
        confirmButtonText: "OK",
        confirmButtonColor: "#2d6a4f", // Verde escuro padrão do sistema
        customClass: {
            popup: "rounded-4 shadow"
        }
    });
}

async function confirmarAcao(mensagem, titulo = "Tem certeza?") {
    const resultado = await Swal.fire({
        icon: "question",
        title: titulo,
        text: mensagem,
        showCancelButton: true,
        confirmButtonText: "Sim, confirmar",
        cancelButtonText: "Cancelar",
        confirmButtonColor: "#dc3545",
        cancelButtonColor: "#6c757d",
        reverseButtons: true,
        customClass: {
            popup: "rounded-4 shadow"
        }
    });
    return resultado.isConfirmed;
}

document.addEventListener("DOMContentLoaded", () => {
    atualizarInterfacePorPerfil();
    carregarFeedInstagram();
});

// =========================================================
// AUTENTICAÇÃO E CONTROLE DE PERFIL (ADMIN vs CLIENTE)
// =========================================================
function getAuthData() {
    return {
        token: localStorage.getItem("nutri_token"),
        usuario: localStorage.getItem("nutri_usuario"),
        perfil: localStorage.getItem("nutri_perfil") // "Admin" ou "Cliente"
    };
}

function atualizarInterfacePorPerfil() {
    const { token, usuario, perfil } = getAuthData();

    const areaDeslogado = document.getElementById("area-deslogado");
    const areaLogado = document.getElementById("area-logado");
    const painelInstaAdmin = document.getElementById("painel-admin-instagram");
    const avisoNaoLogado = document.getElementById("aviso-nao-logado");
    const conteudoLogado = document.getElementById("conteudo-logado-cardapio");
    const painelAdminGestao = document.getElementById("painel-admin-gestao");

    if (token) {
        areaDeslogado.classList.add("d-none");
        areaLogado.classList.remove("d-none");
        areaLogado.classList.add("d-flex");

        document.getElementById("label-usuario-logado").innerText = usuario;
        const badge = document.getElementById("badge-perfil-logado");
        badge.innerText = perfil === "Admin" ? "Nutricionista (Admin)" : "Cliente";
        badge.className = perfil === "Admin" ? "badge bg-danger" : "badge bg-success";

        avisoNaoLogado.classList.add("d-none");
        conteudoLogado.classList.remove("d-none");

        if (perfil === "Admin") {
            painelInstaAdmin.classList.remove("d-none");
            painelAdminGestao.classList.remove("d-none");
            document.getElementById("campo-cliente-prato")?.classList.remove("d-none");
            document.getElementById("filtro-prato-cliente")?.classList.remove("d-none");
        } else {
            painelInstaAdmin.classList.add("d-none");
            painelAdminGestao.classList.add("d-none");
            document.getElementById("campo-cliente-prato")?.classList.add("d-none");
            document.getElementById("filtro-prato-cliente")?.classList.add("d-none");
        }

        carregarDadosCardapio();
    } else {
        areaDeslogado.classList.remove("d-none");
        areaLogado.classList.add("d-none");
        areaLogado.classList.remove("d-flex");

        painelInstaAdmin.classList.add("d-none");
        avisoNaoLogado.classList.remove("d-none");
        conteudoLogado.classList.add("d-none");
        painelAdminGestao.classList.add("d-none");
    }

    const navMiniAbas = document.getElementById("nav-admin-mini-abas");
    const secaoPratos = document.getElementById("secao-nutri-pratos");

    if (perfil === "Admin") {
        painelInstaAdmin.classList.remove("d-none");
        painelAdminGestao.classList.remove("d-none");
        navMiniAbas?.classList.remove("d-none");
        document.getElementById("campo-cliente-prato")?.classList.remove("d-none");
        document.getElementById("filtro-prato-cliente")?.classList.remove("d-none");
        alternarMiniAbaNutri("clientes"); // Abre na 1ª mini-aba por padrão ao logar como Admin
    } else {
        painelInstaAdmin.classList.add("d-none");
        painelAdminGestao.classList.add("d-none");
        navMiniAbas?.classList.add("d-none");
        secaoPratos?.classList.remove("d-none"); // Cliente sempre vê o montador de pratos e cardápios
        document.getElementById("campo-cliente-prato")?.classList.add("d-none");
        document.getElementById("filtro-prato-cliente")?.classList.add("d-none");
    }
}

async function fazerLogin() {
    const nomeUsuario = document.getElementById("login-usuario").value.trim();
    const senha = document.getElementById("login-senha").value.trim();

    if (!nomeUsuario || !senha) {
        mostrarPopup("Preencha usuário e senha.");
        return;
    }

    try {
        const res = await fetch(`${API_BASE_URL}/api/Auth/login`, {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({ nomeUsuario, senha })
        });

        const data = await res.json();
        if (!res.ok) throw new Error(data.erro || "Falha no login");

        localStorage.setItem("nutri_token", data.token);
        localStorage.setItem("nutri_usuario", data.usuario);
        localStorage.setItem("nutri_perfil", data.perfil);

        const modalEl = document.getElementById("modalLogin");
        bootstrap.Modal.getInstance(modalEl).hide();

        atualizarInterfacePorPerfil();
        carregarFeedInstagram();
    } catch (err) {
        mostrarPopup(`Erro: ${err.message}`);
    }
}

function fazerLogout() {
    localStorage.removeItem("nutri_token");
    localStorage.removeItem("nutri_usuario");
    localStorage.removeItem("nutri_perfil");
    pratoEmMontagem = [];
    observacoesDoCliente = [];
    todosClientes = [];
    atualizarInterfacePorPerfil();
    carregarFeedInstagram();
}

// =========================================================
// ABA 1: FEED DO INSTAGRAM
// =========================================================
async function carregarFeedInstagram() {
    const grid = document.getElementById("grid-instagram");
    const { perfil } = getAuthData();

    try {
        const res = await fetch(`${API_BASE_URL}/api/Instagram`);
        const posts = await res.json();

        if (posts.length === 0) {
            grid.innerHTML = `<div class="col-12"><div class="alert alert-light border text-center">Nenhuma publicação no feed ainda.</div></div>`;
            return;
        }

        grid.innerHTML = "";
        posts.forEach(post => {
            const btnExcluir = perfil === "Admin"
                ? `<button class="btn btn-sm btn-outline-danger" onclick="excluirPostInstagram(${post.id})" title="Excluir publicação"><i class="bi bi-trash"></i></button>`
                : "";
            const btnLink = post.linkInstagram
                ? `<a href="${post.linkInstagram}" target="_blank" class="btn btn-sm btn-outline-success"><i class="bi bi-instagram me-1"></i>Ver no Instagram</a>`
                : "";

            const temAcoes = btnLink || btnExcluir;
            const rodapeEmbed = temAcoes
                ? `<div class="card-footer bg-white d-flex justify-content-center align-items-center gap-2">${btnLink}${btnExcluir}</div>`
                : "";
            const rodapeCard = temAcoes
                ? `<div class="d-flex justify-content-center align-items-center gap-2 pt-2 border-top">${btnLink}${btnExcluir}</div>`
                : "";

            if (!post.imagemUrl && post.linkInstagram) {
                const linkLimpo = post.linkInstagram.split("?")[0];
                const legendaOpcional = post.legenda ? `<p class="card-text px-3 pt-3 mb-1">${post.legenda}</p>` : "";

                grid.innerHTML += `
                    <div class="col">
                        <div class="card card-custom">
                            ${legendaOpcional}
                            <div class="card-body p-2 d-flex justify-content-center align-items-center overflow-hidden">
                                <blockquote class="instagram-media" data-instgrm-permalink="${linkLimpo}" data-instgrm-version="14" style="width:100%; margin:0;"></blockquote>
                            </div>
                            ${rodapeEmbed}
                        </div>
                    </div>
                `;
            } else {
                const imgHtml = post.imagemUrl
                    ? `<img src="${post.imagemUrl}" class="card-img-top insta-img" alt="Post" onerror="this.src='https://placehold.co/600x400?text=Nutrição'">`
                    : "";
                const legendaHtml = post.legenda
                    ? `<p class="card-text ${temAcoes ? 'mb-3' : 'mb-0'}">${post.legenda}</p>`
                    : "";

                grid.innerHTML += `
                    <div class="col">
                        <div class="card card-custom">
                            ${imgHtml}
                            <div class="card-body">
                                ${legendaHtml}
                                ${rodapeCard}
                            </div>
                        </div>
                    </div>
                `;
            }
        });

        if (window.instgrm) {
            window.instgrm.Embeds.process();
        }
    } catch (err) {
        grid.innerHTML = `<div class="col-12"><div class="alert alert-danger">Erro ao carregar feed do Instagram.</div></div>`;
    }
}

async function publicarPostInstagram() {
    const { token } = getAuthData();
    const imagemUrl = document.getElementById("insta-img-url").value.trim();
    const legenda = document.getElementById("insta-legenda").value.trim();
    const linkInstagram = document.getElementById("insta-link").value.trim();

    if (!imagemUrl && !legenda && !linkInstagram) {
        mostrarPopup("Preencha ao menos um campo (Link do Instagram, URL da imagem ou Legenda)!");
        return;
    }

    try {
        const res = await fetch(`${API_BASE_URL}/api/Instagram`, {
            method: "POST",
            headers: {
                "Content-Type": "application/json",
                "Authorization": `Bearer ${token}`
            },
            body: JSON.stringify({
                imagemUrl: imagemUrl || null,
                legenda: legenda || null,
                linkInstagram: linkInstagram || null
            })
        });

        const data = await res.json();
        if (!res.ok) throw new Error(data.erro || "Apenas a nutricionista (Admin) pode publicar.");

        document.getElementById("insta-img-url").value = "";
        document.getElementById("insta-legenda").value = "";
        document.getElementById("insta-link").value = "";
        carregarFeedInstagram();
    } catch (err) {
        mostrarPopup(err.message);
    }
}

async function excluirPostInstagram(id) {
    if (!(await confirmarAcao("Deseja remover esta publicação do feed?", "Remover publicação?"))) return;
    const { token } = getAuthData();

    await fetch(`${API_BASE_URL}/api/Instagram/${id}`, {
        method: "DELETE",
        headers: { "Authorization": `Bearer ${token}` }
    });
    carregarFeedInstagram();
}

// =========================================================
// ABA 2: FUNÇÕES EXCLUSIVAS DO ADMIN (CLIENTES E ALIMENTOS)
// =========================================================
async function registrarCliente() {
    const { token } = getAuthData();
    const nomeUsuario = document.getElementById("novo-cliente-user").value.trim();
    const senha = document.getElementById("novo-cliente-senha").value.trim();

    if (!nomeUsuario || !senha) return mostrarPopup("Informe usuário e senha do cliente.");

    try {
        const res = await fetch(`${API_BASE_URL}/api/Auth/registrar`, {
            method: "POST",
            headers: {
                "Content-Type": "application/json",
                "Authorization": `Bearer ${token}`
            },
            body: JSON.stringify({ nomeUsuario, senha, perfil: "Cliente" })
        });

        const data = await res.json();
        if (!res.ok) throw new Error(data.erro || "Erro ao registrar cliente.");

        mostrarPopup(`✅ Cliente "${nomeUsuario}" registrado com sucesso!`);
        document.getElementById("novo-cliente-user").value = "";
        document.getElementById("novo-cliente-senha").value = "";
        carregarDadosCardapio(); // Atualiza o select de clientes automaticamente
    } catch (err) {
        mostrarPopup(err.message);
    }
}

async function cadastrarGrupo() {
    const { token } = getAuthData();
    const nome = document.getElementById("novo-grupo-nome").value.trim();
    if (!nome) return;

    const res = await fetch(`${API_BASE_URL}/api/Grupo`, {
        method: "POST",
        headers: { "Content-Type": "application/json", "Authorization": `Bearer ${token}` },
        body: JSON.stringify({ nome })
    });

    if (res.ok) {
        document.getElementById("novo-grupo-nome").value = "";
        carregarDadosCardapio();
    } else {
        mostrarPopup("Erro ao cadastrar grupo.");
    }
}

async function cadastrarRefeicao() {
    const { token } = getAuthData();
    const nome = document.getElementById("nova-refeicao-nome").value.trim();
    if (!nome) return;

    const res = await fetch(`${API_BASE_URL}/api/Refeicao`, {
        method: "POST",
        headers: { "Content-Type": "application/json", "Authorization": `Bearer ${token}` },
        body: JSON.stringify({ nome })
    });

    if (res.ok) {
        document.getElementById("nova-refeicao-nome").value = "";
        carregarDadosCardapio();
    } else {
        mostrarPopup("Erro ao cadastrar refeição.");
    }
}

async function cadastrarIngrediente() {
    const { token } = getAuthData();
    const nome = document.getElementById("novo-ing-nome").value.trim();
    const grupoId = parseInt(document.getElementById("select-grupo-ing").value);
    const refeicaoId = parseInt(document.getElementById("select-refeicao-ing").value);

    if (!nome || !grupoId || !refeicaoId) {
        return mostrarPopup("Preencha nome, grupo e refeição do ingrediente.");
    }

    const res = await fetch(`${API_BASE_URL}/api/Ingredientes`, {
        method: "POST",
        headers: { "Content-Type": "application/json", "Authorization": `Bearer ${token}` },
        body: JSON.stringify({ nome, grupoId, refeicaoId })
    });

    if (res.ok) {
        document.getElementById("novo-ing-nome").value = "";
        carregarDadosCardapio();
    } else {
        mostrarPopup("Erro ao cadastrar ingrediente.");
    }
}

async function salvarObservacaoCliente() {
    const { token } = getAuthData();
    const usuarioId = parseInt(document.getElementById("select-cliente-obs").value);
    const ingredientesId = parseInt(document.getElementById("select-ingrediente-obs").value);
    const observacaoQuantidade = document.getElementById("input-obs-quantidade").value.trim();

    if (!usuarioId || !ingredientesId || !observacaoQuantidade) {
        return mostrarPopup("Selecione o cliente, o ingrediente e informe a quantidade/observação.");
    }

    const res = await fetch(`${API_BASE_URL}/api/ClienteIngrediente`, {
        method: "POST",
        headers: {
            "Content-Type": "application/json",
            "Authorization": `Bearer ${token}`
        },
        body: JSON.stringify({ usuarioId, ingredientesId, observacaoQuantidade })
    });

    if (res.ok) {
        mostrarPopup("✅ Quantidade/observação salva para o cliente!");
        document.getElementById("input-obs-quantidade").value = "";
        carregarDadosCardapio(); // Atualiza a memória com a nova observação salva
    } else {
        mostrarPopup("Erro ao salvar observação.");
    }
}

// =========================================================
// ABA 2: MONTADOR DE CARDÁPIO INTERATIVO (ADMIN & CLIENTE)
// =========================================================
async function carregarDadosCardapio() {
    const { token, perfil } = getAuthData();
    try {
        const requisicoes = [
            fetch(`${API_BASE_URL}/api/Grupo`),
            fetch(`${API_BASE_URL}/api/Refeicao`),
            fetch(`${API_BASE_URL}/api/Ingredientes`),
            fetch(`${API_BASE_URL}/api/Prato`, {
                headers: { "Authorization": `Bearer ${token}` }
            }),
            fetch(`${API_BASE_URL}/api/ClienteIngrediente/meus`, {
                headers: { "Authorization": `Bearer ${token}` }
            })
        ];

        if (perfil === "Admin") {
            requisicoes.push(
                fetch(`${API_BASE_URL}/api/Auth/clientes`, {
                    headers: { "Authorization": `Bearer ${token}` }
                }),
                fetch(`${API_BASE_URL}/api/ClienteIngrediente/todas`, {
                    headers: { "Authorization": `Bearer ${token}` }
                })
            );
        }

        const respostas = await Promise.all(requisicoes);
        todosGrupos = respostas[0].ok ? await respostas[0].json() : [];
        todasRefeicoes = respostas[1].ok ? await respostas[1].json() : [];
        todosIngredientes = respostas[2].ok ? await respostas[2].json() : [];
        todosPratos = respostas[3].ok ? await respostas[3].json() : [];
        observacoesDoCliente = respostas[4].ok ? await respostas[4].json() : [];

        if (perfil === "Admin") {
            todosClientes = respostas[5]?.ok ? await respostas[5].json() : [];
            todasObservacoesAdmin = respostas[6]?.ok ? await respostas[6].json() : [];
        }

        preencherSelects();
        renderizarIngredientes();
        renderizarPratosSalvos();
    } catch (err) {
        console.error("Erro ao carregar dados do cardápio:", err);
    }
}

function preencherSelects() {
    // 1. Selects de Grupo e Refeição (Cadastro de Ingrediente, Filtro de Ingredientes, Montagem e Filtro de Pratos)
    const selGrupo = document.getElementById("select-grupo-ing");
    const selRef = document.getElementById("select-refeicao-ing");
    const filtroRef = document.getElementById("filtro-refeicao");
    const selRefPrato = document.getElementById("select-refeicao-prato");
    const filtroPratoRef = document.getElementById("filtro-prato-refeicao");

    if (selGrupo) {
        selGrupo.innerHTML = `<option value="">Grupo...</option>` +
            todosGrupos.map(g => `<option value="${g.id}">${g.nome}</option>`).join("");
    }

    const opcoesRefeicao = todasRefeicoes.map(r => `<option value="${r.id}">${r.nome}</option>`).join("");

    if (selRef) {
        selRef.innerHTML = `<option value="">Refeição...</option>` + opcoesRefeicao;
    }
    if (filtroRef) {
        filtroRef.innerHTML = `<option value="todas">Todas as Refeições</option>` + opcoesRefeicao;
    }
    if (selRefPrato) {
        selRefPrato.innerHTML = `<option value="">Selecione a refeição...</option>` + opcoesRefeicao;
    }
    if (filtroPratoRef) {
        filtroPratoRef.innerHTML = `<option value="todas">Todas as Refeições</option>` + opcoesRefeicao;
    }

    // 2. Selects de Clientes e Ingredientes (Observação por Cliente, Montagem de Prato e Filtro de Pratos)
    const opcoesClientes = todosClientes.map(c => `<option value="${c.id}">${c.nomeUsuario}</option>`).join("");

    const selClienteObs = document.getElementById("select-cliente-obs");
    const selIngObs = document.getElementById("select-ingrediente-obs");
    if (selClienteObs && selIngObs) {
        selClienteObs.innerHTML = `<option value="">Selecione o cliente...</option>` + opcoesClientes;
        selIngObs.innerHTML = `<option value="">Selecione o ingrediente...</option>` +
            todosIngredientes.map(i => `<option value="${i.id}">${i.nome}</option>`).join("");
    }

    const selClientePrato = document.getElementById("select-cliente-prato");
    if (selClientePrato) {
        selClientePrato.innerHTML = `<option value="">Selecione o cliente...</option>` + opcoesClientes;
    }

    const filtroPratoCliente = document.getElementById("filtro-prato-cliente");
    if (filtroPratoCliente) {
        filtroPratoCliente.innerHTML = `<option value="todos">Todos os Clientes</option>` + opcoesClientes;
    }

    // 3. Badges com botão de excluir (X) para Clientes, Grupos e Refeições no painel Admin
    const listaClientesAdmin = document.getElementById("lista-clientes-admin");
    if (listaClientesAdmin) {
        listaClientesAdmin.innerHTML = todosClientes.length > 0
            ? todosClientes.map(c => `
                <span class="badge bg-light text-dark border d-inline-flex align-items-center gap-1">
                    <i class="bi bi-person text-secondary"></i> ${c.nomeUsuario}
                    <i class="bi bi-x-circle-fill text-danger" style="cursor:pointer" onclick="excluirCliente(${c.id}, '${c.nomeUsuario}')" title="Excluir cliente"></i>
                </span>
            `).join("")
            : `<small class="text-muted">Nenhum cliente cadastrado.</small>`;
    }

    const listaGruposAdmin = document.getElementById("lista-grupos-admin");
    if (listaGruposAdmin) {
        listaGruposAdmin.innerHTML = todosGrupos.map(g => `
            <span class="badge bg-light text-dark border d-inline-flex align-items-center gap-1">
                ${g.nome}
                <i class="bi bi-x-circle-fill text-danger" style="cursor:pointer" onclick="excluirGrupo(${g.id})" title="Excluir grupo"></i>
            </span>
        `).join("");
    }

    const listaRefeicoesAdmin = document.getElementById("lista-refeicoes-admin");
    if (listaRefeicoesAdmin) {
        listaRefeicoesAdmin.innerHTML = todasRefeicoes.map(r => `
            <span class="badge bg-light text-dark border d-inline-flex align-items-center gap-1">
                ${r.nome}
                <i class="bi bi-x-circle-fill text-danger" style="cursor:pointer" onclick="excluirRefeicao(${r.id})" title="Excluir refeição"></i>
            </span>
        `).join("");
    }
}

function renderizarIngredientes() {
    const container = document.getElementById("lista-ingredientes-disponiveis");
    const filtro = document.getElementById("filtro-refeicao").value;
    const { perfil } = getAuthData();

    const filtrados = filtro === "todas"
        ? todosIngredientes
        : todosIngredientes.filter(i => i.refeicaoId == filtro);

    if (filtrados.length === 0) {
        container.innerHTML = `<div class="col-12"><div class="alert alert-light border">Nenhum ingrediente cadastrado para esta refeição.</div></div>`;
        return;
    }

    container.innerHTML = filtrados.map(ing => {
        const grupoNome = todosGrupos.find(g => g.id === ing.grupoId)?.nome || "Geral";
        const refNome = todasRefeicoes.find(r => r.id === ing.refeicaoId)?.nome || "";
        const jaSelecionado = pratoEmMontagem.some(item => item.id === ing.id);

        // Verifica se existe quantidade/observação personalizada para o cliente logado
        const obsCliente = observacoesDoCliente.find(o => o.ingredientesId === ing.id);
        const badgeQtd = obsCliente
            ? `<div class="mt-1"><span class="badge bg-success-subtle text-success border border-success-subtle text-wrap text-start lh-sm"><i class="bi bi-rulers me-1"></i>Sua porção: ${obsCliente.observacaoQuantidade}</span></div>`
            : "";

        // Botão de excluir visível apenas para Admin (usa event.stopPropagation() para não selecionar o card ao clicar na lixeira)
        const btnExcluirIng = perfil === "Admin"
            ? `<button class="btn btn-sm btn-link text-danger p-0 me-2" onclick="excluirIngrediente(event, ${ing.id})" title="Excluir ingrediente"><i class="bi bi-trash"></i></button>`
            : "";

        return `
            <div class="col">
                <div class="card ingrediente-check-card p-2 h-100 ${jaSelecionado ? 'border-success bg-light' : ''}" onclick="alternarIngredientePrato(${ing.id})">
                    <div class="d-flex justify-content-between align-items-center gap-2">
                        <div class="flex-grow-1" style="min-width: 0;">
                            <div class="fw-bold">${ing.nome}</div>
                            <small class="text-muted">${grupoNome} • ${refNome}</small>
                            ${badgeQtd}
                        </div>
                        <div class="d-flex align-items-center flex-shrink-0">
                            ${btnExcluirIng}
                            <i class="bi ${jaSelecionado ? 'bi-check-circle-fill text-success' : 'bi-plus-circle text-secondary'} fs-5"></i>
                        </div>
                    </div>
                </div>
            </div>
        `;
    }).join("");
}

function alternarIngredientePrato(id) {
    const existe = pratoEmMontagem.find(i => i.id === id);
    if (existe) {
        pratoEmMontagem = pratoEmMontagem.filter(i => i.id !== id);
    } else {
        const ing = todosIngredientes.find(i => i.id === id);
        if (ing) pratoEmMontagem.push(ing);
    }
    renderizarIngredientes();
    renderizarPratoAtual();
}

function renderizarPratoAtual() {
    const lista = document.getElementById("lista-prato-atual");
    const badge = document.getElementById("badge-qtd-ing");
    const btnSalvar = document.getElementById("btn-salvar-prato");

    badge.innerText = `${pratoEmMontagem.length} item(ns)`;
    btnSalvar.disabled = pratoEmMontagem.length === 0;

    if (pratoEmMontagem.length === 0) {
        lista.innerHTML = `<li class="list-group-item text-muted text-center small py-3">Clique nos alimentos ao lado para montar seu prato.</li>`;
        return;
    }

    lista.innerHTML = pratoEmMontagem.map(item => `
        <li class="list-group-item d-flex justify-content-between align-items-center px-1">
            <span>${item.nome}</span>
            <button class="btn btn-sm btn-link text-danger p-0" onclick="alternarIngredientePrato(${item.id})">
                <i class="bi bi-x-circle"></i>
            </button>
        </li>
    `).join("");
}

async function salvarPratoMontado() {
    const { token, perfil } = getAuthData();
    const nome = document.getElementById("nome-prato-montado").value.trim();
    const refeicaoId = parseInt(document.getElementById("select-refeicao-prato").value);
    const usuarioId = perfil === "Admin"
        ? parseInt(document.getElementById("select-cliente-prato").value)
        : null;

    if (perfil === "Admin" && !usuarioId) {
        return mostrarPopup("Selecione o cliente para quem este prato está sendo criado.");
    }
    if (!refeicaoId) {
        return mostrarPopup("Selecione a refeição deste prato.");
    }
    if (!nome) {
        return mostrarPopup("Dê um nome para o prato (ex: Segunda-feira - Opção 1).");
    }

    const ingredientesIncompativeis = pratoEmMontagem.filter(i => i.refeicaoId !== refeicaoId);
    if (ingredientesIncompativeis.length > 0) {
        const refNome = todasRefeicoes.find(r => r.id === refeicaoId)?.nome || "selecionada";
        const nomesErrados = ingredientesIncompativeis.map(i => i.nome).join(", ");
        return mostrarPopup(
            `Os seguintes ingredientes não pertencem à refeição "${refNome}": ${nomesErrados}.\n\nRemova-os ou selecione a refeição correspondente.`
        );
    }

    const payload = {
        nome: nome,
        usuarioId: usuarioId,
        refeicaoId: refeicaoId,
        ingredientesIds: pratoEmMontagem.map(i => i.id)
    };

    try {
        const res = await fetch(`${API_BASE_URL}/api/Prato`, {
            method: "POST",
            headers: {
                "Content-Type": "application/json",
                "Authorization": `Bearer ${token}`
            },
            body: JSON.stringify(payload)
        });

        const data = await res.json().catch(() => ({}));
        if (!res.ok) throw new Error(data.erro || `Erro ao salvar prato (HTTP ${res.status}).`);

        mostrarPopup("🥗 Prato salvo no cardápio com sucesso!");
        document.getElementById("nome-prato-montado").value = "";
        pratoEmMontagem = [];
        renderizarPratoAtual();
        carregarDadosCardapio();
    } catch (err) {
        mostrarPopup(err.message);
    }
}

function renderizarPratosSalvos() {
    const grid = document.getElementById("grid-pratos-salvos");
    const { perfil } = getAuthData();

    const filtroCliente = document.getElementById("filtro-prato-cliente")?.value || "todos";
    const filtroRefeicao = document.getElementById("filtro-prato-refeicao")?.value || "todas";

    const pratosFiltrados = todosPratos.filter(p => {
        const bateCliente = (perfil !== "Admin" || filtroCliente === "todos") || (p.usuarioId == filtroCliente);
        const bateRefeicao = (filtroRefeicao === "todas") || (p.refeicaoId == filtroRefeicao);
        return bateCliente && bateRefeicao;
    });

    const montarCardPrato = (p, podeExcluir) => {
        const tagsIng = (p.ingredientes || [])
            .map(i => `<span class="badge bg-light text-dark border me-1 mb-1">${i.nome}</span>`)
            .join("") || `<small class="text-muted">Sem ingredientes vinculados</small>`;

        const badgeCliente = perfil === "Admin"
            ? `<span class="badge bg-secondary-subtle text-dark border me-1"><i class="bi bi-person me-1"></i>${p.nomeCliente || "Geral"}</span>`
            : "";

        const badgeRefeicao = `<span class="badge bg-success-subtle text-success border border-success-subtle"><i class="bi bi-clock me-1"></i>${p.nomeRefeicao || "Sem refeição"}</span>`;

        const btnExcluirPrato = podeExcluir
            ? `<button class="btn btn-sm btn-outline-danger py-0 px-1" onclick="excluirPrato(${p.id})" title="Excluir prato"><i class="bi bi-trash"></i></button>`
            : "";

        return `
            <div class="col">
                <div class="card card-custom h-100">
                    <div class="card-body">
                        <div class="d-flex justify-content-between align-items-start mb-2">
                            <div>
                                ${badgeCliente}
                                ${badgeRefeicao}
                            </div>
                            ${btnExcluirPrato}
                        </div>
                        <h6 class="fw-bold text-success mb-2"><i class="bi bi-check2-square me-1"></i>${p.nome}</h6>
                        <div>${tagsIng}</div>
                    </div>
                </div>
            </div>
        `;
    };

    const pratosNutri = pratosFiltrados.filter(p => p.criadoPorAdmin);
    const pratosCliente = pratosFiltrados.filter(p => !p.criadoPorAdmin);

    // Define títulos e permissão de exclusão conforme o perfil logado
    const tituloNutri = perfil === "Admin"
        ? "Prescritos por Mim (Nutricionista)"
        : "Sugestões da Nutricionista";

    const tituloCliente = perfil === "Admin"
        ? "Criados pelos Clientes"
        : "Meus Pratos Personalizados";

    const vazioNutri = perfil === "Admin"
        ? "Nenhum prato prescrito por você para os filtros selecionados."
        : "Nenhuma sugestão da nutricionista para esta refeição.";

    const vazioCliente = perfil === "Admin"
        ? "Nenhum prato criado pelos clientes para os filtros selecionados."
        : "Você ainda não montou pratos próprios para esta refeição.";

    // Admin pode excluir qualquer prato; Cliente só pode excluir os seus próprios
    const podeExcluirNutri = perfil === "Admin";
    const podeExcluirCliente = true;

    const htmlNutri = pratosNutri.length > 0
        ? `<div class="row row-cols-1 row-cols-md-3 g-3 mb-4">${pratosNutri.map(p => montarCardPrato(p, podeExcluirNutri)).join("")}</div>`
        : `<p class="text-muted small mb-4">${vazioNutri}</p>`;

    const htmlCliente = pratosCliente.length > 0
        ? `<div class="row row-cols-1 row-cols-md-3 g-3">${pratosCliente.map(p => montarCardPrato(p, podeExcluirCliente)).join("")}</div>`
        : `<p class="text-muted small">${vazioCliente}</p>`;

    grid.className = "col-12";
    grid.innerHTML = `
        <h6 class="fw-bold text-success border-bottom pb-2 mb-3">
            <i class="bi bi-award me-1"></i> ${tituloNutri}
        </h6>
        ${htmlNutri}

        <h6 class="fw-bold text-dark border-bottom pb-2 mb-3">
            <i class="bi bi-person-check me-1"></i> ${tituloCliente}
        </h6>
        ${htmlCliente}
    `;
}

// =========================================================
// FUNÇÕES DE EXCLUSÃO (ADMIN)
// =========================================================
async function excluirGrupo(id) {
    if (!(await confirmarAcao("Deseja excluir este grupo alimentar?", "Excluir grupo?"))) return;
    const { token } = getAuthData();
    const res = await fetch(`${API_BASE_URL}/api/Grupo/${id}`, {
        method: "DELETE",
        headers: { "Authorization": `Bearer ${token}` }
    });
    if (res.ok) carregarDadosCardapio();
    else mostrarPopup("Não foi possível excluir (verifique se há ingredientes usando este grupo).");
}

async function excluirRefeicao(id) {
    if (!(await confirmarAcao("Deseja excluir esta refeição?", "Excluir refeição?"))) return;
    const { token } = getAuthData();
    const res = await fetch(`${API_BASE_URL}/api/Refeicao/${id}`, {
        method: "DELETE",
        headers: { "Authorization": `Bearer ${token}` }
    });
    if (res.ok) carregarDadosCardapio();
    else mostrarPopup("Não foi possível excluir (verifique se há ingredientes ou pratos usando esta refeição).");
}

async function excluirIngrediente(event, id) {
    event.stopPropagation(); // Evita selecionar o ingrediente ao clicar na lixeira
    if (!(await confirmarAcao("Deseja excluir este ingrediente permanentemente?", "Excluir ingrediente?"))) return;
    const { token } = getAuthData();
    const res = await fetch(`${API_BASE_URL}/api/Ingredientes/${id}`, {
        method: "DELETE",
        headers: { "Authorization": `Bearer ${token}` }
    });
    if (res.ok) {
        pratoEmMontagem = pratoEmMontagem.filter(i => i.id !== id);
        renderizarPratoAtual();
        carregarDadosCardapio();
    } else {
        mostrarPopup("Erro ao excluir ingrediente.");
    }
}

async function excluirPrato(id) {
    if (!(await confirmarAcao("Deseja excluir este prato do cardápio?", "Excluir prato?"))) return;
    const { token } = getAuthData();
    const res = await fetch(`${API_BASE_URL}/api/Prato/${id}`, {
        method: "DELETE",
        headers: { "Authorization": `Bearer ${token}` }
    });
    if (res.ok) carregarDadosCardapio();
    else mostrarPopup("Erro ao excluir prato.");
}

function preencherObservacaoExistente() {
    const usuarioId = parseInt(document.getElementById("select-cliente-obs").value);
    const ingredientesId = parseInt(document.getElementById("select-ingrediente-obs").value);
    const inputObs = document.getElementById("input-obs-quantidade");

    if (!usuarioId || !ingredientesId) {
        inputObs.value = "";
        return;
    }

    const encontrada = todasObservacoesAdmin.find(
        o => o.usuarioId === usuarioId && o.ingredientesId === ingredientesId
    );
    inputObs.value = encontrada ? encontrada.observacaoQuantidade : "";
}

async function excluirObservacaoCliente() {
    const { token } = getAuthData();
    const usuarioId = parseInt(document.getElementById("select-cliente-obs").value);
    const ingredientesId = parseInt(document.getElementById("select-ingrediente-obs").value);

    if (!usuarioId || !ingredientesId) {
        return mostrarPopup("Selecione o cliente e o ingrediente cuja observação deseja apagar.");
    }

    const encontrada = todasObservacoesAdmin.find(
        o => o.usuarioId === usuarioId && o.ingredientesId === ingredientesId
    );

    if (!encontrada) {
        return mostrarPopup("Nenhuma observação cadastrada para este cliente e ingrediente.");
    }

    const clienteNome = todosClientes.find(c => c.id === usuarioId)?.nomeUsuario || "Cliente";
    const ingNome = todosIngredientes.find(i => i.id === ingredientesId)?.nome || "Ingrediente";

    const confirmar = await confirmarAcao(
        `Remover a observação de ${clienteNome} para ${ingNome} ("${encontrada.observacaoQuantidade}")?`,
        "Remover observação?"
    );
    if (!confirmar) return;

    const res = await fetch(`${API_BASE_URL}/api/ClienteIngrediente/${usuarioId}/${ingredientesId}`, {
        method: "DELETE",
        headers: { "Authorization": `Bearer ${token}` }
    });

    if (res.ok) {
        mostrarPopup(`Observação "${encontrada.observacaoQuantidade}" removida!`);
        document.getElementById("input-obs-quantidade").value = "";
        carregarDadosCardapio();
    } else {
        mostrarPopup("Erro ao remover observação.");
    }
}

async function excluirCliente(id, nomeUsuario) {
    const confirmado = await confirmarAcao(
        `Isso também removerá os pratos e observações personalizadas vinculados a "${nomeUsuario}".`,
        `Excluir o cliente "${nomeUsuario}"?`
    );
    if (!confirmado) return;

    const { token } = getAuthData();
    const res = await fetch(`${API_BASE_URL}/api/Auth/clientes/${id}`, {
        method: "DELETE",
        headers: { "Authorization": `Bearer ${token}` }
    });

    if (res.ok) {
        mostrarPopup(`Cliente "${nomeUsuario}" removido com sucesso!`, "success");
        carregarDadosCardapio();
    } else {
        const data = await res.json().catch(() => ({}));
        mostrarPopup(data.erro || "Erro ao excluir cliente.", "error");
    }
}

function alternarMiniAbaNutri(aba) {
    const secoes = {
        clientes: document.getElementById("secao-nutri-clientes"),
        estrutura: document.getElementById("secao-nutri-estrutura"),
        pratos: document.getElementById("secao-nutri-pratos")
    };

    const botoes = {
        clientes: document.getElementById("pill-clientes-tab"),
        estrutura: document.getElementById("pill-estrutura-tab"),
        pratos: document.getElementById("pill-pratos-tab")
    };

    Object.keys(secoes).forEach(chave => {
        if (chave === aba) {
            secoes[chave]?.classList.remove("d-none");
            botoes[chave]?.classList.add("active");
        } else {
            secoes[chave]?.classList.add("d-none");
            botoes[chave]?.classList.remove("active");
        }
    });
}