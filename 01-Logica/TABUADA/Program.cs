bool cont=true;

while (cont)
{

// ENTRADA DE DADOS
Console.WriteLine("Insira um número inteiro:");
int num=Convert.ToInt16(Console.ReadLine());


//Usando o FOR para gerar a tabuada
    for (int i=1;i<=12;i++)
    {
        Console.WriteLine($"{num}X{i}={num*i}");

    }

    Console.WriteLine("Continuar:");
    string pergunta=Console.ReadLine();

    //Verificar a Primeira letra da cadeia de caracteres
    if (pergunta[0]=='n' || pergunta[0]=='N')
        break;



}



