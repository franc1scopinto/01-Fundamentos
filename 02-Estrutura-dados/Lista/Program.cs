// declaração de uma lista
List<string> Frutas=["Amora","Banana","Caju","Maçã"];


//mostrar a saída na tela, pela estrutura foreach
foreach (var fruta in Frutas )
{
    Console.WriteLine($"{fruta}");
}

Console.WriteLine("=========================");

//Mostrar a saída na tela, pela estrutura for
for(int i = 0; i < Frutas.Count; i++)
{
    Console.WriteLine($"{Frutas[i]}");
}

//Saída de um elemento apenas:
Console.WriteLine("=========================");
Console.WriteLine(Frutas[1]);




Console.WriteLine("=========================");
//adicionar um elemento com o metodo (Add(elemento))
Frutas.Add("Laranja");

//Mostrar a saída na tela, pela estrutura for
for(int i = 0; i < Frutas.Count; i++)
{
    Console.WriteLine($"{Frutas[i]}");
}

//adicionado varios elementos com metodo (AddRange(elementos))
Frutas.AddRange("Uva","Pera","Melancia");

Console.WriteLine("=========================");

//Saída
foreach (var fruta in Frutas)
{
    Console.WriteLine($"{fruta}");
}

Console.WriteLine("=========================");

//Inserir em um indice especifico

Frutas.Insert(1,"Pinto");
//Saída
foreach (var fruta in Frutas)
{
    Console.WriteLine($"{fruta}");
}



Console.WriteLine("=========================");

//Remover elementos da lista
Frutas.Remove("Pinto");
//Saída
foreach (var fruta in Frutas)
{
    Console.WriteLine($"{fruta}");
}



var a="a";

Console.WriteLine("=========================");

//Verificar se algum item está na lista
if (Frutas.Contains(a))
    Console.WriteLine($"Item:{a} Localizado");
else
{
    Console.WriteLine($"Item:{a} ñ está na lista");
}



//Entrada do Usuario
List<int>numeros=[];

for (int i = 1; i <= 10; i++)
{
    Console.WriteLine($"Insira o {i}º número:");
    int valor=int.Parse(Console.ReadLine());
    numeros.Add(valor);
}

Console.Clear();



//Saída:
foreach (var numero in numeros)
{
    Console.WriteLine(numero);
}