using System;
using System.Collections.Generic;

namespace projLocacao
{
    internal class Locadora
    {
        private List<TipoEquipamento> tipos;
        private List<Contrato> contratos;
        private int proxTipo;
        private int proxContrato;

        public List<TipoEquipamento> Tipos { get => tipos; }
        public List<Contrato> Contratos { get => contratos; }

        public Locadora()
        {
            tipos = new List<TipoEquipamento>();
            contratos = new List<Contrato>();
            proxTipo = 1;
            proxContrato = 1;
        }

        // ---------- tipos e itens ----------
        // O id do tipo é sequencial.
        public TipoEquipamento cadastrarTipo(string descricao, double valorDiaria)
        {
            if (string.IsNullOrWhiteSpace(descricao) || valorDiaria <= 0)
                return null;
            TipoEquipamento t = new TipoEquipamento(proxTipo, descricao.Trim(), valorDiaria);
            proxTipo++;
            tipos.Add(t);
            return t;
        }

        public TipoEquipamento pesquisarTipo(TipoEquipamento tipo)
        {
            int i = tipos.IndexOf(tipo);
            return i >= 0 ? tipos[i] : null;
        }

        // O patrimônio é único em toda a empresa.
        public bool cadastrarItem(TipoEquipamento tipo, Item item)
        {
            if (tipo == null || item == null || item.Patrimonio <= 0 ||
                pesquisarItem(item) != null)
                return false;
            return tipo.adicionarItem(item);
        }

        public Item pesquisarItem(Item item)
        {
            foreach (TipoEquipamento t in tipos)
            {
                int i = t.Itens.IndexOf(item);
                if (i >= 0)
                    return t.Itens[i];
            }
            return null;
        }

        // ---------- contratos ----------
        // Numera o contrato (sequencial) e o coloca nos controles.
        // Exige pelo menos um equipamento solicitado e retorno não anterior à saída.
        public bool registrarContrato(Contrato contrato)
        {
            if (contrato == null || contrato.Solicitados.Count == 0 ||
                contrato.DtRetorno.Date < contrato.DtSaida.Date)
                return false;
            contrato.Numero = proxContrato;
            proxContrato++;
            contratos.Add(contrato);
            return true;
        }

        public Contrato pesquisarContrato(Contrato contrato)
        {
            int i = contratos.IndexOf(contrato);
            return i >= 0 ? contratos[i] : null;
        }

        public List<Contrato> contratosLiberados()
        {
            return contratos.FindAll(c => c.Liberado);
        }

        // Após a devolução de todos os itens, o contrato sai dos controles.
        // Só remove contrato liberado e sem itens pendentes de devolução.
        public bool removerContrato(Contrato contrato)
        {
            Contrato achado = pesquisarContrato(contrato);
            if (achado == null || !achado.Liberado || achado.qtdeLiberados() > 0)
                return false;
            return contratos.Remove(achado);
        }
    }
}
