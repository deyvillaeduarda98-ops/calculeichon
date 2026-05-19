// See https://aka.ms/new-console-template for more information;
// 1. Pede o primeiro número
Console.WriteLine("Digite o primeiro numero: ");

    // 2. Lê e converte
    string inicio = Console.ReadLine();
    int N1 = int.Parse(inicio);

Console.WriteLine("Seu primeiro numero é " + N1);

// 3. Pede o segundo número
Console.WriteLine("Digite o segundo numero: ");

   // 4. Lê e converte
   string meio = Console.ReadLine();
   int N2 = int.Parse(meio);

Console.WriteLine("Seu segundo numero é " + N2);

// 5. Pede o sinal
Console.WriteLine("Digite o sinal (+, -, *, /): ");

   // 6. Lê o sinal
   string sinal = Console.ReadLine();

Console.WriteLine("Seu sinal foi: " + sinal);

if(sinal == "+")
{
    Console.WriteLine("sua soma é: " + (N1 + N2)); 
// executa se for verdadeiro
}
else if(sinal == "-")
{
    Console.WriteLine("sua subitração é: " + (N1 - N2)); 
// executa se for verdadeiro
}
else if(sinal == "*")
{
    Console.WriteLine("sua mutiplicação é: " + (N1 * N2)); 
// executa se for verdadeiro
}
else if(sinal == "/")
{
    Console.WriteLine("sua divisao é: " + (N1 / N2)); 
// executa se for verdadeiro
}
