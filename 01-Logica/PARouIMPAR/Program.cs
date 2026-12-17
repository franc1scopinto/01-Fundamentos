//entrada de dados

Console.WriteLine("Insira um número:");
int numero=Convert.ToInt16(Console.ReadLine());

//Condição para verificar se é PAR ou IMPAR
if (numero%2==0)
    Console.WriteLine($"O número:{numero} é PAR");
else
{
    Console.WriteLine($"O número:{numero} é impar");
}