using System;
class Program
{
    static void Main()
    {

        double saldo = 10000.00;
        int opcao;

        do
        {
            Console.WriteLine("====Caixa-Eletronico====");
            Console.WriteLine("1 - ver saldo");
            Console.WriteLine("2 - Depositar");
            Console.WriteLine("3 - Sacar");
            Console.WriteLine("4 - Sair");
            Console.WriteLine("Escolha uma opção");
            opcao = Convert.ToInt32(Console.ReadLine());

            switch (opcao)
            {
                case 1:
                    Console.WriteLine($"O seu saldo atual é de {saldo}");
                    break;

                case 2:
                    Console.WriteLine("Digite o Valor do deposito");
                    double deposito = Convert.ToDouble(Console.ReadLine());
                    if (deposito > 1)
                    {
                        saldo += deposito;
                        Console.WriteLine($"Depósito Realizado com sucesso, seu novo saldo é {saldo}");
                    }

                    else
                    {
                        Console.WriteLine("valor inválido");
                    }

                    break;

                case 3:
                    Console.WriteLine("Digite o valor do seu saque.");
                    double saque = Convert.ToDouble(Console.ReadLine());
                    if (saque <= saldo)
                    {
                        saldo -= saque;
                        Console.WriteLine($"Saque realizado com sucesso, seu saldo atual agora é {saldo}");
                    }
                    else if (saque > saldo)
                    {
                        Console.WriteLine($"Seu saldo é insuficiente para esse saque, seu saldo : {saldo}");
                    }
                    else
                    {
                        Console.WriteLine($"Valor Inválido");
                    }
                    break;

                case 4:
                    Console.WriteLine($"Obrigado por usar nosso sistema,até uma proxima.");
                    break;

                default:
                    Console.WriteLine("Opção Inválida");
                    break;
                    }
            } while (opcao != 4) ;        
    }
}










































// for (int i = 0; i < 10; i++)
// {
//     if (i % 2 == 0)
//     {
//         continue;
//     }
//     Console.WriteLine(i);
// }