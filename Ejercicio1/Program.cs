// triaje medico y prioridad de atencion

Console.WriteLine("Prioridad médica");
Console.WriteLine("Tipo de atención: 1 Emergencia, 2 Consulta, 3 Pediatría, 4 Traumatología");
Console.WriteLine("edad");
int edad = int.Parse(Console.ReadLine());
Console.WriteLine("Temperatura °C");
double temp = double.Parse(Console.ReadLine());
Console.WriteLine("Saturacíón de oxigeno");
double oxigeno =double.Parse(Console.ReadLine());
Console.WriteLine("Nivel de dolor (0-10)");
int dolor = int.Parse(Console.ReadLine());
Console.WriteLine("Presión sistólica");
double presion = double.Parse(Console.ReadLine());

if (edad < 0 || temp < 30 || temp > 45 || oxigeno < 0 || oxigeno > 100 || dolor < 0 || dolor > 10 || presion < 50 || presion > 250)
{
    Console.WriteLine("Datos fuera de rango");
}
