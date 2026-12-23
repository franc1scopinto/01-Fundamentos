//Declaração da Lista
List<int> numeros =[];

//entrada dos na lista pelo usuário

for (int i = 1; i <= 10; i++)
{
    Console.WriteLine($"Insira o {i}º número:");
    int numero=int.Parse(Console.ReadLine());
    numeros.Add(numero);
    Console.Clear();

}


//mostrar todos os números

foreach(var numero in numeros){
    Console.WriteLine($"[{numero}]");
}

Console.WriteLine("=========================");
//Mostrar a soma de todos os números
Console.WriteLine("A soma é:"+numeros.Sum());




/*
OUTRA FORMA

int soma=0;

foreach (var numero in numeros)
{
    soma=soma+numero;
}

Console.WriteLine("=========================");

Console.WriteLine(soma);
*/


//calcular a média


double media=numeros.Sum()/numeros.Count;
Console.WriteLine($"A Media é:{media}");

//Mostrar o maior número

int maior=0;

foreach (var numero in numeros)
{
    if(numero > maior)
    {
        maior=numero;
    }
}

Console.WriteLine($"O maior número é: {maior}");

Console.WriteLine(numeros.Max());


//Mostrar o menor número

int menor=maior;

/*Console.WriteLine(numeros.Min());*/


foreach (var numero in numeros)
{
    if (numero<menor )
    {
        menor=numero;
    }
}

Console.WriteLine($"o menor número é: {menor}");