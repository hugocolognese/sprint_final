const nomesAbas = ["filamentos", "impressoes", "calculadora", "vendas", "impressoras", "insumos"];
let configuracaoAtual = null;
let cacheFilamentos = [];
let cacheProdutos = [];
let cacheInsumos = [];
let cacheMovimentacoes = [];
let filtroMovimentacaoAtual = "Todos";
let pesoAtualEditadoManualmente = false;

function obterToken() {
    return document.getElementById("campoToken").value.trim();
}

function atualizarBotaoUsuario(nomeUsuario) {
    const btnJwt = document.getElementById("btnToggleJwt");
    const btnSair = document.getElementById("btnSairJwt");
    if (nomeUsuario) {
        btnJwt.innerText = "Conectado: " + nomeUsuario;
        btnJwt.classList.add("autenticado");
        btnSair.classList.remove("oculto");
    } else {
        btnJwt.innerText = "Entrar (Admin)";
        btnJwt.classList.remove("autenticado");
        btnSair.classList.add("oculto");
    }
}

function restaurarSessao() {
    const tokenSalvo = localStorage.getItem("estoque3d_token");
    const usuarioSalvo = localStorage.getItem("estoque3d_usuario");
    if (tokenSalvo) {
        document.getElementById("campoToken").value = tokenSalvo;
        atualizarBotaoUsuario(usuarioSalvo || "Admin");
    }
}

function sairSessao() {
    localStorage.removeItem("estoque3d_token");
    localStorage.removeItem("estoque3d_usuario");
    document.getElementById("campoToken").value = "";
    document.getElementById("campoSenha").value = "";
    atualizarBotaoUsuario("");
    mostrarAviso("Sessão encerrada com sucesso.", "");
    fecharModal("modalJwt");
}

function mostrarAviso(texto, tipo) {
    const box = document.getElementById("avisoSistema");
    box.className = "aviso-topo " + (tipo || "");
    box.innerText = texto;
    box.classList.remove("oculto");
}

function mostrarAvisoModalJwt(texto, tipo) {
    const box = document.getElementById("avisoModalJwt");
    if (!texto) {
        box.classList.add("oculto");
        return;
    }
    box.className = "aviso-topo " + (tipo || "");
    box.innerText = texto;
    box.classList.remove("oculto");
}

function obterMensagemErro(dados, padrao) {
    if (!dados) {
        return padrao;
    }
    if (dados.erro) {
        return dados.erro;
    }
    if (dados.errors) {
        const chaves = Object.keys(dados.errors);
        for (let i = 0; i < chaves.length; i++) {
            const lista = dados.errors[chaves[i]];
            if (Array.isArray(lista) && lista.length > 0) {
                return lista[0];
            }
        }
    }
    return padrao;
}

function protegerCamposNumericos() {
    const campos = document.querySelectorAll('input[type="number"]');
    for (let i = 0; i < campos.length; i++) {
        const campo = campos[i];

        campo.addEventListener("keydown", function (evento) {
            if (evento.key === "-" || evento.key === "+" || evento.key === "e" || evento.key === "E") {
                evento.preventDefault();
            }
        });

        campo.addEventListener("input", function () {
            if (this.value === "") {
                return;
            }
            const valor = parseFloat(this.value);
            const minimo = this.min !== "" ? parseFloat(this.min) : 0;
            if (!isNaN(valor) && valor < minimo) {
                this.value = String(minimo);
            }
        });

        campo.addEventListener("change", function () {
            if (this.value === "") {
                return;
            }
            const valor = parseFloat(this.value);
            const minimo = this.min !== "" ? parseFloat(this.min) : 0;
            const maximo = this.max !== "" ? parseFloat(this.max) : null;
            if (isNaN(valor) || valor < minimo) {
                this.value = String(minimo);
            } else if (maximo !== null && valor > maximo) {
                this.value = String(maximo);
            }
        });
    }
}

function marcarPesoAtualEditado() {
    pesoAtualEditadoManualmente = true;
}

function sincronizarPesoInicialFilamento() {
    const id = document.getElementById("filId").value;
    if (!id && !pesoAtualEditadoManualmente) {
        const inicial = document.getElementById("filPesoInicial").value;
        document.getElementById("filPesoAtual").value = inicial;
    }
}

async function requisitarApi(url, opcoes) {
    try {
        const opcoesFinais = opcoes ? Object.assign({ cache: "no-store" }, opcoes) : { cache: "no-store" };
        const resposta = await fetch(url, opcoesFinais);
        const texto = await resposta.text();
        let dados = null;
        if (texto) {
            try {
                dados = JSON.parse(texto);
            } catch (erroJson) {
                dados = { erro: texto };
            }
        }
        return { ok: resposta.ok, status: resposta.status, dados: dados };
    } catch (erroRede) {
        return {
            ok: false,
            status: 0,
            dados: { erro: "Servidor da API indisponível no momento. Verifique se o backend está ligado." }
        };
    }
}

function abrirModal(idModal) {
    const modais = ["modalJwt", "modalAlertas", "modalPlano"];
    for (let i = 0; i < modais.length; i++) {
        const el = document.getElementById(modais[i]);
        if (el) {
            el.classList.add("oculto");
        }
    }
    if (idModal === "modalJwt") {
        mostrarAvisoModalJwt("", "");
    }
    const alvo = document.getElementById(idModal);
    if (alvo) {
        alvo.classList.remove("oculto");
    }
}

function fecharModal(idModal) {
    const alvo = document.getElementById(idModal);
    if (alvo) {
        alvo.classList.add("oculto");
    }
}

function fecharModalPeloFundo(evento, idModal) {
    if (evento.target && evento.target.id === idModal) {
        fecharModal(idModal);
    }
}

function trocarAbaAuth(aba) {
    const tabEntrar = document.getElementById("tabAuthEntrar");
    const tabCriar = document.getElementById("tabAuthCriar");
    const painelEntrar = document.getElementById("painelAuthEntrar");
    const painelCriar = document.getElementById("painelAuthCriar");
    mostrarAvisoModalJwt("", "");

    if (aba === "criar") {
        tabEntrar.classList.remove("ativo");
        tabCriar.classList.add("ativo");
        painelEntrar.classList.add("oculto");
        painelCriar.classList.remove("oculto");
    } else {
        tabCriar.classList.remove("ativo");
        tabEntrar.classList.add("ativo");
        painelCriar.classList.add("oculto");
        painelEntrar.classList.remove("oculto");
    }
}

function verificarEnterLogin(evento) {
    if (evento.key === "Enter") {
        gerarToken();
    }
}

function alternarPainelForm(idPainel, forcarEstado) {
    const el = document.getElementById(idPainel);
    if (!el) {
        return;
    }
    if (typeof forcarEstado === "boolean") {
        if (forcarEstado) {
            el.classList.remove("oculto");
        } else {
            el.classList.add("oculto");
        }
        return;
    }
    if (el.classList.contains("oculto")) {
        el.classList.remove("oculto");
    } else {
        el.classList.add("oculto");
    }
}

function abrirNovoFilamento() {
    const painel = document.getElementById("painelFormFilamento");
    const editando = document.getElementById("filId").value !== "";
    if (painel.classList.contains("oculto") || editando) {
        limparFormFilamento(false);
        painel.classList.remove("oculto");
    } else {
        painel.classList.add("oculto");
    }
}

function abrirNovoProduto() {
    const painel = document.getElementById("painelFormProduto");
    const editando = document.getElementById("prodId").value !== "";
    if (painel.classList.contains("oculto") || editando) {
        limparFormProduto(false);
        painel.classList.remove("oculto");
    } else {
        painel.classList.add("oculto");
    }
}

function abrirNovaImpressora() {
    const painel = document.getElementById("painelFormImpressora");
    const editando = document.getElementById("prId").value !== "";
    if (painel.classList.contains("oculto") || editando) {
        limparFormImpressora(false);
        painel.classList.remove("oculto");
    } else {
        painel.classList.add("oculto");
    }
}

function abrirNovoInsumo() {
    const painel = document.getElementById("painelFormInsumo");
    const editando = document.getElementById("insId").value !== "";
    if (painel.classList.contains("oculto") || editando) {
        limparFormInsumo(false);
        painel.classList.remove("oculto");
    } else {
        painel.classList.add("oculto");
    }
}

function trocarAba(nome) {
    for (let i = 0; i < nomesAbas.length; i++) {
        const atual = nomesAbas[i];
        const secao = document.getElementById("aba-" + atual);
        const botao = document.getElementById("btnAba-" + atual);

        if (atual === nome) {
            secao.classList.remove("oculto");
            botao.classList.add("ativa");
        } else {
            secao.classList.add("oculto");
            botao.classList.remove("ativa");
        }
    }
}

function trocarSubAbaVendas(subAba) {
    const btnPedidos = document.getElementById("subTabVendas-pedidos");
    const btnProdutos = document.getElementById("subTabVendas-produtos");
    const painelPedidos = document.getElementById("subVendasPedidos");
    const painelProdutos = document.getElementById("subVendasProdutos");

    if (subAba === "produtos") {
        btnPedidos.classList.remove("ativo");
        btnProdutos.classList.add("ativo");
        painelPedidos.classList.add("oculto");
        painelProdutos.classList.remove("oculto");
    } else {
        btnProdutos.classList.remove("ativo");
        btnPedidos.classList.add("ativo");
        painelProdutos.classList.add("oculto");
        painelPedidos.classList.remove("oculto");
    }
}

