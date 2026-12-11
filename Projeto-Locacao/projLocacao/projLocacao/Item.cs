using System;

namespace projLocacao
{
    // Unidade física do estoque, identificada pelo número de patrimônio.
    internal class Item
    {
        private int patrimonio;
        private bool avariado;
        private TipoEquipamento tipo;

        public int Patrimonio { get => patrimonio; set => patrimonio = value; }
        public bool Avariado { get => avariado; set => avariado = value; }
        public TipoEquipamento Tipo { get => tipo; set => tipo = value; }

        public Item(int patrimonio, bool avariado)
        {
            this.patrimonio = patrimonio;
            this.avariado = avariado;
        }

        public Item(int patrimonio) : this(patrimonio, false)
        { }

        public Item() : this(0, false)
        { }

        public override string ToString()
        {
            string nomeTipo = tipo != null ? tipo.Descricao : "?";
            return "Patrimônio " + patrimonio + " (" + nomeTipo + ")" + (avariado ? " [AVARIADO]" : "");
        }

        // Compara pelo número de patrimônio.
        public override bool Equals(object obj)
        {
            Item outro = obj as Item;
            return outro != null && this.patrimonio == outro.patrimonio;
        }

        public override int GetHashCode()
        {
            return patrimonio.GetHashCode();
        }
    }
}
