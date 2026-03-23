Double x, y, salarioAnual, km, litros, salario, vendas, salariofinal, consumo;
int totaldias, anos, sobraAnos, meses, dias;

Console.WriteLine("Digite qual atividade que o codigo rodara automaticamente: ");
x = Convert.ToDouble(Console.ReadLine());

if (x == 1)
{
    Console.WriteLine("Atividade 1");
    Console.Write("Digite seu salario anual: ");
    salarioAnual = Convert.ToDouble(Console.ReadLine());
    salarioAnual = salarioAnual * 1.15;
    Console.WriteLine("Esse é o seu salario com aumento de 15%: " + salarioAnual);
}
else if (x == 2)
{
    Console.WriteLine("Atividade 2");
    Console.Write("digite a distancia em km: ");
    km = Convert.ToDouble(Console.ReadLine());
    Console.Write("digite a quantidade de litros: ");
    litros = Convert.ToDouble(Console.ReadLine());
    consumo = km / litros;
    Console.WriteLine("O consumo do seu carro é de: " + consumo + "km/l");

}
else if (x == 3)
{
    Console.WriteLine("Atividade 3");
    Console.Write("Digite o valor do salario: ");
    salario = Convert.ToDouble(Console.ReadLine());
    Console.Write("Digite o valor das vendas: ");
    vendas = Convert.ToDouble(Console.ReadLine());
    salariofinal = salario + (vendas * 0.05);
    Console.WriteLine("O salario final é de: " + salariofinal);

}
else if (x == 4)
{
    Console.WriteLine("Atividade 4");
    Console.Write("Digite o valor do salário a ser pago: R$ ");

    if (!int.TryParse(Console.ReadLine(), out int valor) || valor <= 0)
    {
        Console.WriteLine("Valor inválido! Digite um número inteiro positivo.");
    }
    else
    {
        int[] notas = { 200, 100, 50, 20, 10, 5, 2, 1 };
        int restante = valor;

        Console.WriteLine($"\nPara pagar R$ {valor}, serão usadas as seguintes notas:");

        for (int i = 0; i < notas.Length; i++)
        {
            int quantidade = restante / notas[i]; 
            if (quantidade > 0)
            {
                string tipo = (notas[i] == 1) ? "moeda" : "nota"; //se for 1 é moeda, caso contrário é nota
                string plural = (quantidade == 1) ? "" : "s";  //se for 1 não tem plural, caso contrário tem plural
                Console.WriteLine($"{quantidade} {tipo}{plural} de R$ {notas[i]}");
            }
            restante = restante % notas[i]; 
        }

        if (restante > 0) 
        {
            Console.WriteLine($"{restante} de R$ 1 (ajuste manual)");
        }

    }
}
else if (x == 5)
{
    Console.WriteLine("Digite a quantidade de dias sem acidentes: ");
    if (!int.TryParse(Console.ReadLine(), out totaldias) || totaldias < 0)
    {
        Console.WriteLine("Valor inválido! Digite um número inteiro não negativo.");
    }
    else
    {
        anos = totaldias / 365;
        sobraAnos = totaldias % 365;
        meses = sobraAnos / 30;
        dias = sobraAnos % 30;

        Console.WriteLine($"Você tem {anos} ano(s), {meses} mês(es) e {dias} dia(s) sem acidentes.");
    }
}
else
{
    Console.WriteLine("nenhuma atividade validade foi selecionada, apenas de 1 a 5");
}

Console.WriteLine("Pressione qualquer tecla para sair...");
Console.ReadKey();