function formatarDoisDigitos(numero) {
    const n = Math.max(0, Math.floor(numero));
    return n < 10 ? "0" + n : String(n);
}

function normalizarTimer(prefixo) {
    const elHoras = document.getElementById(prefixo + "HorasVal");
    const elMinutos = document.getElementById(prefixo + "MinutosVal");

    if (elHoras.value !== "") {
        let horas = parseInt(elHoras.value, 10);
        if (isNaN(horas) || horas < 0) {
            horas = 0;
        }
        if (horas > 99) {
            horas = 99;
        }
        elHoras.value = String(horas);
    }

    if (elMinutos.value !== "") {
        let minutos = parseInt(elMinutos.value, 10);
        if (isNaN(minutos) || minutos < 0) {
            minutos = 0;
        }
        if (minutos > 59) {
            minutos = 59;
        }
        elMinutos.value = String(minutos);
    }
}

function obterHorasDecimaisTimer(prefixo) {
    const horas = parseInt(document.getElementById(prefixo + "HorasVal").value, 10) || 0;
    const minutos = parseInt(document.getElementById(prefixo + "MinutosVal").value, 10) || 0;
    return Number((horas + minutos / 60).toFixed(4));
}

function formatarDuracaoHoras(horasDecimais) {
    const totalMinutos = Math.round(Number(horasDecimais || 0) * 60);
    const horas = Math.floor(totalMinutos / 60);
    const minutos = totalMinutos % 60;
    if (horas === 0) {
        return minutos + "min";
    }
    return horas + "h " + formatarDoisDigitos(minutos) + "min";
}

function formatarMoeda(valor) {
    return "R$ " + Number(valor || 0).toFixed(2).replace(".", ",");
}

function formatarTextoExibicao(texto) {
    if (texto === "Basico") {
        return "Básico";
    }
    if (texto === "Disponivel") {
        return "Disponível";
    }
    if (texto === "Concluida") {
        return "Concluída";
    }
    if (texto === "Manutencao") {
        return "Manutenção";
    }
    return texto;
}

function gerarStatusHtml(status) {
    const rotulo = formatarTextoExibicao(status);
    if (status === "Esgotado" || status === "Falha") {
        return `<span class="status-celula status-erro">${rotulo}</span>`;
    }
    if (status === "Estoque Baixo" || status === "Em Andamento" || status === "Manutencao") {
        return `<span class="status-celula status-aviso">${rotulo}</span>`;
    }
    return `<span class="status-celula status-ok">${rotulo}</span>`;
}

function atualizarDestaquePlanos(planoAtivo) {
    const planos = ["Basico", "Pro", "Farm"];
    for (let i = 0; i < planos.length; i++) {
        const nome = planos[i];
        const card = document.getElementById("cardPlano-" + nome);
        const botao = document.getElementById("btnPlano-" + nome);
        if (nome === planoAtivo) {
            card.classList.add("selecionado");
            botao.innerText = "Plano ativo";
            botao.className = "btn-secundario";
        } else {
            card.classList.remove("selecionado");
            botao.innerText = "Ativar " + formatarTextoExibicao(nome);
            botao.className = "btn-primario";
        }
    }
}

async function gerarToken() {
    const nomeUsuario = document.getElementById("campoUsuario").value.trim();
    const senha = document.getElementById("campoSenha").value;

    if (!nomeUsuario || !senha) {
        mostrarAvisoModalJwt("Informe usuário e senha para autenticar.", "erro");
        return;
    }

    const res = await requisitarApi("/api/autenticacao/login", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ nomeUsuario: nomeUsuario, senha: senha })
    });

    if (res.ok && res.dados && res.dados.token) {
        document.getElementById("campoToken").value = res.dados.token;
        localStorage.setItem("estoque3d_token", res.dados.token);
        localStorage.setItem("estoque3d_usuario", res.dados.usuario);
        atualizarBotaoUsuario(res.dados.usuario);
        fecharModal("modalJwt");
        mostrarAviso("Conectado com sucesso como " + res.dados.usuario + ".", "sucesso");
    } else {
        const msg = (res.dados && res.dados.erro) ? res.dados.erro : "Usuário ou senha inválidos.";
        mostrarAvisoModalJwt(msg, "erro");
    }
}

async function registrarUsuario() {
    const nomeUsuario = document.getElementById("regUsuario").value.trim();
    const senha = document.getElementById("regSenha").value;
    const perfil = document.getElementById("regPerfil").value;

    if (!nomeUsuario || !senha) {
        mostrarAvisoModalJwt("Preencha usuário e senha para criar a conta.", "erro");
        return;
    }

    const res = await requisitarApi("/api/autenticacao/registrar", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ nomeUsuario: nomeUsuario, senha: senha, perfil: perfil })
    });

    if (!res.ok) {
        const msg = (res.dados && res.dados.erro) ? res.dados.erro : "Não foi possível criar o usuário.";
        mostrarAvisoModalJwt(msg, "erro");
        return;
    }

    document.getElementById("campoUsuario").value = nomeUsuario;
    document.getElementById("campoSenha").value = senha;
    await gerarToken();
}

async function abrirModalAlertas() {
    abrirModal("modalAlertas");
    await carregarAlertas();
}

async function carregarAlertas() {
    const resFil = await requisitarApi("/api/filamentos/alertas");
    const resIns = await requisitarApi("/api/insumos/alertas");
    const resProd = await requisitarApi("/api/produtos-estoque");

    const alertasFil = resFil.ok && Array.isArray(resFil.dados) ? resFil.dados : [];
    const alertasIns = resIns.ok && Array.isArray(resIns.dados) ? resIns.dados : [];
    const produtos = resProd.ok && Array.isArray(resProd.dados) ? resProd.dados : [];
    const tbody = document.getElementById("tabelaAlertas");
    tbody.innerHTML = "";

    let total = 0;

    for (let i = 0; i < alertasFil.length; i++) {
        const f = alertasFil[i];
        const nomeMat = f.material ? f.material.nome : "Sem material";
        tbody.innerHTML += `
            <tr>
                <td>Filamento</td>
                <td><span class="bolinha-cor" style="background:${f.codigoCorHex};"></span>${f.marca} ${f.cor} (${nomeMat})</td>
                <td class="numeros">${Number(f.pesoAtualGramas).toFixed(0)} g / ${Number(f.pesoMinimoAlertaGramas).toFixed(0)} g</td>
                <td>${gerarStatusHtml(f.status)}</td>
                <td><button type="button" class="btn-editar-suave" onclick="abrirAlertaItem('filamentos', ${f.id})">Editar</button></td>
            </tr>
        `;
        total++;
    }

    for (let i = 0; i < produtos.length; i++) {
        const p = produtos[i];
        if (p.status !== "Estoque Baixo" && p.status !== "Esgotado") {
            continue;
        }
        tbody.innerHTML += `
            <tr>
                <td>Produto</td>
                <td>${p.nome} (${p.sku})</td>
                <td class="numeros">${p.quantidadeProntaEntrega} un / ${p.quantidadeMinima} un</td>
                <td>${gerarStatusHtml(p.status)}</td>
                <td><button type="button" class="btn-editar-suave" onclick="abrirAlertaItem('produtos', ${p.id})">Editar</button></td>
            </tr>
        `;
        total++;
    }

    for (let i = 0; i < alertasIns.length; i++) {
        const ins = alertasIns[i];
        tbody.innerHTML += `
            <tr>
                <td>Insumo</td>
                <td>${ins.nome} (${ins.categoria})</td>
                <td class="numeros">${ins.quantidadeAtual} un / ${ins.quantidadeMinima} un</td>
                <td>${gerarStatusHtml(ins.status)}</td>
                <td><button type="button" class="btn-editar-suave" onclick="abrirAlertaItem('insumos', ${ins.id})">Editar</button></td>
            </tr>
        `;
        total++;
    }

    if (total === 0) {
        tbody.innerHTML = `<tr><td colspan="5" class="mensagem-vazia">Nenhum item em alerta no momento. Todo o estoque está acima do mínimo.</td></tr>`;
    }
}

function abrirAlertaItem(tipo, id) {
    fecharModal("modalAlertas");
    if (tipo === "filamentos") {
        trocarAba("filamentos");
        editarFilamento(id);
    } else if (tipo === "produtos") {
        trocarAba("vendas");
        trocarSubAbaVendas("produtos");
        editarProduto(id);
    } else if (tipo === "insumos") {
        trocarAba("insumos");
        editarInsumo(id);
    }
}

