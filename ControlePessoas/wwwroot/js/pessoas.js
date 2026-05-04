'use strict';

function formatarData(dateOnly) {
    if (!dateOnly) return '';
    const [y, m, d] = String(dateOnly).split('-');
    return `${d}/${m}/${y}`;
}

function formatarCep(cep) {
    const n = String(cep).replace(/\D/g, '');
    return n.length === 8 ? `${n.slice(0, 5)}-${n.slice(5)}` : cep;
}

function iniciais(nome) {
    return (nome || '?').split(' ').slice(0, 2).map(p => p[0]).join('').toUpperCase();
}

function toInputDate(dateOnly) {
    // dateOnly vem como "YYYY-MM-DD" do backend — formato correto para input[type=date]
    return dateOnly ? String(dateOnly).split('T')[0] : '';
}

function EnderecoVM(data) {
    const d = data || {};
    this.id          = d.id || null;
    this.logradouro  = ko.observable(d.logradouro  || '');
    this.numero      = ko.observable(d.numero      || '');
    this.complemento = ko.observable(d.complemento || '');
    this.bairro      = ko.observable(d.bairro      || '');
    this.cidade      = ko.observable(d.cidade      || '');
    this.uf          = ko.observable(d.uf          || '');
    this.cep         = ko.observable(d.cep         || '');

    this.enderecoFormatado = ko.computed(() => {
        const l = this.logradouro(), n = this.numero(), b = this.bairro();
        const c = this.cidade(), u = this.uf();
        if (!l) return 'Endereço incompleto';
        return `${l}, ${n} — ${b}, ${c}/${u}`;
    });
}

