using System.Collections.Immutable;
using System.Reflection;

List<int> numbers = new List<int>();
int Adicionar = 0;
int soma = 0;
Console.WriteLine("Digite numeros aleatorios (0 para printar a soma):");
do
{
    Adicionar = Convert.ToInt32(Console.ReadLine());
    numbers.Add(Adicionar);
} while (Adicionar != 0);

for (int i = 0; i < numbers.Count; i++)
{
    soma += numbers[i];
}
Console.WriteLine($"Soma total = {soma}");