// --- ENTRADA DE DADOS ---

// Exibe mensagem e lê a área (Ex: 300)
Console.Write("Digite a área em m2: ");
string textoArea = Console.ReadLine();
double area = double.Parse(textoArea);

// Exibe mensagem e lê o valor do m2 (Ex: 7000)
Console.Write("Digite o valor do metro quadrado: ");
double valorMetro = double.Parse(Console.ReadLine());

// Exibe mensagem e lê a quantidade de quartos (Ex: 3)
Console.Write("Digite o total de quartos: ");
int quartos = int.Parse(Console.ReadLine());

// --- PROCESSAMENTO (CÁLCULOS) ---

// Calcula o valor total de venda
double valorVenda = area * valorMetro;

// Calcula o valor do aluguel (1% do valor de venda)
double valorAluguel = valorVenda * 0.01;

// --- SAÍDA DE DADOS ---

Console.WriteLine("\n--- RESUMO DO IMÓVEL ---");
Console.WriteLine("Total de quartos: " + quartos);
Console.WriteLine("Valor de Venda: R$ " + valorVenda);
Console.WriteLine("Valor de Aluguel: R$ " + valorAluguel);
