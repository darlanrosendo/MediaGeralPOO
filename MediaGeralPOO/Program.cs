// Importa os namespaces necessários para funcionalidades básicas, como entrada, saída e manipulação de coleções
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// Define o namespace 'MediaGeralPOO', usado para organizar o código e evitar conflitos entre nomes de classes
namespace MediaGeralPOO
{
    // Declara uma classe interna chamada 'Program', que contém o ponto de entrada do programa
    internal class Program
    {
        // Define o método 'Main', que é o ponto de entrada da aplicação
        static void Main(string[] args)
        {
            // Define o título da janela do console
            Console.Title = "### Média Geral dos Alunos ###";

            // Solicita ao usuário o número de alunos e converte a entrada para inteiro
            Console.Write("Quantos alunos? ");
            int nAlunos = int.Parse(Console.ReadLine());

            // Adiciona uma linha em branco para melhorar a organização visual
            Console.WriteLine();

            // Declara um array para armazenar objetos do tipo 'Aluno', com tamanho definido pelo número de alunos
            Aluno[] alunos = new Aluno[nAlunos];

            // Loop para coletar os dados de cada aluno
            for (int i = 0; i < alunos.Length; i++)
            {
                // Limpa o console para exibir uma nova seção
                Console.Clear();

                // Solicita o nome do aluno e lê a entrada do usuário
                Console.Write("Aluno #" + (i + 1) + " Nome..: ");
                string nome = Console.ReadLine();

                // Solicita o número de provas para o aluno e converte a entrada para inteiro
                Console.Write("Aluno #" + (i + 1) + " Provas: ");
                int provas = int.Parse(Console.ReadLine());

                // Cria uma instância da classe 'Aluno' com o nome e o número de provas fornecidos
                alunos[i] = new Aluno(nome, provas);

                // Exibe uma mensagem para o usuário inserir as notas do aluno
                Console.WriteLine("Insira as notas do aluno " + nome);
                // Chama o método 'InserirNotas' para coletar as notas do aluno
                alunos[i].InserirNotas();
            }

            // Limpa o console para exibir o resultado
            Console.Clear();

            // Declara uma variável para acumular a soma das médias dos alunos
            double mediaGeral = 0;

            // Percorre o array de alunos para exibir as informações e calcular a média geral
            foreach (Aluno aluno in alunos)
            {
                // Exibe o nome do aluno
                Console.WriteLine("Aluno: " + aluno.Nome);
                // Exibe a média calculada para o aluno
                Console.WriteLine("Média: " + aluno.Media);
                // Adiciona uma linha em branco para organização visual
                Console.WriteLine();

                // Acumula a média do aluno na variável 'mediaGeral'
                mediaGeral += aluno.Media;
            }

            // Calcula a média geral dividindo a soma acumulada pelo número de alunos
            double resultadoFinal = mediaGeral / alunos.Length;

            // Exibe a média geral dos alunos
            Console.WriteLine("Média geral dos alunos: " + resultadoFinal);

            // Aguarda o pressionamento de uma tecla antes de encerrar o programa
            Console.ReadKey();
        }
    }
}