async function carregarResumo() {
    const res = await requisitarApi("/api/painel/resumo");
    if (!res.ok || !res.dados) {
        mostrarAviso("Não foi possível carregar o resumo do painel.", "erro");
        return;
    }
    const r = res.dados;
    document.getElementById("tituloEmpresa").innerText = r.nomeEmpresa;
    document.getElementById("subtituloPlano").innerText =
        "Plano " + formatarTextoExibicao(r.planoAtivo) + " ativo com faturamento líquido de " + formatarMoeda(r.faturamentoLiquido) + ".";

    document.getElementById("cardGramas").innerText = Number(r.totalGramasFilamento).toFixed(0) + " g";
    const totalBobinas = Number(r.totalBobinas || 0);
    document.getElementById("cardBobinas").innerText = totalBobinas + (totalBobinas === 1 ? " bobina" : " bobinas");
    const totalAlertas = (r.alertasFilamento || 0) + (r.alertasInsumo || 0) + (r.alertasProduto || 0);
    document.getElementById("cardAlertas").innerText = totalAlertas;
    document.getElementById("cardLucro").innerText = formatarMoeda(r.lucroEstimado);
}

async function carregarConfiguracao() {
    const res = await requisitarApi("/api/configuracao");
    if (!res.ok || !res.dados) {
        return;
    }
    const c = res.dados;
    configuracaoAtual = c;

    document.getElementById("cfgNome").value = c.nomeEmpresa;
    document.getElementById("cfgPlano").value = c.planoAtivo;
    document.getElementById("cfgEnergia").value = c.tarifaEnergiaKwh;
    document.getElementById("cfgHora").value = c.valorHoraImpressao;
    document.getElementById("cfgShopee").value = c.taxaShopeePercentual;
    document.getElementById("cfgML").value = c.taxaMercadoLivrePercentual;
    document.getElementById("btnTogglePlano").innerText = "Plano: " + formatarTextoExibicao(c.planoAtivo);
    atualizarDestaquePlanos(c.planoAtivo);
}

async function trocarPlanoRapido(novoPlano) {
    const token = obterToken();
    if (!token) {
        abrirModal("modalJwt");
        mostrarAvisoModalJwt("Entre como Admin para alterar o plano.", "erro");
        return;
    }

    if (!configuracaoAtual) {
        await carregarConfiguracao();
    }

    const corpo = {
        nomeEmpresa: configuracaoAtual.nomeEmpresa,
        planoAtivo: novoPlano,
        tarifaEnergiaKwh: configuracaoAtual.tarifaEnergiaKwh,
        valorHoraImpressao: configuracaoAtual.valorHoraImpressao,
        taxaShopeePercentual: configuracaoAtual.taxaShopeePercentual,
        taxaMercadoLivrePercentual: configuracaoAtual.taxaMercadoLivrePercentual
    };

    const res = await requisitarApi("/api/configuracao", {
        method: "PUT",
        headers: { "Content-Type": "application/json", "Authorization": "Bearer " + token },
        body: JSON.stringify(corpo)
    });

    if (res.ok) {
        fecharModal("modalPlano");
        mostrarAviso("Plano alterado para " + formatarTextoExibicao(novoPlano) + " com sucesso.", "sucesso");
        carregarTudo();
    } else {
        const msg = (res.dados && res.dados.erro) ? res.dados.erro : "Não foi possível alterar o plano. Verifique se o token é de Admin.";
        mostrarAviso(msg, "erro");
    }
}

async function salvarConfiguracao() {
    const token = obterToken();
    if (!token) {
        abrirModal("modalJwt");
        mostrarAvisoModalJwt("Entre como Admin para alterar o plano e as tarifas.", "erro");
        return;
    }

    const tarifaEnergia = parseFloat(document.getElementById("cfgEnergia").value);
    const valorHora = parseFloat(document.getElementById("cfgHora").value);
    const taxaShopee = parseFloat(document.getElementById("cfgShopee").value);
    const taxaML = parseFloat(document.getElementById("cfgML").value);

    if (isNaN(tarifaEnergia) || tarifaEnergia <= 0) {
        mostrarAviso("A tarifa de energia deve ser maior que zero.", "erro");
        return;
    }
    if (isNaN(valorHora) || valorHora < 0 || isNaN(taxaShopee) || taxaShopee < 0 || isNaN(taxaML) || taxaML < 0) {
        mostrarAviso("Os valores de hora e taxas não podem ser negativos.", "erro");
        return;
    }

    const corpo = {
        nomeEmpresa: document.getElementById("cfgNome").value,
        planoAtivo: document.getElementById("cfgPlano").value,
        tarifaEnergiaKwh: tarifaEnergia,
        valorHoraImpressao: valorHora,
        taxaShopeePercentual: taxaShopee,
        taxaMercadoLivrePercentual: taxaML
    };

    const res = await requisitarApi("/api/configuracao", {
        method: "PUT",
        headers: { "Content-Type": "application/json", "Authorization": "Bearer " + token },
        body: JSON.stringify(corpo)
    });

    if (res.ok) {
        mostrarAviso("Configuração e plano atualizados com sucesso.", "sucesso");
        await carregarTudo();
    } else {
        mostrarAviso(obterMensagemErro(res.dados, "Erro ao salvar configuração."), "erro");
    }
}

async function carregarMateriais() {
    const res = await requisitarApi("/api/materiais");
    if (!res.ok || !Array.isArray(res.dados)) {
        return;
    }
    const lista = res.dados;
    const select = document.getElementById("filMaterial");
    const valorAtual = select.value;
    select.innerHTML = "";

    for (let i = 0; i < lista.length; i++) {
        select.innerHTML += `<option value="${lista[i].id}">${lista[i].nome}</option>`;
    }

    if (valorAtual) {
        select.value = valorAtual;
    }
}

function alternarBoxNovoMaterial() {
    const box = document.getElementById("boxNovoMaterial");
    if (box.classList.contains("oculto")) {
        box.classList.remove("oculto");
    } else {
        box.classList.add("oculto");
        document.getElementById("matNome").value = "";
        document.getElementById("matTempBico").value = "220";
        document.getElementById("matTempMesa").value = "70";
    }
}

async function cadastrarMaterial() {
    const token = obterToken();
    if (!token) {
        abrirModal("modalJwt");
        mostrarAvisoModalJwt("Entre como Admin para adicionar um novo material.", "erro");
        return;
    }

    const nome = document.getElementById("matNome").value.trim();
    if (!nome) {
        mostrarAviso("Informe o nome do material.", "erro");
        return;
    }

    const corpo = {
        nome: nome,
        temperaturaBico: parseInt(document.getElementById("matTempBico").value || 0, 10),
        temperaturaMesa: parseInt(document.getElementById("matTempMesa").value || 0, 10)
    };

    const res = await requisitarApi("/api/materiais", {
        method: "POST",
        headers: { "Content-Type": "application/json", "Authorization": "Bearer " + token },
        body: JSON.stringify(corpo)
    });

    if (res.ok && res.dados) {
        await carregarMateriais();
        document.getElementById("filMaterial").value = res.dados.id;
        alternarBoxNovoMaterial();
        mostrarAviso("Material " + res.dados.nome + " adicionado com sucesso.", "sucesso");
    } else {
        const msg = (res.dados && res.dados.erro) ? res.dados.erro : "Não foi possível adicionar o material. Verifique se o token é de Admin.";
        mostrarAviso(msg, "erro");
    }
}

async function carregarFilamentos() {
    const res = await requisitarApi("/api/filamentos");
    if (!res.ok || !Array.isArray(res.dados)) {
        return;
    }
    const lista = res.dados;
    cacheFilamentos = lista;

    const tbody = document.getElementById("tabelaFilamentos");
    const selCalc = document.getElementById("calcFilamento");
    const selImp = document.getElementById("impFilamento");
    const selProd = document.getElementById("prodFilamento");
    tbody.innerHTML = "";
    selCalc.innerHTML = "";
    selImp.innerHTML = "";
    selProd.innerHTML = "";

    if (lista.length === 0) {
        tbody.innerHTML = `<tr><td colspan="8" class="mensagem-vazia">Nenhum filamento cadastrado. Clique em + Cadastrar para começar.</td></tr>`;
        return;
    }

    for (let i = 0; i < lista.length; i++) {
        const f = lista[i];
        const nomeMat = f.material ? f.material.nome : "Sem material";
        const opcao = `<option value="${f.id}">${f.marca} ${f.cor} (${nomeMat})</option>`;
        selCalc.innerHTML += opcao;
        selImp.innerHTML += opcao;
        selProd.innerHTML += opcao;

        let percentual = 0;
        if (f.pesoInicialGramas > 0) {
            percentual = Math.round((f.pesoAtualGramas / f.pesoInicialGramas) * 100);
        }
        if (percentual > 100) {
            percentual = 100;
        }

        let classeBarra = "";
        if (f.status === "Esgotado") {
            classeBarra = "esgotado";
        } else if (f.status === "Estoque Baixo") {
            classeBarra = "baixo";
        }

        tbody.innerHTML += `
            <tr>
                <td><span class="bolinha-cor" style="background:${f.codigoCorHex};"></span>${f.cor}</td>
                <td>${f.marca}</td>
                <td>${nomeMat}</td>
                <td class="numeros">
                    ${Number(f.pesoAtualGramas).toFixed(0)} g / ${Number(f.pesoInicialGramas).toFixed(0)} g
                    <div class="barra-nivel"><div class="barra-nivel-preenchimento ${classeBarra}" style="width:${percentual}%;"></div></div>
                </td>
                <td class="numeros">R$ ${Number(f.custoPorGrama).toFixed(4).replace(".", ",")}</td>
                <td>${f.localizacao}</td>
                <td>${gerarStatusHtml(f.status)}</td>
                <td>
                    <div class="acoes-celula">
                        <button type="button" class="btn-editar-suave" onclick="editarFilamento(${f.id})">Editar</button>
                        <button type="button" class="btn-perigo-suave" onclick="excluirRegistro('/api/filamentos/', ${f.id})">Excluir</button>
                    </div>
                </td>
            </tr>
        `;
    }
}