function PessoasViewModel() {
    const self = this;

    self.pessoas        = ko.observableArray([]);
    self.filtro         = ko.observable('');
    self.carregando     = ko.observable(true);
    self.salvando       = ko.observable(false);
    self.modalAberto    = ko.observable(false);
    self.modoEdicao     = ko.observable(false);
    self.mostrarEnds    = ko.observable({});

    self.toast          = ko.observable(null);
    self.toastTimer     = null;

    self.form = {
        id:             ko.observable(null),
        nome:           ko.observable(''),
        email:          ko.observable(''),
        dataNascimento: ko.observable(''),
        telefone:       ko.observable(''),
        enderecos:      ko.observableArray([])
    };

    self.erroModal      = ko.observable('');

    self.pessoasFiltradas = ko.computed(() => {
        const q = self.filtro().toLowerCase().trim();
        if (!q) return self.pessoas();

        return self.pessoas().filter(p =>
            p.nome.toLowerCase().includes(q) ||
            p.email.toLowerCase().includes(q)
        );
    });

    self.totalPessoas = ko.computed(() => self.pessoas().length);

    self.carregar = async function () {
        self.carregando(true);
        try {
            const res = await fetch('/Pessoas/list');
            if (!res.ok) throw new Error('Erro ao carregar pessoas');

            const data = await res.json();
            self.pessoas(data);
        } catch (e) {
            self.showToast('Erro ao carregar pessoas.', 'error');
        } finally {
            self.carregando(false);
        }
    };

    self.abrirModalNovo = function () {
        self.modoEdicao(false);
        self.erroModal('');
        self.form.id(null);
        self.form.nome('');
        self.form.email('');
        self.form.dataNascimento('');
        self.form.telefone('');
        self.form.enderecos([]);
        self.modalAberto(true);
    };

    self.abrirModalEditar = async function (pessoa) {
        self.modoEdicao(true);
        self.erroModal('');
        self.modalAberto(true);
        self.salvando(true);
        try {
            const res = await fetch(`/Pessoas/${pessoa.id}`);
            if (!res.ok) throw new Error();
            const data = await res.json();

            self.form.id(data.id);
            self.form.nome(data.nome);
            self.form.email(data.email);
            self.form.dataNascimento(toInputDate(data.dataNascimento));
            self.form.telefone(data.telefone || '');
            self.form.enderecos(data.enderecos.map(e => new EnderecoVM(e)));
        } catch {
            self.showToast('Erro ao carregar dados da pessoa.', 'error');
            self.modalAberto(false);
        } finally {
            self.salvando(false);
        }
    };

    self.fecharModal = function () {
        self.modalAberto(false);
        self.erroModal('');
    };

    self.adicionarEndereco = function () {
        self.form.enderecos.push(new EnderecoVM());
    };

    self.removerEndereco = function (end) {
        self.form.enderecos.remove(end);
    };

    self.buscarCep = async function (end) {
        const cep = end.cep().replace(/\D/g, '');
        if (cep.length !== 8) return;
        try {
            const res = await fetch(`https://viacep.com.br/ws/${cep}/json/`);
            const data = await res.json();
            if (data.erro) { self.showToast('CEP não encontrado.', 'error'); return; }

            end.logradouro(data.logradouro || '');
            end.bairro(data.bairro || '');
            end.cidade(data.localidade || '');
            end.uf(data.uf || '');
            end.cep(formatarCep(cep));
        } catch {
            self.showToast('Erro ao buscar CEP.', 'error');
        }
    };

    self.salvar = async function () {
        self.erroModal('');
        self.salvando(true);

        const isEdicao = self.modoEdicao();
        const url      = isEdicao ? `/Pessoas/${self.form.id()}` : '/Pessoas';
        const method   = isEdicao ? 'PUT' : 'POST';

        const enderecos = self.form.enderecos().map(e => ({
            id:          e.id || undefined,
            logradouro:  e.logradouro(),
            numero:      e.numero(),
            complemento: e.complemento(),
            bairro:      e.bairro(),
            cidade:      e.cidade(),
            uf:          e.uf(),
            cep:         e.cep()
        }));

        const payload = {
            nome:           self.form.nome(),
            email:          self.form.email(),
            dataNascimento: self.form.dataNascimento(),
            telefone:       self.form.telefone(),
            enderecos
        };

        try {
            const res = await fetch(url, {
                method,
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(payload)
            });

            const data = await res.json();
            if (!res.ok) {
                self.erroModal(data.message || 'Erro ao salvar.');
                return;
            }

            if (isEdicao) {
                const idx = self.pessoas().findIndex(p => p.id === data.id);
                if (idx !== -1) self.pessoas.splice(idx, 1, data);
            } else {
                self.pessoas.unshift(data);
            }

            self.fecharModal();
            self.showToast(isEdicao ? 'Pessoa atualizada com sucesso!' : 'Pessoa cadastrada com sucesso!', 'success');
        } catch {
            self.erroModal('Erro inesperado. Tente novamente.');
        } finally {
            self.salvando(false);
        }
    };

    self.excluir = async function (pessoa) {
        if (!confirm(`Deseja excluir "${pessoa.nome}"? Esta ação não pode ser desfeita.`)) return;
        try {
            const res = await fetch(`/Pessoas/${pessoa.id}`, { method: 'DELETE' });
            if (!res.ok) {
                const data = await res.json();
                self.showToast(data.message || 'Erro ao excluir.', 'error');
                return;
            }

            self.pessoas.remove(p => p.id === pessoa.id);
            self.showToast('Pessoa removida com sucesso.', 'success');
        } catch {
            self.showToast('Erro inesperado ao excluir.', 'error');
        }
    };

    self.toggleEnderecos = function (pessoaId) {
        const atual = self.mostrarEnds();
        const copia = { ...atual };
        copia[pessoaId] = !copia[pessoaId];
        self.mostrarEnds(copia);
    };

    self.endsMostrados = function (pessoaId) {
        return !!self.mostrarEnds()[pessoaId];
    };

    self.showToast = function (msg, tipo) {
        if (self.toastTimer) clearTimeout(self.toastTimer);
        self.toast({ msg, tipo });
        self.toastTimer = setTimeout(() => self.toast(null), 3500);
    };

    self.iniciais     = iniciais;
    self.formatarData = formatarData;
    self.formatarCep  = formatarCep;

    self.carregar();
}

ko.applyBindings(new PessoasViewModel());
