using System;

namespace cusocs;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Informe a temperatura em °C: ");
        int temp = int.Parse(Console.ReadLine());
        Console.WriteLine(temp <= 15 ? "frio" : "agradavel");


        Console.WriteLine("Digite um número alto: ");
        int numA = int.Parse(Console.ReadLine());
        Console.WriteLine(numA > 100 ? "maior q 100" : "menor que 100");


        Console.WriteLine("DIGITE UMA SENHA (123): ");
        string senha = Console.ReadLine();
        Console.WriteLine(senha == "123" ? "senha correta" : "ERRADO");


        Console.WriteLine("Digite um número natural: ");
        int numR = int.Parse(Console.ReadLine());
        Console.WriteLine(numR >= 0 ? "positivo" : "INVALIDO");


        Console.WriteLine("Sua idade: ");
        int idade = int.Parse(Console.ReadLine());
        Console.WriteLine(idade >= 16 ? "Cadastro permitido" : "Cadastro não permitido");


        Console.WriteLine("- 1 → Manhã - 2 → Tarde - 3 → Noite");
        int turno = int.Parse(Console.ReadLine());
        switch (turno)
        {
            case 1:
                Console.WriteLine("turno matutino");
                break;
            case 2:
                Console.WriteLine("turno vespertino");
                break;
            case 3:
                Console.WriteLine("turno noturno");
                break;
            default:
                break;
        }

        Console.WriteLine("- 1 → Novo jogo - 2 → Carregar jogo - 3 → Sair");
        int opcao = int.Parse(Console.ReadLine());
        switch (opcao)
        {
            case 1:
                Console.WriteLine("Novo jogo");
                break;
            case 2:
                Console.WriteLine("Carregar jogo");
                break;
            case 3:
                Console.WriteLine("Sair");
                break;
            default:
                break;
        }

        if (idade <= 12)
        {
            Console.WriteLine("criança");
        }
        else if (idade >= 18)
        {
            Console.WriteLine("adulto");
        }
        else
        {
            Console.WriteLine("adolescente");
        }


        Console.WriteLine("Digite outro numero ALTO: ");
        int numA2 = int.Parse(Console.ReadLine());
        Console.WriteLine(numA > numA2 ? $" {numA} é maior que {numA2}" : $" {numA2} é maior que {numA}");


        Console.WriteLine("Possui ingresso? (true/false)");
        bool ingresso = bool.Parse(Console.ReadLine());
        Console.WriteLine(idade >= 18 || ingresso ? "pode entrar" : "nao pode entrar");


        Console.WriteLine(numR > 0 && numR < 10 ? "numero natural dentro de 0 e 10" : "numero natural fora de 0 e 10");


        if (idade < 18)
        {
            Console.WriteLine("desconto nenhum");
        }
        else if (idade >= 60)
        {
            Console.WriteLine("desconto de 20%");
        }
        else
        {
            Console.WriteLine("desconto de 10%");
        }


        Console.WriteLine("1 e 7 → Fim de semana | 2 a 6 → Dia útil");
        int dia = int.Parse(Console.ReadLine());
        switch (dia)
        {
            case 1 or 7: 
                Console.WriteLine("fim de semana");
                break;
            case >= 2 and <= 6:
                Console.WriteLine("dia util");
                break;
            default:
                break;
        }


        Console.WriteLine("Plano de internet: 10mb / 50mb / 100mb");
        string net = Console.ReadLine(); 
        switch (net)
        {
            case "10mb":
                Console.WriteLine("basico");
                break;
            case "50mb":
                Console.WriteLine("intermediario");
                break;
            case "100mb":
                Console.WriteLine("Premium");
                break;
            default:
                break;
        }


        Console.WriteLine("Sua nota: ");
        int nota = int.Parse(Console.ReadLine());
        if (nota >= 7)
        {
            Console.WriteLine("aprovado");
        }
        else if (nota < 5) 
        {
            Console.WriteLine("reprovado");
        }
        else
        {
            Console.WriteLine("recuperaçao");
        }


        Console.WriteLine("Outro numero pra ver se pode ser triangulo: ");
        int num3 = int.Parse(Console.ReadLine()); 
        Console.WriteLine(numA > 0 && numA2 > 0 && num3 > 0 ? "triangulo pode ser formado" : "nao pode");

        Console.WriteLine($"Escolha entre + - * / para fazer uma conta com {numA} e {numA2}");
        string op1 = Console.ReadLine();
        if (op1 == "+")
        {
            Console.WriteLine(numA + numA2);
        }
        if (op1 == "-")
        {
            Console.WriteLine(numA - numA2);
        }
        if (op1 == "*")
        {
            Console.WriteLine(numA * numA2);
        }
        if (op1 == "/")
        {
            Console.WriteLine(numA / numA2);
        }

        Console.WriteLine($"Escolha entre + - * / para fazer uma conta com {numA} e {numA2}");
        string op2 = Console.ReadLine();
        switch (op2)
        {
            case "+":
                Console.WriteLine(numA + numA2);
                break;
            case "-":
                Console.WriteLine(numA - numA2);
                break;
            case "*":
                Console.WriteLine(numA * numA2);
                break;
            case "/":
                Console.WriteLine(numA / numA2);
                break;
            default:
                break;
        }


        Console.WriteLine("DIGITE O LOGIN (adm): ");
        string login = Console.ReadLine();
        Console.WriteLine(login == "adm" ? "login feito" : "ERRADO");


          Console.WriteLine($"Escolha de bebida 1 → Água  2 → Refrigerante 3 → Suco");
        int bbd = int.Parse(Console.ReadLine());
        switch (bbd)
        {
            case 1:
                Console.WriteLine("beber agua");
                break;
            case 2:
                Console.WriteLine("beber refri");
                break;
            case 3:
                Console.WriteLine("beber suco");
                break;
            default:
                break;
        }

    }
}