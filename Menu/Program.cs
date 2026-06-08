Console.WriteLine("Exemplo Menu");

int opt = 5;
double saldoConta1 = 3000.00;
double saldoConta2 = 7000.00;
double valor;
int conta;

Console.WriteLine("Qual é a conta que você deseja utilizar?");
Console.WriteLine("1 - Conta 1");
Console.WriteLine("2 - Conta 2");
conta = int.Parse(Console.ReadLine());

while (opt != 0)
{
    Console.WriteLine("Banco Trilhas!");
    Console.WriteLine("---------------");
    Console.WriteLine("- 1 SAQUE          --");
    Console.WriteLine("- 2 DEPÓSITO       --");
    Console.WriteLine("- 3 SALDO          --");
    Console.WriteLine("- 4 TRANSFERÊNCIA  --");
    Console.WriteLine("- 0 SAIR           --");
    Console.Write("- DIGITE: ");

    opt = int.Parse(Console.ReadLine());
    Console.Clear();

    switch (opt)
    {
        case 1:
            Console.WriteLine("Executando operações de saque...");

            Console.Write("Digite o valor do saque: R$ ");
            valor = double.Parse(Console.ReadLine());

            if (conta == 1)
            {
                if (valor > saldoConta1)
                {
                    Console.WriteLine("Saldo insuficiente!");
                }
                else if (valor <= 0)
                {
                    Console.WriteLine("Valor inválido!");
                }
                else
                {
                    saldoConta1 -= valor;
                    Console.WriteLine("Saque realizado com sucesso!");
                    Console.WriteLine($"Saldo atual da Conta 1: R$ {saldoConta1}");
                }
            }
            else if (conta == 2)
            {
                if (valor > saldoConta2)
                {
                    Console.WriteLine("Saldo insuficiente!");
                }
                else if (valor <= 0)
                {
                    Console.WriteLine("Valor inválido!");
                }
                else
                {
                    saldoConta2 -= valor;
                    Console.WriteLine("Saque realizado com sucesso!");
                    Console.WriteLine($"Saldo atual da Conta 2: R$ {saldoConta2}");
                }
            }

            Console.ReadKey();
            Console.Clear();
            break;

        case 2:
            Console.WriteLine("Executando operações de depósito...");

            Console.Write("Digite o valor do depósito: R$ ");
            valor = double.Parse(Console.ReadLine());

            if (valor <= 0)
            {
                Console.WriteLine("Valor inválido!");
            }
            else
            {
                if (conta == 1)
                {
                    saldoConta1 += valor;
                    Console.WriteLine("Depósito realizado com sucesso!");
                    Console.WriteLine($"Saldo atual da Conta 1: R$ {saldoConta1}");
                }
                else if (conta == 2)
                {
                    saldoConta2 += valor;
                    Console.WriteLine("Depósito realizado com sucesso!");
                    Console.WriteLine($"Saldo atual da Conta 2: R$ {saldoConta2}");
                }
            }

            Console.ReadKey();
            Console.Clear();
            break;

        case 3:
            Console.WriteLine("Consulta de saldo");

            if (conta == 1)
            {
                Console.WriteLine($"Saldo da Conta 1: R$ {saldoConta1}");
            }
            else if (conta == 2)
            {
                Console.WriteLine($"Saldo da Conta 2: R$ {saldoConta2}");
            }
            Console.ReadKey();
            Console.Clear();
            break;

        case 4:
            Console.WriteLine("Transferência");

            Console.Write("Digite o valor da transferência: R$ ");
            valor = double.Parse(Console.ReadLine());

            if (valor <= 0)
            {
                Console.WriteLine("Valor inválido!");
            }
            else if (conta == 1)
            {
                if (valor > saldoConta1)
                {
                    Console.WriteLine("Saldo insuficiente!");
                }
                else
                {
                    saldoConta1 -= valor;
                    saldoConta2 += valor;

                    Console.WriteLine("Transferência realizada com sucesso!");
                    Console.WriteLine($"Saldo Conta 1: R$ {saldoConta1}");
                    Console.WriteLine($"Saldo Conta 2: R$ {saldoConta2}");
                }
            }
            else if (conta == 2)
            {
                if (valor > saldoConta2)
                {
                    Console.WriteLine("Saldo insuficiente!");
                }
                else
                {
                    saldoConta2 -= valor;
                    saldoConta1 += valor;

                    Console.WriteLine("Transferência realizada com sucesso!");
                    Console.WriteLine($"Saldo Conta 1: R$ {saldoConta1}");
                    Console.WriteLine($"Saldo Conta 2: R$ {saldoConta2}");
                }
            }
            Console.ReadKey();
            Console.Clear();
            break;

        case 0:
            Console.WriteLine("Obrigado por utilizar nossos serviços!");
            Console.ReadKey();
            Console.Clear();
            break;

        default:
            Console.WriteLine("Valor informado inválido");
            Console.ReadKey();
            Console.Clear();
            break;
    }
}