string nome;
int num;
Console.WriteLine("Digite seu Nome Completo:");
nome = Console.ReadLine();

Console.WriteLine("Digite seu Numero:");
num = int.Parse(Console.ReadLine());
if (num % 2 == 0)
{
    Console.WriteLine($"{nome}, acesso liberado As tercas e quintas: ");
}
else
{
    Console.WriteLine($"{nome}, acesso liberado As segundas e quartas: ");
}