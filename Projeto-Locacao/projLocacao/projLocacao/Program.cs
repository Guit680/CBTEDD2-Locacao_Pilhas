using System;
using System.Collections.Generic;
using System.Globalization;

namespace projLocacao
{
    internal class Program
    {
        static Locadora locadora = new Locadora();

        static void Main(string[] args)
        {
            int op;
            do
            {
                Console.WriteLine();
                Console.WriteLine("===== LOCAÇÃO DE EQUIPAMENTOS =====");
                Console.WriteLine("0. Sair");
                Console.WriteLine("1. Cadastrar tipo de equipamento");
                Console.WriteLine("2. Consultar tipo de equipamento");
                Console.WriteLine("3. Cadastrar equipamento (item de um tipo)");
                Console.WriteLine("4. Registrar contrato de locação");
                Console.WriteLine("5. Consultar contratos de locação");
                Console.WriteLine("6. Liberar contrato de locação");
                Console.WriteLine("7. Consultar contratos liberados");
                Console.WriteLine("8. Devolver equipamentos de contrato liberado");
                op = lerInt("Opção: ");

                switch (op)
                {
                    case 0: Console.WriteLine("Encerrando..."); break;
                    case 1: cadastrarTipo(); break;
                    case 2: consultarTipo(); break;
                    case 3: cadastrarItem(); break;
                    case 4: registrarContrato(); break;
                    case 5: consultarContratos(); break;
                    case 6: liberarContrato(); break;
                    case 7: consultarLiberados(); break;
                    case 8: devolverContrato(); break;
                    default: Console.WriteLine("Opção inválida!"); break;
                }
            } while (op != 0);
        }

        // ---------- tipos e itens ----------
        static void cadastrarTipo()
        {
            Console.Write("Descrição do tipo (ex.: Computador): ");
            string desc = Console.ReadLine();
            double valor = lerDouble("Valor da diária (R$): ");

            TipoEquipamento t = locadora.cadastrarTipo(desc, valor);
            if (t == null)
                Console.WriteLine("Dados inválidos (descrição vazia ou valor menor ou igual a zero)!");
            else
                Console.WriteLine("Tipo cadastrado: {0}", t);
        }

        static void consultarTipo()
        {
            TipoEquipamento t = pedirTipo("Tipo");
            if (t == null) return;

            Console.WriteLine(t);
            Console.WriteLine("Itens cadastrados: {0} | Disponíveis: {1}", t.Itens.Count, t.qtdeDisponivel());
            if (t.Itens.Count == 0)
                Console.WriteLine("  (nenhum item cadastrado)");
            foreach (Item i in t.Itens)
                Console.WriteLine("  Patrimônio {0} - {1}", i.Patrimonio, t.situacaoDoItem(i));
        }

        static void cadastrarItem()
        {
            TipoEquipamento t = pedirTipo("Tipo do equipamento");
            if (t == null) return;

            int pat = lerInt("Nº do patrimônio: ");
            bool avariado = lerSimNao("O item está avariado? (s/n): ");

            if (locadora.cadastrarItem(t, new Item(pat, avariado)))
                Console.WriteLine(avariado
                    ? "Item cadastrado como AVARIADO (não poderá ser locado)."
                    : "Item cadastrado e disponível para locação.");
            else
                Console.WriteLine("Não foi possível cadastrar: patrimônio inválido ou já existente!");
        }

        // ---------- contratos ----------
        static void registrarContrato()
        {
            if (locadora.Tipos.Count == 0)
            {
                Console.WriteLine("Cadastre ao menos um tipo de equipamento antes!");
                return;
            }

            Console.Write("Cliente: ");
            string cliente = Console.ReadLine();
            DateTime saida = lerData("Data de saída (dd/mm/aaaa): ");
            DateTime retorno = lerData("Data de retorno (dd/mm/aaaa): ");
            if (retorno.Date < saida.Date)
            {
                Console.WriteLine("O retorno não pode ser anterior à saída!");
                return;
            }

            Contrato c = new Contrato(0, cliente, saida, retorno);
            while (true)
            {
                listarTipos();
                int idTipo = lerInt("Id do tipo a locar (0 para concluir): ");
                if (idTipo == 0) break;

                TipoEquipamento t = locadora.pesquisarTipo(new TipoEquipamento(idTipo));
                if (t == null)
                {
                    Console.WriteLine("Tipo não encontrado!");
                    continue;
                }
                int qtde = lerInt("Quantidade: ");
                if (qtde <= 0)
                {
                    Console.WriteLine("A quantidade deve ser maior que zero!");
                    continue;
                }
                c.adicionarSolicitacao(t, qtde);
            }

            if (locadora.registrarContrato(c))
                Console.WriteLine("Contrato nº {0} registrado. Valor previsto: R$ {1:F2} ({2} diária(s)).",
                    c.Numero, c.calcularValor(), c.dias());
            else
                Console.WriteLine("Contrato não registrado: informe ao menos um equipamento.");
        }