async function editarFilamento(id) {
    const res = await requisitarApi("/api/filamentos/" + id);
    if (!res.ok || !res.dados) {
        mostrarAviso("Não foi possível carregar o filamento para edição.", "erro");
        return;
    }

    const f = res.dados;
    document.getElementById("filId").value = f.id;
    document.getElementById("filMarca").value = f.marca;
    document.getElementById("filCor").value = f.cor;
    document.getElementById("filHex").value = f.codigoCorHex || "#3b82f6";
    document.getElementById("filMaterial").value = f.materialId;
    document.getElementById("filPesoInicial").value = f.pesoInicialGramas;
    document.getElementById("filPesoAtual").value = f.pesoAtualGramas;
    document.getElementById("filMinimo").value = f.pesoMinimoAlertaGramas;
    document.getElementById("filPreco").value = f.precoCompra;
    document.getElementById("filFrete").value = f.frete;
    document.getElementById("filLocal").value = f.localizacao;

    pesoAtualEditadoManualmente = true;
    document.getElementById("tituloFormFilamento").innerText = "Editando bobina #" + f.id;
    document.getElementById("btnSalvarFilamento").innerText = "Salvar alterações";
    alternarPainelForm("painelFormFilamento", true);
    window.scrollTo(0, 0);
}

function limparFormFilamento(fecharPainel) {
    pesoAtualEditadoManualmente = false;
    document.getElementById("filId").value = "";
    document.getElementById("filMarca").value = "";
    document.getElementById("filCor").value = "";
    document.getElementById("filHex").value = "#3b82f6";
    document.getElementById("filPesoInicial").value = "1000";
    document.getElementById("filPesoAtual").value = "1000";
    document.getElementById("filMinimo").value = "200";
    document.getElementById("filPreco").value = "";
    document.getElementById("filFrete").value = "0";
    document.getElementById("filLocal").value = "";

    document.getElementById("tituloFormFilamento").innerText = "Nova bobina de filamento";
    document.getElementById("btnSalvarFilamento").innerText = "Cadastrar";
    if (fecharPainel) {
        alternarPainelForm("painelFormFilamento", false);
    }
}

async function salvarFilamento() {
    const token = obterToken();
    if (!token) {
        abrirModal("modalJwt");
        mostrarAvisoModalJwt("Entre para salvar o filamento.", "erro");
        return;
    }

    const id = document.getElementById("filId").value;
    const pesoInicial = parseFloat(document.getElementById("filPesoInicial").value);
    const pesoAtual = parseFloat(document.getElementById("filPesoAtual").value);
    const pesoMinimo = parseFloat(document.getElementById("filMinimo").value);
    const precoCompra = parseFloat(document.getElementById("filPreco").value);
    const frete = parseFloat(document.getElementById("filFrete").value || 0);

    if (isNaN(pesoInicial) || pesoInicial <= 0) {
        mostrarAviso("O peso inicial deve ser maior que zero.", "erro");
        return;
    }
    if (isNaN(pesoAtual) || pesoAtual < 0) {
        mostrarAviso("O peso atual não pode ser negativo.", "erro");
        return;
    }
    if (pesoAtual > pesoInicial) {
        mostrarAviso("O peso atual não pode ser maior que o peso inicial da bobina.", "erro");
        return;
    }
    if (isNaN(pesoMinimo) || pesoMinimo < 0) {
        mostrarAviso("O alerta mínimo não pode ser negativo.", "erro");
        return;
    }
    if (isNaN(precoCompra) || precoCompra <= 0) {
        mostrarAviso("O preço de compra deve ser maior que zero.", "erro");
        return;
    }
    if (isNaN(frete) || frete < 0) {
        mostrarAviso("O frete não pode ser negativo.", "erro");
        return;
    }

    const corpo = {
        marca: document.getElementById("filMarca").value,
        cor: document.getElementById("filCor").value,
        codigoCorHex: document.getElementById("filHex").value,
        materialId: parseInt(document.getElementById("filMaterial").value, 10),
        pesoInicialGramas: pesoInicial,
        pesoAtualGramas: pesoAtual,
        pesoMinimoAlertaGramas: pesoMinimo,
        precoCompra: precoCompra,
        frete: frete,
        localizacao: document.getElementById("filLocal").value
    };

    let metodo = "POST";
    let endereco = "/api/filamentos";
    if (id) {
        metodo = "PUT";
        endereco = "/api/filamentos/" + id;
    }

    const res = await requisitarApi(endereco, {
        method: metodo,
        headers: { "Content-Type": "application/json", "Authorization": "Bearer " + token },
        body: JSON.stringify(corpo)
    });

    if (res.ok) {
        mostrarAviso(id ? "Filamento atualizado com sucesso." : "Filamento cadastrado com sucesso.", "sucesso");
        limparFormFilamento(true);
        await carregarTudo();
    } else {
        mostrarAviso(obterMensagemErro(res.dados, "Erro ao salvar filamento. Confira os campos e o acesso."), "erro");
    }
}

async function carregarImpressoras() {
    const res = await requisitarApi("/api/impressoras");
    if (!res.ok || !Array.isArray(res.dados)) {
        return;
    }
    const lista = res.dados;

    const tbody = document.getElementById("tabelaImpressoras");
    const selCalc = document.getElementById("calcImpressora");
    const selImp = document.getElementById("impImpressora");
    tbody.innerHTML = "";
    selCalc.innerHTML = "";
    selImp.innerHTML = "";

    if (lista.length === 0) {
        tbody.innerHTML = `<tr><td colspan="8" class="mensagem-vazia">Nenhuma impressora cadastrada.</td></tr>`;
        return;
    }

    for (let i = 0; i < lista.length; i++) {
        const p = lista[i];
        const opcao = `<option value="${p.id}">${p.nome} (${p.modelo})</option>`;
        selCalc.innerHTML += opcao;
        selImp.innerHTML += opcao;

        tbody.innerHTML += `
            <tr>
                <td>${p.nome}</td>
                <td>${p.modelo}</td>
                <td class="numeros">${p.potenciaWatts} W</td>
                <td class="numeros">${formatarMoeda(p.valorCompra)}</td>
                <td class="numeros">${p.vidaUtilHoras} h</td>
                <td class="numeros">${p.horasTrabalhadas} h</td>
                <td>${gerarStatusHtml(p.status)}</td>
                <td>
                    <div class="acoes-celula">
                        <button type="button" class="btn-editar-suave" onclick="editarImpressora(${p.id})">Editar</button>
                        <button type="button" class="btn-perigo-suave" onclick="excluirRegistro('/api/impressoras/', ${p.id})">Excluir</button>
                    </div>
                </td>
            </tr>
        `;
    }
}

async function editarImpressora(id) {
    const res = await requisitarApi("/api/impressoras/" + id);
    if (!res.ok || !res.dados) {
        mostrarAviso("Não foi possível carregar a impressora para edição.", "erro");
        return;
    }

    const p = res.dados;
    document.getElementById("prId").value = p.id;
    document.getElementById("prNome").value = p.nome;
    document.getElementById("prModelo").value = p.modelo;
    document.getElementById("prWatts").value = p.potenciaWatts;
    document.getElementById("prValor").value = p.valorCompra;
    document.getElementById("prVida").value = p.vidaUtilHoras;
    document.getElementById("prHoras").value = p.horasTrabalhadas;
    document.getElementById("prStatus").value = p.status;

    document.getElementById("tituloFormImpressora").innerText = "Editando impressora #" + p.id;
    document.getElementById("btnSalvarImpressora").innerText = "Salvar alterações";
    alternarPainelForm("painelFormImpressora", true);
    window.scrollTo(0, 0);
}

function limparFormImpressora(fecharPainel) {
    document.getElementById("prId").value = "";
    document.getElementById("prNome").value = "";
    document.getElementById("prModelo").value = "";
    document.getElementById("prWatts").value = "300";
    document.getElementById("prValor").value = "3000";
    document.getElementById("prVida").value = "3000";
    document.getElementById("prHoras").value = "0";
    document.getElementById("prStatus").value = "Livre";

    document.getElementById("tituloFormImpressora").innerText = "Cadastrar nova impressora";
    document.getElementById("btnSalvarImpressora").innerText = "Adicionar impressora";
    if (fecharPainel) {
        alternarPainelForm("painelFormImpressora", false);
    }
}

