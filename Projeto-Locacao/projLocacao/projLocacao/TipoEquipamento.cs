using System;
using System.Collections.Generic;

namespace projLocacao
{
    internal class TipoEquipamento
    {
        private int id;
        private string descricao;
        private double valorDiaria;
        private List<Item> itens;           // todos os itens cadastrados do tipo
        private Queue<Item> disponiveis;    // fila de disponibilidade (rodízio)

        public int Id { get => id; set => id = value; }
        public string Descricao { get => descricao; set => descricao = value; }
        public double ValorDiaria { get => valorDiaria; set => valorDiaria = value; }
        public List<Item> Itens { get => itens; }

        public TipoEquipamento(int id, string descricao, double valorDiaria)
        {
            this.id = id;
            this.descricao = descricao;
            this.valorDiaria = valorDiaria;
            this.itens = new List<Item>();
            this.disponiveis = new Queue<Item>();
        }

        public TipoEquipamento(int id) : this(id, "", 0.0)
        { }

        public TipoEquipamento() : this(0, "", 0.0)
        { }

        // Cadastra o item no tipo. Item avariado fica no cadastro, mas não
        // entra na fila de disponibilidade (não pode ser locado).
        public bool adicionarItem(Item item)
        {
            if (item == null || itens.Contains(item))
                return false;
            item.Tipo = this;
            itens.Add(item);
            if (!item.Avariado)
                disponiveis.Enqueue(item);
            return true;
        }

        public int qtdeDisponivel()
        {
            return disponiveis.Count;
        }

        // Retira o primeiro item da fila de disponibilidade (null se não há).
        public Item retirar()
        {
            return disponiveis.Count == 0 ? null : disponiveis.Dequeue();
        }

        // Item devolvido volta para o FIM da fila (uso equânime dos itens).
        // Se estiver avariado, não volta a ficar disponível.
        public void devolver(Item item)
        {
            if (!item.Avariado)
                disponiveis.Enqueue(item);
        }

        // Situação do item: posição na fila, locado ou avariado.
        public string situacaoDoItem(Item item)
        {
            if (item.Avariado)
                return "avariado";
            Item[] fila = disponiveis.ToArray();
            for (int i = 0; i < fila.Length; i++)
                if (fila[i].Equals(item))
                    return "disponível (posição " + (i + 1) + " na fila)";
            return "locado";
        }

        public override string ToString()
        {
            return string.Format("{0} - {1} (R$ {2:F2}/dia)", id, descricao, valorDiaria);
        }

        public override bool Equals(object obj)
        {
            TipoEquipamento outro = obj as TipoEquipamento;
            return outro != null && this.id == outro.id;
        }

        public override int GetHashCode()
        {
            return id.GetHashCode();
        }
    }
}
