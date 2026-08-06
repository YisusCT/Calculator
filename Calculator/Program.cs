string numero1, numero2, operador, entrada;
double resultado;
bool opcion = false;

while (opcion != true)
{
    Console.WriteLine("Presiona 1 para continuar.");
    Console.WriteLine("Presiona 2 para salir.");
    entrada = Console.ReadLine()!;

    if ((!int.TryParse(entrada, out int opcionGuardada)) || (opcionGuardada != 1 && opcionGuardada != 2))
    {
        Console.WriteLine("Opción no válida. Solo se permite ingresar 1 o 2.");
    }
    else if (opcionGuardada == 2)
    {
        opcion = true;

    }
    else if (opcionGuardada == 1)
    {
        Console.WriteLine("Ingresa un número");
        numero1 = Console.ReadLine()!;
        if (!double.TryParse(numero1, out double Numero1))
        {
            Console.WriteLine("Opción no válida. Solo se permite ingresar números enteros o decimales.");
            continue;
        }
        Console.WriteLine("Ingresa otro número");
        numero2 = Console.ReadLine()!;
        if (!double.TryParse(numero2, out double Numero2))
        {
            Console.WriteLine("Opción no válida. Solo se permite ingresar números enteros o decimales.");
            continue;
        }
        Console.WriteLine("Elige un operador: + - * /");
        operador = Console.ReadLine()!;
        if (!char.TryParse(operador, out char Operador))
        {
            Console.WriteLine("Opción no válida. Solo se permite ingresar los siguientes caracteres: + - * /");
            continue;
        }

        switch (Operador)
        {
            case '+':
                resultado = Numero1 + Numero2;
                Console.WriteLine($"{Numero1} + {Numero2} = {resultado}");
                break;
            case '-':
                resultado = Numero1 - Numero2;
                Console.WriteLine($"{Numero1} - {Numero2} = {resultado}");
                break;
            case '*':
                resultado = Numero1 * Numero2;
                Console.WriteLine($"{Numero1} * {Numero2} = {resultado}");
                break;
            case '/':
                if (Numero2 == 0)
                {
                    Console.WriteLine("No se puede dividir entre 0");
                    break;
                }
                else
                {
                    resultado = Numero1 / Numero2;
                    Console.WriteLine($"{Numero1} / {Numero2} = {resultado}");
                }
                break;
            default:
                Console.WriteLine($"Operador no válido.");
                break;
        }
    }
}
Console.WriteLine("Hasta luego.");