async function salvarImpressora() {
    const token = obterToken();
    if (!token) {
        abrirModal("modalJwt");
        mostrarAvisoModalJwt("Entre para salvar a impressora.", "erro");
        return;
    }

    const id = document.getElementById("prId").value;
    const watts = parseFloat(document.getElementById("prWatts").value);
    const valorCompra = parseFloat(document.getElementById("prValor").value);
    const vidaUtil = parseFloat(document.getElementById("prVida").value);
    const horasTrabalhadas = parseFloat(document.getElementById("prHoras").value || 0);

    if (isNaN(watts) || watts <= 0 || isNaN(valorCompra) || valorCompra <= 0 || isNaN(vidaUtil) || vidaUtil <= 0) {
        mostrarAviso("Potência, valor de compra e vida útil devem ser maiores que zero.", "erro");
        return;
    }
    if (isNaN(horasTrabalhadas) || horasTrabalhadas < 0) {
        mostrarAviso("As horas trabalhadas não podem ser negativas.", "erro");
        return;
    }

    const corpo = {
        nome: document.getElementById("prNome").value,
        modelo: document.getElementById("prModelo").value,
        potenciaWatts: watts,
        valorCompra: valorCompra,
        vidaUtilHoras: vidaUtil,
        horasTrabalhadas: horasTrabalhadas,
        status: document.getElementById("prStatus").value
    };

    let metodo = "POST";
    let endereco = "/api/impressoras";
    if (id) {
        metodo = "PUT";
        endereco = "/api/impressoras/" + id;
    }

    const res = await requisitarApi(endereco, {
        method: metodo,
        headers: { "Content-Type": "application/json", "Authorization": "Bearer " + token },
        body: JSON.stringify(corpo)
    });

    if (res.ok) {
        mostrarAviso(id ? "Impressora atualizada com sucesso." : "Impressora adicionada ao plano.", "sucesso");
        limparFormImpressora(true);
        await carregarTudo();
    } else {
        mostrarAviso(obterMensagemErro(res.dados, "Erro ao salvar impressora."), "erro");
    }
}

async function carregarProdutos() {
    const res = await requisitarApi("/api/produtos-estoque");
    if (!res.ok || !Array.isArray(res.dados)) {
        return;
    }
    const lista = res.dados;
    cacheProdutos = lista;

    const tbody = document.getElementById("tabelaProdutos");
    const selImp = document.getElementById("impProduto");
    const selVenda = document.getElementById("vendaProduto");
    tbody.innerHTML = "";
    selImp.innerHTML = `<option value="">Não vincular a pronta entrega</option>`;
    selVenda.innerHTML = "";

    if (lista.length === 0) {
        tbody.innerHTML = `<tr><td colspan="8" class="mensagem-vazia">Nenhum produto cadastrado.</td></tr>`;
        selVenda.innerHTML = `<option value="">Cadastre um produto primeiro</option>`;
        return;
    }

    for (let i = 0; i < lista.length; i++) {
        const p = lista[i];
        selImp.innerHTML += `<option value="${p.id}">${p.sku} (${p.nome})</option>`;
        selVenda.innerHTML += `<option value="${p.id}">${p.sku} ${p.nome} (${p.quantidadeProntaEntrega} un disponíveis)</option>`;

        tbody.innerHTML += `
            <tr>
                <td class="numeros">${p.sku}</td>
                <td>${p.nome}</td>
                <td class="numeros">${p.quantidadeProntaEntrega} un</td>
                <td class="numeros">${p.quantidadeMinima} un</td>
                <td class="numeros">${formatarMoeda(p.custoMedioUnitario)}</td>
                <td class="numeros">${formatarMoeda(p.precoVenda)}</td>
                <td>${gerarStatusHtml(p.status)}</td>
                <td>
                    <div class="acoes-celula">
                        <button type="button" class="btn-editar-suave" onclick="editarProduto(${p.id})">Editar</button>
                        <button type="button" class="btn-perigo-suave" onclick="excluirRegistro('/api/produtos-estoque/', ${p.id})">Excluir</button>
                    </div>
                </td>
            </tr>
        `;
    }
}

async function editarProduto(id) {
    const res = await requisitarApi("/api/produtos-estoque/" + id);
    if (!res.ok || !res.dados) {
        mostrarAviso("Não foi possível carregar o produto para edição.", "erro");
        return;
    }

    const p = res.dados;
    document.getElementById("prodId").value = p.id;
    document.getElementById("prodNome").value = p.nome;
    document.getElementById("prodSku").value = p.sku;
    document.getElementById("prodFilamento").value = p.filamentoId;
    document.getElementById("prodQtd").value = p.quantidadeProntaEntrega;
    document.getElementById("prodMinimo").value = p.quantidadeMinima;
    document.getElementById("prodCusto").value = p.custoMedioUnitario;
    document.getElementById("prodMargem").value = p.margemLucroPercentual;
    document.getElementById("prodPreco").value = p.precoVenda;

    document.getElementById("tituloFormProduto").innerText = "Editando produto #" + p.id;
    document.getElementById("btnSalvarProduto").innerText = "Salvar alterações";
    alternarPainelForm("painelFormProduto", true);
    window.scrollTo(0, 0);
}

function limparFormProduto(fecharPainel) {
    document.getElementById("prodId").value = "";
    document.getElementById("prodNome").value = "";
    document.getElementById("prodSku").value = "";
    document.getElementById("prodQtd").value = "0";
    document.getElementById("prodMinimo").value = "2";
    document.getElementById("prodCusto").value = "0";
    document.getElementById("prodMargem").value = "30";
    document.getElementById("prodPreco").value = "";

    document.getElementById("tituloFormProduto").innerText = "Cadastrar produto a pronta entrega";
    document.getElementById("btnSalvarProduto").innerText = "Salvar produto";
    if (fecharPainel) {
        alternarPainelForm("painelFormProduto", false);
    }
}

async function salvarProduto() {
    const token = obterToken();
    if (!token) {
        abrirModal("modalJwt");
        mostrarAvisoModalJwt("Entre para salvar o produto.", "erro");
        return;
    }

    const id = document.getElementById("prodId").value;
    const filamentoId = parseInt(document.getElementById("prodFilamento").value, 10);
    const qtd = parseInt(document.getElementById("prodQtd").value || 0, 10);
    const minimo = parseInt(document.getElementById("prodMinimo").value || 0, 10);
    const custo = parseFloat(document.getElementById("prodCusto").value || 0);
    const margem = parseFloat(document.getElementById("prodMargem").value || 0);
    const preco = parseFloat(document.getElementById("prodPreco").value);

    if (isNaN(filamentoId)) {
        mostrarAviso("Cadastre ao menos um filamento primeiro.", "erro");
        return;
    }
    if (isNaN(qtd) || qtd < 0 || isNaN(minimo) || minimo < 0 || isNaN(custo) || custo < 0 || isNaN(margem) || margem < 0) {
        mostrarAviso("Quantidade, mínimo, custo e margem não podem ser negativos.", "erro");
        return;
    }
    if (isNaN(preco) || preco <= 0) {
        mostrarAviso("O preço de venda deve ser maior que zero.", "erro");
        return;
    }

    const corpo = {
        nome: document.getElementById("prodNome").value,
        sku: document.getElementById("prodSku").value,
        filamentoId: filamentoId,
        quantidadeProntaEntrega: qtd,
        quantidadeMinima: minimo,
        custoMedioUnitario: custo,
        margemLucroPercentual: margem,
        precoVenda: preco
    };

    let metodo = "POST";
    let endereco = "/api/produtos-estoque";
    if (id) {
        metodo = "PUT";
        endereco = "/api/produtos-estoque/" + id;
    }

    const res = await requisitarApi(endereco, {
        method: metodo,
        headers: { "Content-Type": "application/json", "Authorization": "Bearer " + token },
        body: JSON.stringify(corpo)
    });

    if (res.ok) {
        mostrarAviso(id ? "Produto atualizado com sucesso." : "Produto cadastrado com sucesso.", "sucesso");
        limparFormProduto(true);
        await carregarTudo();
    } else {
        mostrarAviso(obterMensagemErro(res.dados, "Erro ao salvar produto. Confira os campos."), "erro");
    }
}

