// See https://aka.ms/new-console-template for more information
Console.Write("Digite um número: ");
int numero = int.Parse(Console.ReadLine());
int resultadoGuardado = 1;
if(numero == 0)
{
    Console.WriteLine("o fatorial de zero é igual a 1");
} else
{
	for(int i = numero; i > 0; i--)
    {   
        
        int resultado = i * resultadoGuardado;
        resultadoGuardado = resultado;
        Console.WriteLine(resultado);
        
    }
}
Console.ReadKey();
