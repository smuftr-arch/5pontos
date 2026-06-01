string nome;
int mes;
double vl;
double vt;
Console.WriteLine("Qual seu nome;");
nome = Console.ReadLine();
Console.WriteLine("mes do seu aniversario");
mes = int.Parse(Console.ReadLine());
Console.WriteLine("este e o valor final");
vl = int.Parse(Console.ReadLine());
if (mes <= 6)
{
    vt = vl - (vl * 0.10);
        }
else
{
    vt = vl - (vl * 0.05);
}
Console.WriteLine("cliente:" + nome);
Console.WriteLine("valor final da compra: R$"
    + vt);