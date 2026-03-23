Console.WriteLine("=== CALCULADOR DE INSS ===\n");

Console.Write("Digite o salário bruto (R$): ");
decimal salarioBruto = decimal.Parse(Console.ReadLine());

decimal aliquota = 0;
decimal parcelaADeduzir = 0;

if (salarioBruto <= 1621.00m)
{
    aliquota = 0.075m;
    parcelaADeduzir = 0;
}
else if (salarioBruto <= 2902.84m)
{
    aliquota = 0.09m;
    parcelaADeduzir = 24.32m;
}
else if (salarioBruto <= 4354.27m)
{
    aliquota = 0.12m;
    parcelaADeduzir = 111.40m;
}
else if (salarioBruto <= 8475.55m)
{
    aliquota = 0.14m;
    parcelaADeduzir = 198.49m;
}
else
{
    Console.WriteLine("Salário acima do teto de contribuição.");
    aliquota = 0.14m;
    parcelaADeduzir = 198.49m;
}

decimal inssCalculado = (salarioBruto * aliquota) - parcelaADeduzir;

if (inssCalculado < 0)
{
    inssCalculado = 0;
}

decimal salarioLiquido = salarioBruto - inssCalculado;

Console.WriteLine("\n=== RESULTADO ===");
Console.WriteLine($"Salário Bruto:  R$ {salarioBruto:F2}");
Console.WriteLine($"Alíquota INSS:  {aliquota * 100}%");
Console.WriteLine($"INSS Desconto:  R$ {inssCalculado:F2}");
Console.WriteLine($"Salário Líquido: R$ {salarioLiquido:F2}");
