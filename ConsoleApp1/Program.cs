using System;

public class Program
{
    public static void Main()
    {
        string[] estudantes = new string[10];
        double[] notas = new double[10];
        int indice = 0;
        Console.Clear();
        bool rodando = true;
        while (rodando)
        {
            //menu principal:
            Console.WriteLine("Digite uma das opções abaixo:\n" +
                              "1 - Cadastrar aluno\n" +
                              "2 - Listar alunos\n" +
                              "3 - Média da turma\n" +
                              "4 - Buscar aluno\n" +
                              "5 - Sair");
            int escolha;
            if (!int.TryParse(Console.ReadLine(), out escolha))
            {
                Console.WriteLine("Opção inválida, digite apenas números!");
                Console.ReadKey();
                continue;
            }


            //menu de opções:
            switch (escolha)
            {
                //cadastrar nome do aluno:
                case 1:
                    if (indice < estudantes.Length)
                    {
                        string aluno = CadNome();
                        double nota = NotaAlu();
                        estudantes[indice] = aluno;
                        notas[indice] = nota;
                        Console.WriteLine("Aluno cadastrado com sucesso!");
                        indice++;
                    }
                    else
                    {
                        Console.WriteLine("Número de alunos atingido");
                    }

                    SubMenu();
                    break;
                //cadastrar nota do aluno:
                case 2:
                    Console.WriteLine("Alunos cadastrados:");
                    if (indice == 0)
                    {
                        Console.WriteLine("Nenhum aluno cadastrado.");
                    }
                    else
                    {
                        for (int i = 0; i < indice; i++)
                        {
                            Console.WriteLine($"{i + 1} - {estudantes[i]} | Nota: {notas[i]}");
                        }
                    }
                    SubMenu();
                    break;
                //media da truma:
                case 3:
                    if (indice == 0)
                    {
                        Console.WriteLine("Aluno não encontrado, ou não cadastrado");
                    }
                    else
                    {
                        double soma = 0;
                        for (int i = 0; i < indice; i++)
                        {
                            soma = +notas[i];
                        }
                        Console.WriteLine($"Média da turma: {soma / indice:F2}");
                    }
                    SubMenu();
                    break;
                //buscar aluno:
                case 4:
                    Console.WriteLine("Digite o nome do aluno que deseja buscar:");
                    string achar = Console.ReadLine();
                    bool achado = false;
                    for (int i = 0; i < indice; i++)
                    {
                        if (estudantes[i].Equals(achar, StringComparison.OrdinalIgnoreCase))
                        {
                            Console.WriteLine($"Aluno encontrado: {estudantes[i]} | Nota: {notas[i]}");
                            achado = true;
                            break;
                        }
                    }

                    if (!achado)
                    {
                        Console.WriteLine("Aluno não encontrado!");
                    }
                    SubMenu();
                    break;
                case 5:
                    Console.WriteLine("Saindo, até mais!");
                    rodando = false;
                    break;
                default:
                    Console.WriteLine("Ação não identificada, tente novamente!");
                    break;
            }
        }

        //MÉTODOS:
        //1:cadastrar nome e nota do aluno:
        static string CadNome()
        {
            Console.WriteLine("Digite o nome do aluno:");
            string nome = Console.ReadLine();
            return nome;
        }

        static double NotaAlu()
        {
            Console.WriteLine("Digite a nota do aluno:");
            return double.Parse(Console.ReadLine());
        }

        static void SubMenu()
        {
            Console.WriteLine("Digite 1 para voltar ao menu principal\n" +
                              "Digite 0 para sair");
            int saida;
            if (!int.TryParse(Console.ReadLine(), out saida))
                return;
            switch (saida)
            {
                case 1:
                    return;
                case 0:
                    Environment.Exit(0);
                    break;
                default:
                    Console.WriteLine("Opção invalida, digite novamente!");
                    break;
            }
        }
    }
}