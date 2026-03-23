using System;

Console.Write("Ingresa tu número de registro: ");
string input = Console.ReadLine()!;

// Validar que solo haya dígitos
if (!long.TryParse(input, out _))
{
    Console.WriteLine("Error: El número de registro solo debe contener dígitos.");
    return;
}

// Obtener los últimos tres dígitos (rellenando con ceros si faltan)
string ultimos3 = input.Length >= 3
    ? input.Substring(input.Length - 3)
    : input.PadLeft(3, '0');

int limite = int.Parse(ultimos3);

// Si el valor es menor a 100 (comienza con cero), sumar 100
if (limite < 100)
    limite += 100;

Console.WriteLine($"\nContando del 1 al {limite}:\n");

for (int i = 1; i <= limite; i++)
{
    bool esMult3 = i % 3 == 0;
    bool esMult5 = i % 5 == 0;

    if (esMult3 && esMult5)
        Console.WriteLine($"{i} - FooBar");
    else if (esMult3)
        Console.WriteLine($"{i} - Foo");
    else if (esMult5)
        Console.WriteLine($"{i} - Bar");
    else
        Console.WriteLine(i);
}