        static void consultarContratos()
        {
            Console.WriteLine("=== Contratos: {0} ===", locadora.Contratos.Count);
            foreach (Contrato c in locadora.Contratos)
            {
                Console.WriteLine(c);
                foreach (ItemSolicitado s in c.Solicitados)
                    Console.WriteLine("     " + s);
                Console.WriteLine("     Valor previsto: R$ {0:F2} ({1} diária(s))", c.calcularValor(), c.dias());
            }
        }

        static void liberarContrato()
        {
            Contrato c = pedirContrato("Nº do contrato a liberar: ");
            if (c == null) return;
            if (c.Liberado)
            {
                Console.WriteLine("Este contrato já foi liberado!");
                return;
            }

            if (!c.liberar())
            {
                Console.WriteLine("Contrato NÃO liberado: estoque disponível insuficiente.");
                foreach (ItemSolicitado s in c.Solicitados)
                    if (s.Tipo.qtdeDisponivel() < s.Qtde)
                        Console.WriteLine("  {0}: solicitado {1}, disponível {2}",
                            s.Tipo.Descricao, s.Qtde, s.Tipo.qtdeDisponivel());
                return;
            }

            Console.WriteLine("Contrato {0} liberado. Itens retirados:", c.Numero);
            foreach (Item i in c.itensLiberados())
                Console.WriteLine("  " + i);
        }

        static void consultarLiberados()
        {
            List<Contrato> lista = locadora.contratosLiberados();
            Console.WriteLine("=== Contratos liberados: {0} ===", lista.Count);
            foreach (Contrato c in lista)
            {
                Console.WriteLine(c);
                Console.WriteLine("     Itens com o cliente (próximo a devolver primeiro):");
                foreach (Item i in c.itensLiberados())
                    Console.WriteLine("       " + i);
            }
        }

        // Devolve todos os itens, um a um, na ordem da pilha; ao final informa o
        // valor devido e remove o contrato dos controles.
        static void devolverContrato()
        {
            Contrato c = pedirContrato("Nº do contrato a devolver: ");
            if (c == null) return;
            if (!c.Liberado)
            {
                Console.WriteLine("Este contrato ainda não foi liberado!");
                return;
            }

            Console.WriteLine("Devolução do contrato {0} ({1} item(ns)):", c.Numero, c.qtdeLiberados());
            while (c.qtdeLiberados() > 0)
            {
                Item proximo = c.proximoDevolucao();
                bool avariado = lerSimNao("  " + proximo + " - voltou avariado? (s/n): ");
                c.devolverItem(avariado);
            }

            Console.WriteLine("Todos os itens foram devolvidos.");
            Console.WriteLine("VALOR DEVIDO: R$ {0:F2} ({1} diária(s))", c.calcularValor(), c.dias());
            locadora.removerContrato(c);
            Console.WriteLine("Contrato {0} removido dos controles.", c.Numero);
        }

        // ---------- auxiliares ----------
        static void listarTipos()
        {
            Console.WriteLine("Tipos de equipamento:");
            foreach (TipoEquipamento t in locadora.Tipos)
                Console.WriteLine("  {0} - {1} disponível(is)", t, t.qtdeDisponivel());
        }

        static TipoEquipamento pedirTipo(string rotulo)
        {
            if (locadora.Tipos.Count == 0)
            {
                Console.WriteLine("Nenhum tipo cadastrado!");
                return null;
            }
            listarTipos();
            TipoEquipamento t = locadora.pesquisarTipo(new TipoEquipamento(lerInt(rotulo + " (id): ")));
            if (t == null)
                Console.WriteLine("Tipo não encontrado!");
            return t;
        }

        static Contrato pedirContrato(string msg)
        {
            Contrato c = locadora.pesquisarContrato(new Contrato(lerInt(msg)));
            if (c == null)
                Console.WriteLine("Contrato não encontrado!");
            return c;
        }

        static bool lerSimNao(string msg)
        {
            Console.Write(msg);
            string r = Console.ReadLine().Trim().ToLower();
            while (r != "s" && r != "n")
            {
                Console.Write("Responda s ou n. " + msg);
                r = Console.ReadLine().Trim().ToLower();
            }
            return r == "s";
        }

        // Aceita vírgula ou ponto como separador decimal.
        static double lerDouble(string msg)
        {
            double v;
            Console.Write(msg);
            while (!double.TryParse(Console.ReadLine().Trim().Replace(',', '.'),
                       NumberStyles.Float, CultureInfo.InvariantCulture, out v))
            {
                Console.Write("Valor inválido. " + msg);
            }
            return v;
        }

        static DateTime lerData(string msg)
        {
            DateTime d;
            Console.Write(msg);
            while (!DateTime.TryParseExact(Console.ReadLine().Trim(), "dd/MM/yyyy",
                       CultureInfo.InvariantCulture, DateTimeStyles.None, out d))
            {
                Console.Write("Data inválida. " + msg);
            }
            return d;
        }

        static int lerInt(string msg)
        {
            int v;
            Console.Write(msg);
            while (!int.TryParse(Console.ReadLine(), out v))
            {
                Console.Write("Valor inválido. " + msg);
            }
            return v;
        }
    }
}
