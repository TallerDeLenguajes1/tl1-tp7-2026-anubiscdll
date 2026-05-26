
using EspacioCalculadora;
Console.WriteLine("Hello, World!");
Calculadora calc = new Calculadora();

Console.WriteLine("Bienvenido a la calculadora!");
bool menu = true;
string inputMenu;
string entrada;
double input, dato;
calc.SetDato(0);

while (menu)
{
    Console.WriteLine("Que operación desea realizar: ");
    Console.WriteLine("El dato guardado en la calculadora esta en: " +calc.Resultado());
    Console.WriteLine("1. Sumar");
    Console.WriteLine("2. Restar");
    Console.WriteLine("3. Multiplicar");
    Console.WriteLine("4. Dividir");
    Console.WriteLine("5. Limpiar calculadora");
    Console.WriteLine("6. Salir");
    Console.WriteLine("Ingrese un número para elegir la operación:");
    inputMenu = Console.ReadLine();
    double.TryParse(inputMenu, out input);
    switch (input)
    {
        case 1: // Suma
            Console.WriteLine("Ingrese el numero a sumar:");
            entrada = Console.ReadLine();
            double.TryParse(entrada, out dato);
            calc.Sumar(dato);
            Console.WriteLine("El resultado de la operación es:" + calc.Resultado());
            Console.WriteLine("¿Desea realizar otro calculo?");
            Console.WriteLine("1. Si");
            Console.WriteLine("2. No");
            inputMenu = Console.ReadLine();
            double.TryParse(inputMenu, out input);
            if (input == 1)
            {
                menu = true;
            }
            else
            {
                menu = false;
            }
            break;
        case 2: // Resta
            Console.WriteLine("Ingrese el numero que quiere restar:");
            entrada = Console.ReadLine();
            double.TryParse(entrada, out dato);
            calc.Restar(dato);
            Console.WriteLine("El resultado de la operación es:" + calc.Resultado());
            Console.WriteLine("¿Desea realizar otro calculo?");
            Console.WriteLine("1. Si");
            Console.WriteLine("2. No");
            inputMenu = Console.ReadLine();
            double.TryParse(inputMenu, out input);
            if (input == 1)
            {
                menu = true;
            }
            else
            {
                menu = false;
            }
            break;
        case 3: // Multiplicar
            Console.WriteLine("Ingrese el numero a multiplicar:");
            entrada = Console.ReadLine();
            double.TryParse(entrada, out dato);
            calc.Multiplicar(dato);
            Console.WriteLine("El resultado de la operación es:" + calc.Resultado());
            Console.WriteLine("¿Desea realizar otro calculo?");
            Console.WriteLine("1. Si");
            Console.WriteLine("2. No");
            inputMenu = Console.ReadLine();
            double.TryParse(inputMenu, out input);
            if (input == 1)
            {
                menu = true;
            }
            else
            {
                menu = false;
            }
            break;
        case 4: // Dividir
            Console.WriteLine("Ingrese el numero a sumar:");
            entrada = Console.ReadLine();
            double.TryParse(entrada, out dato);
            calc.Dividir(dato);
            Console.WriteLine("El resultado de la operación es:" + calc.Resultado());
            Console.WriteLine("¿Desea realizar otro calculo?");
            Console.WriteLine("1. Si");
            Console.WriteLine("2. No");
            inputMenu = Console.ReadLine();
            double.TryParse(inputMenu, out input);
            if (input == 1)
            {
                menu = true;
            }
            else
            {
                menu = false;
            }
            break;
        case 5: //Limpiar
            calc.Limpiar();
            Console.WriteLine("Calculadora limpia");
            menu = true;
            break;
        case 6: // Salir
            menu = false;
            break;
        default:
            Console.WriteLine("No has ingresado una operación valida.");
            break;
    }
}