async function calcularPreco() {
    const filamentoId = parseInt(document.getElementById("calcFilamento").value, 10);
    const impressoraId = parseInt(document.getElementById("calcImpressora").value, 10);
    const horasDecimais = obterHorasDecimaisTimer("calc");
    const gramas = parseFloat(document.getElementById("calcGramas").value);
    const embalagem = parseFloat(document.getElementById("calcEmbalagem").value || 0);
    const margem = parseFloat(document.getElementById("calcMargem").value);
    const taxaManual = document.getElementById("calcTaxaPersonalizada").value;

    if (isNaN(filamentoId) || isNaN(impressoraId)) {
        mostrarAviso("Cadastre ao menos um filamento e uma impressora primeiro.", "erro");
        return;
    }
    if (isNaN(gramas) || gramas <= 0) {
        mostrarAviso("As gramas estimadas devem ser maiores que zero.", "erro");
        return;
    }
    if (horasDecimais <= 0) {
        mostrarAviso("Informe um tempo maior que zero no relógio da calculadora.", "erro");
        return;
    }
    if (isNaN(embalagem) || embalagem < 0 || isNaN(margem) || margem < 0) {
        mostrarAviso("Embalagem e margem não podem ser negativas.", "erro");
        return;
    }
    if (taxaManual !== "" && parseFloat(taxaManual) < 0) {
        mostrarAviso("A taxa manual não pode ser negativa.", "erro");
        return;
    }

    const corpo = {
        filamentoId: filamentoId,
        impressoraId: impressoraId,
        gramasEstimadas: gramas,
        tempoImpressaoHoras: horasDecimais,
        custoEmbalagem: embalagem,
        margemLucroPercentual: margem,
        incluirTaxaMarketplace: document.getElementById("calcIncluirTaxa").checked,
        canalMarketplace: document.getElementById("calcCanal").value,
        taxaMarketplacePersonalizada: taxaManual !== "" ? parseFloat(taxaManual) : null
    };

    const res = await requisitarApi("/api/precificacao/calcular", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(corpo)
    });

    if (res.ok && res.dados) {
        const dados = res.dados;
        document.getElementById("resPrecoSugerido").innerText = formatarMoeda(dados.precoSugeridoVenda);
        document.getElementById("resListaDetalhes").innerHTML = `
            <li><span>Canal aplicado</span><strong>${dados.canal} (${dados.taxaMarketplacePercentual}%)</strong></li>
            <li><span>Custo de filamento</span><strong>${formatarMoeda(dados.custoMaterial)}</strong></li>
            <li><span>Energia elétrica</span><strong>${formatarMoeda(dados.custoEnergia)}</strong></li>
            <li><span>Depreciação da impressora</span><strong>${formatarMoeda(dados.custoDepreciacao)}</strong></li>
            <li><span>Valor por hora de impressão</span><strong>${formatarMoeda(dados.custoHoraImpressao)}</strong></li>
            <li><span>Embalagem</span><strong>${formatarMoeda(dados.custoEmbalagem)}</strong></li>
            <li><span>Custo base total</span><strong>${formatarMoeda(dados.custoBase)}</strong></li>
            <li><span>Taxa do marketplace</span><strong>${formatarMoeda(dados.valorTaxaMarketplace)}</strong></li>
            <li><span>Valor líquido recebido</span><strong>${formatarMoeda(dados.valorLiquidoRecebido)}</strong></li>
            <li><span>Lucro líquido previsto</span><strong>${formatarMoeda(dados.lucroLiquidoPrevisto)}</strong></li>
            <li><span>Preço de venda por hora</span><strong>${formatarMoeda(dados.precoVendaPorHora)}/h</strong></li>
        `;
    } else {
        const msg = (res.dados && res.dados.erro) ? res.dados.erro : "Erro ao calcular preço.";
        mostrarAviso(msg, "erro");
    }
}

