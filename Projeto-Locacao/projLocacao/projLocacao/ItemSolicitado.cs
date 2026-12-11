using System;

namespace projLocacao
{
    // Linha do contrato: tipo de equipamento e quantidade solicitada.
    internal class ItemSolicitado
    {
        private TipoEquipamento tipo;
        private int qtde;

        public TipoEquipamento Tipo { get => tipo; }
        public int Qtde { get => qtde; set => qtde = value; }

        public ItemSolicitado(TipoEquipamento tipo, int qtde)
        {
            this.tipo = tipo;
            this.qtde = qtde;
        }

        public double subtotalDiario()
        {
            return tipo.ValorDiaria * qtde;
        }

        public override string ToString()
        {
            return string.Format("{0} x {1} (R$ {2:F2}/dia cada)", qtde, tipo.Descricao, tipo.ValorDiaria);
        }
    }
}
