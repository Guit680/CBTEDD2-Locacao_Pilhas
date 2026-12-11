using System;
using System.Collections.Generic;

namespace projLocacao
{
    internal class Contrato
    {
        private int numero;
        private string cliente;
        private DateTime dtSaida;
        private DateTime dtRetorno;
        private List<ItemSolicitado> solicitados;   // tipos e quantidades pedidos
        private Stack<Item> liberados;               // itens retirados (pilha)
        private bool liberado;

        public int Numero { get => numero; set => numero = value; }
        public string Cliente { get => cliente; set => cliente = value; }
        public DateTime DtSaida { get => dtSaida; set => dtSaida = value; }
        public DateTime DtRetorno { get => dtRetorno; set => dtRetorno = value; }
        public List<ItemSolicitado> Solicitados { get => solicitados; }
        public bool Liberado { get => liberado; }

        public Contrato(int numero, string cliente, DateTime dtSaida, DateTime dtRetorno)
        {
            this.numero = numero;
            this.cliente = cliente;
            this.dtSaida = dtSaida;
            this.dtRetorno = dtRetorno;
            this.solicitados = new List<ItemSolicitado>();
            this.liberados = new Stack<Item>();
            this.liberado = false;
        }

        public Contrato(int numero) : this(numero, "", DateTime.Today, DateTime.Today)
        { }

        public Contrato() : this(0, "", DateTime.Today, DateTime.Today)
        { }

        // Pedir o mesmo tipo duas vezes soma as quantidades.
        public void adicionarSolicitacao(TipoEquipamento tipo, int qtde)
        {
            foreach (ItemSolicitado s in solicitados)
            {
                if (s.Tipo.Equals(tipo))
                {
                    s.Qtde += qtde;
                    return;
                }
            }
            solicitados.Add(new ItemSolicitado(tipo, qtde));
        }

        // Número de diárias: dias entre saída e retorno (mínimo 1).
        public int dias()
        {
            int d = (dtRetorno.Date - dtSaida.Date).Days;
            return d < 1 ? 1 : d;
        }

        // diárias x soma(valor da diária do tipo x quantidade)
        public double calcularValor()
        {
            double porDia = 0;
            foreach (ItemSolicitado s in solicitados)
                porDia += s.subtotalDiario();
            return porDia * dias();
        }

        // Há itens disponíveis (não avariados) para todos os tipos pedidos?
        public bool estoqueSuficiente()
        {
            foreach (ItemSolicitado s in solicitados)
                if (s.Tipo.qtdeDisponivel() < s.Qtde)
                    return false;
            return true;
        }

        // Retirada efetiva: tira os itens da fila de disponibilidade de cada
        // tipo e os empilha. Tudo ou nada: sem estoque para algum tipo, não libera.
        public bool liberar()
        {
            if (liberado || !estoqueSuficiente())
                return false;

            foreach (ItemSolicitado s in solicitados)
                for (int i = 0; i < s.Qtde; i++)
                    liberados.Push(s.Tipo.retirar());

            liberado = true;
            return true;
        }

        // Quantidade de itens ainda não devolvidos.
        public int qtdeLiberados()
        {
            return liberados.Count;
        }

        // Itens com o cliente, do topo da pilha (próximo a devolver) ao fundo.
        public Item[] itensLiberados()
        {
            return liberados.ToArray();
        }

        // Próximo item a ser devolvido (topo da pilha), sem retirar. Null se não há.
        public Item proximoDevolucao()
        {
            return liberados.Count == 0 ? null : liberados.Peek();
        }

        // Devolve o item do topo da pilha, registrando se voltou avariado.
        // Item sem avaria volta ao FIM da fila de disponibilidade do tipo.
        public Item devolverItem(bool avariado)
        {
            if (!liberado || liberados.Count == 0)
                return null;
            Item item = liberados.Pop();
            if (avariado)
                item.Avariado = true;
            item.Tipo.devolver(item);
            return item;
        }

        public override string ToString()
        {
            return string.Format("Contrato {0} - {1} - saída {2:dd/MM/yyyy}, retorno {3:dd/MM/yyyy} - {4}",
                numero, cliente, dtSaida, dtRetorno, liberado ? "LIBERADO" : "aguardando liberação");
        }

        public override bool Equals(object obj)
        {
            Contrato outro = obj as Contrato;
            return outro != null && this.numero == outro.numero;
        }

        public override int GetHashCode()
        {
            return numero.GetHashCode();
        }
    }
}
