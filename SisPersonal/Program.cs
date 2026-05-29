using System.Collections;
using System.Runtime.InteropServices;
using EspacioPersonal;
Empleado empleado1 = new Empleado();
empleado1.SetCargo(2);
Console.WriteLine("Cargo: " + empleado1.GetCargo());
empleado1.SetApellido("Martinez");
empleado1.SetEstadoCivil('C');
empleado1.SetNombre("Martin");
DateTime ingreso = new DateTime(2020, 05, 23);
empleado1.SetFechaIngreso(ingreso);
DateTime nacimiento = new DateTime(2005, 03, 05);
empleado1.SetFechaNacimiento(nacimiento);
empleado1.SetSueldoBasico(100);

Console.WriteLine("Pruebas:");
Console.WriteLine("Nombre (Esperado:_Martin) : " + empleado1.GetNombre());
Console.WriteLine("Apellido (Esperado:_Martinez) : " + empleado1.GetApellido());
Console.WriteLine("Cargo (Esperado: Ingeniero) : " + empleado1.GetCargo());
Console.WriteLine("Estado civil (Esperado: C) : " + empleado1.GetEstadoCivil());
Console.WriteLine("Fecha ingreso (Esperado: 23/05/20) : " + empleado1.GetFechaIngreso());
Console.WriteLine("Fecha de nacimiento (Esperado: 05/03/05) : " + empleado1.GetFechaNacimiento());
Console.WriteLine("Sueldo (Esperado: 2000000) : " + empleado1.GetSueldoBasico());
Console.WriteLine("Antiguedad (Esperado: 6 años) : " + empleado1.antiguedad());
Console.WriteLine("Edad (Esperado: 21 años) : " + empleado1.edad());
Console.WriteLine("Años hasta jubilacion (Esperado: 44 años) : " + empleado1.jubilacion());
Console.WriteLine("Salario () : " + empleado1.Salario());
// Implementación de puntos C, D y E 
Empleado[] empleados = new Empleado[10];

empleados[0] = new Empleado();
empleados[0].SetNombre("Julian");
empleados[0].SetApellido("Gomez");
empleados[0].SetCargo(1);
empleados[0].SetEstadoCivil('S');
empleados[0].SetFechaIngreso(new DateTime(2019, 01, 15));
empleados[0].SetFechaNacimiento(new DateTime(1990, 07, 10));
empleados[0].SetSueldoBasico(150);

empleados[1] = new Empleado();
empleados[1].SetNombre("Ana");
empleados[1].SetApellido("Lopez");
empleados[1].SetCargo(3);
empleados[1].SetEstadoCivil('C');
empleados[1].SetFechaIngreso(new DateTime(2021, 06, 01));
empleados[1].SetFechaNacimiento(new DateTime(1988, 11, 20));
empleados[1].SetSueldoBasico(180);

empleados[2] = new Empleado();
empleados[2].SetNombre("Diego");
empleados[2].SetApellido("Perez");
empleados[2].SetCargo(4);
empleados[2].SetEstadoCivil('S');
empleados[2].SetFechaIngreso(new DateTime(2022, 03, 10));
empleados[2].SetFechaNacimiento(new DateTime(1995, 12, 02));
empleados[2].SetSueldoBasico(120);

double montoTotal = 0;
for (int i = 0; i < 3; i++)
{
    montoTotal += empleados[i].Salario();
}
Console.WriteLine($"El monto total pagado en salario a los 3 empleados es: {montoTotal} ");

int max = 0, maxIndex = 0;
for (int i = 0; i < 3; i++)
{
    if (empleados[i].edad() > max)
    {
        max = empleados[i].edad();
        maxIndex = i;
    }
}
Console.WriteLine("Nombre: " + empleados[maxIndex].GetNombre());
Console.WriteLine("Apellido: " + empleados[maxIndex].GetApellido());
Console.WriteLine("Cargo: " + empleados[maxIndex].GetCargo());
Console.WriteLine("Estado civil: " + empleados[maxIndex].GetEstadoCivil());
Console.WriteLine("Fecha ingreso: " + empleados[maxIndex].GetFechaIngreso());
Console.WriteLine("Fecha de nacimiento: " + empleados[maxIndex].GetFechaNacimiento());
Console.WriteLine("Sueldo: " + empleados[maxIndex].GetSueldoBasico());
Console.WriteLine("Antiguedad: " + empleados[maxIndex].antiguedad());
Console.WriteLine("Edad: " + empleados[maxIndex].edad());
Console.WriteLine("Años hasta jubilacion: " + empleados[maxIndex].jubilacion());
Console.WriteLine("Salario: " + empleados[maxIndex].Salario());