async function carregarImpressoes() {
    const res = await requisitarApi("/api/impressoes");
    if (!res.ok || !Array.isArray(res.dados)) {
        return;
    }
    const lista = res.dados;
    const tbody = document.getElementById("tabelaImpressoes");
    tbody.innerHTML = "";

    if (lista.length === 0) {
        tbody.innerHTML = `<tr><td colspan="7" class="mensagem-vazia">Nenhuma impressão registrada ainda.</td></tr>`;
        return;
    }

    for (let i = 0; i < lista.length; i++) {
        const imp = lista[i];
        let nomeMaterial = "Sem material";
        let corHtml = "";
        if (imp.filamento) {
            if (imp.filamento.material && imp.filamento.material.nome) {
                nomeMaterial = imp.filamento.material.nome;
            }
            if (imp.filamento.codigoCorHex) {
                corHtml = `<span class="bolinha-cor" style="background:${imp.filamento.codigoCorHex};"></span>`;
            }
        }
        const pecaEscapada = imp.nomePeca.replace(/'/g, "");

        tbody.innerHTML += `
            <tr>
                <td>${imp.nomePeca}</td>
                <td class="numeros">${corHtml}${nomeMaterial}</td>
                <td>
                    <div class="celula-empilhada numeros">
                        <strong>${imp.gramasConsumidas} g</strong>
                        <span class="sub-celula">${formatarDuracaoHoras(imp.tempoImpressaoHoras)}</span>
                    </div>
                </td>
                <td>
                    <div class="celula-empilhada numeros">
                        <span class="sub-celula">Filamento ${formatarMoeda(imp.custoMaterial)} · Energia ${formatarMoeda(imp.custoEnergia)}</span>
                        <span class="sub-celula">Depreciação ${formatarMoeda(imp.custoDepreciacao)} · Hora ${formatarMoeda(imp.custoHoraImpressao)}</span>
                    </div>
                </td>
                <td>
                    <div class="celula-empilhada numeros">
                        <strong>${formatarMoeda(imp.custoTotal)}</strong>
                        <span class="sub-celula">${formatarMoeda(imp.precoPorHoraEfetivo)}/h</span>
                    </div>
                </td>
                <td>${gerarStatusHtml(imp.status)}</td>
                <td>
                    <div class="acoes-celula">
                        <button type="button" class="btn-editar-suave" onclick="editarStatusImpressao(${imp.id}, '${pecaEscapada}', '${imp.status}')">Editar</button>
                        <button type="button" class="btn-perigo-suave" onclick="excluirRegistro('/api/impressoes/', ${imp.id})">Estornar</button>
                    </div>
                </td>
            </tr>
        `;
    }
}

function editarStatusImpressao(id, nomePeca, statusAtual) {
    document.getElementById("editImpId").value = id;
    document.getElementById("editImpTexto").value = "#" + id + " " + nomePeca;
    document.getElementById("editImpStatus").value = statusAtual;
    document.getElementById("boxEditarImpressao").classList.remove("oculto");
}

function cancelarEdicaoImpressao() {
    document.getElementById("editImpId").value = "";
    document.getElementById("boxEditarImpressao").classList.add("oculto");
}

async function salvarStatusImpressao() {
    const token = obterToken();
    if (!token) {
        abrirModal("modalJwt");
        mostrarAvisoModalJwt("Entre para editar o status da impressão.", "erro");
        return;
    }

    const id = document.getElementById("editImpId").value;
    const novoStatus = document.getElementById("editImpStatus").value;

    const res = await requisitarApi("/api/impressoes/" + id + "/status", {
        method: "PUT",
        headers: { "Content-Type": "application/json", "Authorization": "Bearer " + token },
        body: JSON.stringify(novoStatus)
    });

    if (res.ok) {
        mostrarAviso("Status da impressão atualizado com sucesso.", "sucesso");
        cancelarEdicaoImpressao();
        carregarTudo();
    } else {
        const msg = (res.dados && res.dados.erro) ? res.dados.erro : "Erro ao atualizar status da impressão.";
        mostrarAviso(msg, "erro");
    }
}

async function registrarImpressao() {
    const token = obterToken();
    if (!token) {
        abrirModal("modalJwt");
        mostrarAvisoModalJwt("Entre para lançar impressões.", "erro");
        return;
    }

    const filamentoId = parseInt(document.getElementById("impFilamento").value, 10);
    const impressoraId = parseInt(document.getElementById("impImpressora").value, 10);
    const horasDecimais = obterHorasDecimaisTimer("imp");
    const qtdProduzida = parseInt(document.getElementById("impQtd").value, 10);
    const gramasConsumidas = parseFloat(document.getElementById("impGramas").value);

    if (isNaN(filamentoId) || isNaN(impressoraId)) {
        mostrarAviso("Cadastre ao menos um filamento e uma impressora primeiro.", "erro");
        return;
    }
    if (isNaN(qtdProduzida) || qtdProduzida < 1) {
        mostrarAviso("A quantidade de peças produzidas deve ser ao menos 1.", "erro");
        return;
    }
    if (isNaN(gramasConsumidas) || gramasConsumidas <= 0) {
        mostrarAviso("As gramas consumidas devem ser maiores que zero.", "erro");
        return;
    }
    if (horasDecimais <= 0) {
        mostrarAviso("Informe um tempo maior que zero no relógio de impressão.", "erro");
        return;
    }

    const produtoVal = document.getElementById("impProduto").value;
    const corpo = {
        nomePeca: document.getElementById("impNomePeca").value,
        filamentoId: filamentoId,
        impressoraId: impressoraId,
        produtoEstoqueId: produtoVal ? parseInt(produtoVal, 10) : null,
        quantidadeProduzida: qtdProduzida,
        gramasConsumidas: gramasConsumidas,
        tempoImpressaoHoras: horasDecimais,
        status: document.getElementById("impStatus").value
    };

    const res = await requisitarApi("/api/impressoes", {
        method: "POST",
        headers: { "Content-Type": "application/json", "Authorization": "Bearer " + token },
        body: JSON.stringify(corpo)
    });

    if (res.ok) {
        document.getElementById("impNomePeca").value = "";
        alternarPainelForm("painelFormImpressao", false);
        mostrarAviso("Impressão lançada e estoque atualizado com sucesso.", "sucesso");
        await carregarTudo();
    } else {
        mostrarAviso(obterMensagemErro(res.dados, "Erro ao lançar impressão."), "erro");
    }
}

async function carregarVendas() {
    const res = await requisitarApi("/api/vendas-marketplace");
    if (!res.ok || !Array.isArray(res.dados)) {
        return;
    }
    const lista = res.dados;
    const tbody = document.getElementById("tabelaVendas");
    tbody.innerHTML = "";

    if (lista.length === 0) {
        tbody.innerHTML = `<tr><td colspan="9" class="mensagem-vazia">Nenhum pedido registrado ainda.</td></tr>`;
        return;
    }

    for (let i = 0; i < lista.length; i++) {
        const v = lista[i];
        const nomeProd = v.produtoEstoque ? v.produtoEstoque.nome : "Sem produto";
        tbody.innerHTML += `
            <tr>
                <td>${v.canal}</td>
                <td class="numeros">${v.codigoPedidoExterno}</td>
                <td>${nomeProd}</td>
                <td class="numeros">${v.quantidadeVendida}</td>
                <td class="numeros">${formatarMoeda(v.valorBruto)}</td>
                <td class="numeros">${formatarMoeda(v.valorTaxa)} (${v.taxaMarketplacePercentual}%)</td>
                <td class="numeros">${formatarMoeda(v.valorLiquido)}</td>
                <td class="numeros"><strong>${formatarMoeda(v.lucroEstimado)}</strong></td>
                <td><button type="button" class="btn-perigo-suave" onclick="excluirRegistro('/api/vendas-marketplace/', ${v.id})">Estornar</button></td>
            </tr>
        `;
    }
}

async function registrarVenda() {
    const token = obterToken();
    if (!token) {
        abrirModal("modalJwt");
        mostrarAvisoModalJwt("Entre para adicionar pedidos.", "erro");
        return;
    }

    const codigoPedido = document.getElementById("vendaCodigo").value.trim();
    const produtoVal = document.getElementById("vendaProduto").value;
    const valorManual = document.getElementById("vendaValorUnitario").value;
    const qtdVendida = parseInt(document.getElementById("vendaQtd").value, 10);

    if (!codigoPedido) {
        mostrarAviso("Informe o código do pedido.", "erro");
        return;
    }

    if (!produtoVal) {
        mostrarAviso("Selecione ou cadastre um produto a pronta entrega primeiro.", "erro");
        return;
    }

    if (isNaN(qtdVendida) || qtdVendida < 1) {
        mostrarAviso("A quantidade vendida deve ser ao menos 1.", "erro");
        return;
    }

    if (valorManual !== "" && parseFloat(valorManual) <= 0) {
        mostrarAviso("O valor unitário deve ser maior que zero.", "erro");
        return;
    }

    const corpo = {
        canal: document.getElementById("vendaCanal").value,
        codigoPedidoExterno: codigoPedido,
        produtoEstoqueId: parseInt(produtoVal, 10),
        quantidadeVendida: qtdVendida,
        valorUnitarioPersonalizado: valorManual !== "" ? parseFloat(valorManual) : null,
        statusPedido: "Pago"
    };

    const res = await requisitarApi("/api/vendas-marketplace", {
        method: "POST",
        headers: { "Content-Type": "application/json", "Authorization": "Bearer " + token },
        body: JSON.stringify(corpo)
    });

    if (res.ok) {
        document.getElementById("vendaCodigo").value = "";
        document.getElementById("vendaValorUnitario").value = "";
        document.getElementById("vendaQtd").value = "1";
        alternarPainelForm("painelFormVenda", false);
        mostrarAviso("Pedido adicionado e estoque de pronta entrega atualizado.", "sucesso");
        await carregarTudo();
    } else {
        mostrarAviso(obterMensagemErro(res.dados, "Erro ao adicionar pedido."), "erro");
    }
}

async function carregarInsumos() {
    const res = await requisitarApi("/api/insumos");
    if (!res.ok || !Array.isArray(res.dados)) {
        return;
    }
    const lista = res.dados;
    cacheInsumos = lista;
    const tbody = document.getElementById("tabelaInsumos");
    tbody.innerHTML = "";

    if (lista.length === 0) {
        tbody.innerHTML = `<tr><td colspan="7" class="mensagem-vazia">Nenhum insumo cadastrado.</td></tr>`;
        return;
    }

    for (let i = 0; i < lista.length; i++) {
        const ins = lista[i];
        tbody.innerHTML += `
            <tr>
                <td>${ins.nome}</td>
                <td>${ins.categoria}</td>
                <td class="numeros">${ins.quantidadeAtual}</td>
                <td class="numeros">${ins.quantidadeMinima}</td>
                <td class="numeros">${formatarMoeda(ins.custoUnitario)}</td>
                <td>${gerarStatusHtml(ins.status)}</td>
                <td>
                    <div class="acoes-celula">
                        <button type="button" class="btn-editar-suave" onclick="editarInsumo(${ins.id})">Editar</button>
                        <button type="button" class="btn-perigo-suave" onclick="excluirRegistro('/api/insumos/', ${ins.id})">Excluir</button>
                    </div>
                </td>
            </tr>
        `;
    }
}

async function editarInsumo(id) {
    const res = await requisitarApi("/api/insumos/" + id);
    if (!res.ok || !res.dados) {
        mostrarAviso("Não foi possível carregar o insumo para edição.", "erro");
        return;
    }

    const ins = res.dados;
    document.getElementById("insId").value = ins.id;
    document.getElementById("insNome").value = ins.nome;
    document.getElementById("insCategoria").value = ins.categoria;
    document.getElementById("insQtd").value = ins.quantidadeAtual;
    document.getElementById("insMinimo").value = ins.quantidadeMinima;
    document.getElementById("insCusto").value = ins.custoUnitario;

    document.getElementById("tituloFormInsumo").innerText = "Editando insumo #" + ins.id;
    document.getElementById("btnSalvarInsumo").innerText = "Salvar alterações";
    alternarPainelForm("painelFormInsumo", true);
    window.scrollTo(0, 0);
}

function limparFormInsumo(fecharPainel) {
    document.getElementById("insId").value = "";
    document.getElementById("insNome").value = "";
    document.getElementById("insCategoria").value = "";
    document.getElementById("insQtd").value = "20";
    document.getElementById("insMinimo").value = "10";
    document.getElementById("insCusto").value = "2.50";

    document.getElementById("tituloFormInsumo").innerText = "Cadastrar insumo";
    document.getElementById("btnSalvarInsumo").innerText = "Cadastrar insumo";
    if (fecharPainel) {
        alternarPainelForm("painelFormInsumo", false);
    }
}

async function salvarInsumo() {
    const token = obterToken();
    if (!token) {
        abrirModal("modalJwt");
        mostrarAvisoModalJwt("Entre para salvar o insumo.", "erro");
        return;
    }

    const id = document.getElementById("insId").value;
    const qtdAtual = parseInt(document.getElementById("insQtd").value, 10);
    const qtdMinima = parseInt(document.getElementById("insMinimo").value, 10);
    const custoUnitario = parseFloat(document.getElementById("insCusto").value);

    if (isNaN(qtdAtual) || qtdAtual < 0 || isNaN(qtdMinima) || qtdMinima < 0) {
        mostrarAviso("As quantidades não podem ser negativas.", "erro");
        return;
    }
    if (isNaN(custoUnitario) || custoUnitario <= 0) {
        mostrarAviso("O custo unitário deve ser maior que zero.", "erro");
        return;
    }

    const corpo = {
        nome: document.getElementById("insNome").value,
        categoria: document.getElementById("insCategoria").value,
        quantidadeAtual: qtdAtual,
        quantidadeMinima: qtdMinima,
        custoUnitario: custoUnitario
    };

    let metodo = "POST";
    let endereco = "/api/insumos";
    if (id) {
        metodo = "PUT";
        endereco = "/api/insumos/" + id;
    }

    const res = await requisitarApi(endereco, {
        method: metodo,
        headers: { "Content-Type": "application/json", "Authorization": "Bearer " + token },
        body: JSON.stringify(corpo)
    });

    if (res.ok) {
        mostrarAviso(id ? "Insumo atualizado com sucesso." : "Insumo cadastrado com sucesso.", "sucesso");
        limparFormInsumo(true);
        await carregarTudo();
    } else {
        mostrarAviso(obterMensagemErro(res.dados, "Erro ao salvar insumo. Confira os campos."), "erro");
    }
}

function formatarDataHora(textoData) {
    if (!textoData) {
        return "Sem data";
    }
    const data = new Date(textoData);
    if (isNaN(data.getTime())) {
        return "Sem data";
    }
    const dia = formatarDoisDigitos(data.getDate());
    const mes = formatarDoisDigitos(data.getMonth() + 1);
    const ano = data.getFullYear();
    const hora = formatarDoisDigitos(data.getHours());
    const minuto = formatarDoisDigitos(data.getMinutes());
    return dia + "/" + mes + "/" + ano + " " + hora + ":" + minuto;
}

function resolverItemMovimentacao(tipoItem, itemId) {
    if (tipoItem === "Filamento") {
        for (let i = 0; i < cacheFilamentos.length; i++) {
            const f = cacheFilamentos[i];
            if (f.id === itemId) {
                const nomeMat = f.material ? f.material.nome : "Sem material";
                return `<span class="bolinha-cor" style="background:${f.codigoCorHex};"></span>${f.marca} ${f.cor} (${nomeMat})`;
            }
        }
    } else if (tipoItem === "Produto") {
        for (let i = 0; i < cacheProdutos.length; i++) {
            const p = cacheProdutos[i];
            if (p.id === itemId) {
                return `${p.nome} (${p.sku})`;
            }
        }
    } else if (tipoItem === "Insumo") {
        for (let i = 0; i < cacheInsumos.length; i++) {
            const ins = cacheInsumos[i];
            if (ins.id === itemId) {
                return ins.nome;
            }
        }
    }
    return tipoItem + " #" + itemId;
}

function formatarMotivoMovimentacao(texto) {
    if (!texto) {
        return "";
    }
    return texto.replace(/\(Concluida\)/g, "(Concluída)").replace(/\bSaida\b/g, "Saída");
}

function filtrarMovimentacoes(tipo) {
    filtroMovimentacaoAtual = tipo;
    const opcoes = ["Todos", "Filamento", "Produto", "Insumo"];
    for (let i = 0; i < opcoes.length; i++) {
        const btn = document.getElementById("filtroMov-" + opcoes[i]);
        if (opcoes[i] === tipo) {
            btn.classList.add("ativo");
        } else {
            btn.classList.remove("ativo");
        }
    }
    renderizarMovimentacoes();
}

function resolverTextoSimplesMovimentacao(tipoItem, itemId) {
    if (tipoItem === "Filamento") {
        for (let i = 0; i < cacheFilamentos.length; i++) {
            const f = cacheFilamentos[i];
            if (f.id === itemId) {
                const nomeMat = f.material ? f.material.nome : "Sem material";
                return f.marca + " " + f.cor + " (" + nomeMat + ")";
            }
        }
    } else if (tipoItem === "Produto") {
        for (let i = 0; i < cacheProdutos.length; i++) {
            const p = cacheProdutos[i];
            if (p.id === itemId) {
                return p.nome + " (" + p.sku + ")";
            }
        }
    } else if (tipoItem === "Insumo") {
        for (let i = 0; i < cacheInsumos.length; i++) {
            const ins = cacheInsumos[i];
            if (ins.id === itemId) {
                return ins.nome;
            }
        }
    }
    return tipoItem + " #" + itemId;
}

function editarMovimentacao(id) {
    let mov = null;
    for (let i = 0; i < cacheMovimentacoes.length; i++) {
        if (cacheMovimentacoes[i].id === id) {
            mov = cacheMovimentacoes[i];
            break;
        }
    }

    if (!mov) {
        mostrarAviso("Movimentação não encontrada.", "erro");
        return;
    }

    document.getElementById("editMovId").value = mov.id;
    document.getElementById("editMovTipoItem").value = mov.tipoItem;
    document.getElementById("editMovItemId").value = mov.itemId;
    document.getElementById("editMovItemTexto").value = resolverTextoSimplesMovimentacao(mov.tipoItem, mov.itemId);
    document.getElementById("editMovTipo").value = mov.tipoMovimentacao;
    document.getElementById("editMovQtd").value = mov.quantidade;
    document.getElementById("editMovMotivo").value = mov.motivo || "";
    document.getElementById("boxEditarMovimentacao").classList.remove("oculto");
}

function cancelarEdicaoMovimentacao() {
    document.getElementById("editMovId").value = "";
    document.getElementById("boxEditarMovimentacao").classList.add("oculto");
}

async function salvarMovimentacaoEditada() {
    const token = obterToken();
    if (!token) {
        abrirModal("modalJwt");
        mostrarAvisoModalJwt("Entre para editar o histórico.", "erro");
        return;
    }

    const id = document.getElementById("editMovId").value;
    const qtd = parseFloat(document.getElementById("editMovQtd").value);
    if (isNaN(qtd) || qtd <= 0) {
        mostrarAviso("A quantidade deve ser maior que zero.", "erro");
        return;
    }

    const corpo = {
        tipoItem: document.getElementById("editMovTipoItem").value,
        itemId: parseInt(document.getElementById("editMovItemId").value, 10),
        tipoMovimentacao: document.getElementById("editMovTipo").value,
        quantidade: qtd,
        motivo: document.getElementById("editMovMotivo").value
    };

    const res = await requisitarApi("/api/movimentacoes/" + id, {
        method: "PUT",
        headers: { "Content-Type": "application/json", "Authorization": "Bearer " + token },
        body: JSON.stringify(corpo)
    });

    if (res.ok) {
        mostrarAviso("Movimentação atualizada com sucesso.", "sucesso");
        cancelarEdicaoMovimentacao();
        await carregarTudo();
    } else {
        mostrarAviso(obterMensagemErro(res.dados, "Erro ao atualizar movimentação."), "erro");
    }
}

async function limparHistoricoMovimentacoes() {
    const token = obterToken();
    if (!token) {
        abrirModal("modalJwt");
        mostrarAvisoModalJwt("Entre como Admin para apagar o histórico.", "erro");
        return;
    }

    if (!confirm("Deseja realmente apagar todo o histórico de movimentações?")) {
        return;
    }

    const res = await requisitarApi("/api/movimentacoes/limpar", {
        method: "DELETE",
        headers: { "Authorization": "Bearer " + token }
    });

    if (res.ok) {
        cancelarEdicaoMovimentacao();
        mostrarAviso("Histórico de movimentações apagado com sucesso.", "sucesso");
        await carregarTudo();
    } else {
        mostrarAviso(obterMensagemErro(res.dados, "Não foi possível apagar o histórico. Verifique se o token é de Admin."), "erro");
    }
}

function renderizarMovimentacoes() {
    const tbody = document.getElementById("tabelaMovimentacoes");
    tbody.innerHTML = "";
    let exibidos = 0;

    for (let i = cacheMovimentacoes.length - 1; i >= 0; i--) {
        const m = cacheMovimentacoes[i];
        if (filtroMovimentacaoAtual !== "Todos" && m.tipoItem !== filtroMovimentacaoAtual) {
            continue;
        }

        const ehEntrada = m.tipoMovimentacao === "Entrada";
        const badgeTipo = ehEntrada
            ? `<span class="status-celula status-ok">Entrada</span>`
            : `<span class="status-celula status-erro">Saída</span>`;
        const unidade = m.tipoItem === "Filamento" ? " g" : " un";
        const valorQtd = Number(m.quantidade).toFixed(0);
        const sinal = ehEntrada ? "+" : "-";
        const classeQtd = ehEntrada ? "qtd-entrada" : "qtd-saida";

        tbody.innerHTML += `
            <tr>
                <td class="numeros">${formatarDataHora(m.dataMovimentacao)}</td>
                <td>${resolverItemMovimentacao(m.tipoItem, m.itemId)}</td>
                <td>${m.tipoItem}</td>
                <td>${badgeTipo}</td>
                <td class="numeros ${classeQtd}">${sinal}${valorQtd}${unidade}</td>
                <td>${formatarMotivoMovimentacao(m.motivo)}</td>
                <td>
                    <div class="acoes-celula">
                        <button type="button" class="btn-editar-suave" onclick="editarMovimentacao(${m.id})">Editar</button>
                        <button type="button" class="btn-perigo-suave" onclick="excluirRegistro('/api/movimentacoes/', ${m.id})">Excluir</button>
                    </div>
                </td>
            </tr>
        `;
        exibidos++;
    }

    if (exibidos === 0) {
        tbody.innerHTML = `<tr><td colspan="7" class="mensagem-vazia">Nenhuma movimentação encontrada para este filtro.</td></tr>`;
    }
}

async function carregarMovimentacoes() {
    const res = await requisitarApi("/api/movimentacoes");
    if (!res.ok || !Array.isArray(res.dados)) {
        return;
    }
    cacheMovimentacoes = res.dados;
    renderizarMovimentacoes();
}

async function excluirRegistro(urlBase, id) {
    const token = obterToken();
    if (!token) {
        abrirModal("modalJwt");
        mostrarAvisoModalJwt("Entre como Admin para excluir registros.", "erro");
        return;
    }

    if (!confirm("Deseja realmente excluir este registro?")) {
        return;
    }

    const res = await requisitarApi(urlBase + id, {
        method: "DELETE",
        headers: { "Authorization": "Bearer " + token }
    });

    if (res.ok) {
        mostrarAviso("Registro removido com sucesso.", "sucesso");
        await carregarTudo();
    } else {
        const msg = (res.dados && res.dados.erro) ? res.dados.erro : "Não foi possível remover. Verifique se o token é de Admin.";
        mostrarAviso(msg, "erro");
    }
}

async function carregarTudo() {
    await Promise.all([
        carregarResumo(),
        carregarConfiguracao(),
        carregarMateriais(),
        carregarFilamentos(),
        carregarImpressoras(),
        carregarProdutos(),
        carregarImpressoes(),
        carregarVendas(),
        carregarInsumos()
    ]);
    await carregarMovimentacoes();

    const modalAlertas = document.getElementById("modalAlertas");
    if (modalAlertas && !modalAlertas.classList.contains("oculto")) {
        await carregarAlertas();
    }
}

function inicializarInterface() {
    restaurarSessao();
    protegerCamposNumericos();

    document.addEventListener("keydown", function (evento) {
        if (evento.key === "Escape") {
            fecharModal("modalJwt");
            fecharModal("modalAlertas");
            fecharModal("modalPlano");
        }
    });

    carregarTudo();
}

inicializarInterface();