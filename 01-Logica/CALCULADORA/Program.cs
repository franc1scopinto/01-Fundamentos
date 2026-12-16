//Montagem do Projecto de uma Calculadora em C# (COM 2 Números APENAS)

//Declaração das Variaveis
double num1, num2,opcao;

//Entrada dos valores:
Console.WriteLine("Insira o primeiro nº:");
num1=Convert.ToInt16(Console.ReadLine());
Console.WriteLine("Insira o Segundo nº:");
num2=Convert.ToInt16(Console.ReadLine());

//Limpa o console
Console.Clear();


//Menu:
Console.WriteLine("Insira a opcção desesada:\n1-Soma\n2-Subtração\n3-Multiplicação\n4-Divisão:");

opcao=Convert.ToInt16(Console.ReadLine());

//estrutura SWITCH
switch (opcao)
{
    case 1:

        Console.WriteLine($"A soma: {num1}+{num2}={num1+num2}");
        break;
    
    case 2:

        Console.WriteLine($"A Subtração: {num1}-{num2}={num1-num2}");
        break;

    case 3:
        Console.WriteLine($"A multiplicação: {num1}x{num2}={num1*num2}");
        break;

    case 4:

        if(num2==0)
        Console.WriteLine("O divisor ñ pode ser 0");
        else
        {
            Console.WriteLine($"A Divisão: {num1}/{num2}={num1/num2}");
        }
        
        break;
    
    
    default:
        Console.WriteLine("Opção Inválida");
        break;
}