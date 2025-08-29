// Importa os namespaces necessários para funcionalidades básicas, como entrada, saída e manipulação de coleções
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization.Formatters;
using System.Text;
using System.Threading.Tasks;

// Define um namespace chamado 'MediaGeralPOO', usado para organizar o código e evitar conflitos entre nomes de classes
namespace MediaGeralPOO
{
    // Declara uma classe chamada 'Aluno', que será usada para gerenciar dados de alunos
    class Aluno
    {
        // Propriedade pública chamada 'Nome', que permite armazenar e acessar o nome de um aluno
        public string Nome { get; private set; }

        // Campo privado do tipo array chamado '_notas', utilizado para armazenar as notas do aluno
        private double[] _notas;

        // Propriedade pública somente leitura que retorna a média das notas do aluno
        public double Media
        {
            get
            {
                // Retorna o valor calculado pelo método privado 'CalcularMedia'
                return CalcularMedia();
            }
        }

        // Construtor da classe 'Aluno', responsável por inicializar o nome do aluno e o número de provas (notas)
        public Aluno(string nome, int provas)
        {
            // Atribui o nome fornecido ao aluno
            Nome = nome;

            // Inicializa o array '_notas' com o tamanho especificado pelo número de provas
            _notas = new double[provas];
        }

        // Método público chamado 'InserirNotas', utilizado para solicitar ao usuário a entrada das notas do aluno
        public void InserirNotas()
        {
            // Percorre o array '_notas' para receber as notas do aluno
            for (int i = 0; i < _notas.Length; i++)
            {
                // Solicita ao usuário que insira uma nota correspondente à posição atual no array
                Console.Write("Nota #" + (i + 1) + ": ");

                // Lê o valor inserido pelo usuário e o converte para 'double', armazenando-o no array '_notas'
                _notas[i] = double.Parse(Console.ReadLine());
            }
        }

        // Método privado chamado 'CalcularMedia', responsável por calcular e retornar a média das notas
        private double CalcularMedia()
        {
            // Inicializa uma variável para acumular o total das notas
            double total = 0;

            // Percorre o array '_notas' e soma cada nota ao total
            for (int i = 0; i < _notas.Length; i++)
            {
                total += _notas[i]; // Adiciona o valor da nota ao total
            }

            // Calcula a média dividindo o total pelo número de notas e retorna o resultado
            return total / _notas.Length;
        }

        
    }
}



