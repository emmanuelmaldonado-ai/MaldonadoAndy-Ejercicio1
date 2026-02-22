// triaje medico y prioridad de atencion

using static System.Runtime.InteropServices.JavaScript.JSType;

Console.WriteLine("Prioridad médica");
Console.WriteLine("Tipo de atención: 1 Emergencia, 2 Consulta, 3 Pediatría, 4 Traumatología");
int tipo = int.Parse(Console.ReadLine()); 

Console.WriteLine("edad");
int edad = int.Parse(Console.ReadLine());
Console.WriteLine("Temperatura °C");
double temp = double.Parse(Console.ReadLine());
Console.WriteLine("Saturacíón de oxigeno");
int oxigeno =int.Parse(Console.ReadLine());
Console.WriteLine("Nivel de dolor (0-10)");
int dolor = int.Parse(Console.ReadLine());
Console.WriteLine("Presión sistólica");
double presion = double.Parse(Console.ReadLine());
int error = 0;

if (tipo < 0)
{
    Console.WriteLine("Tipo de atención fuera de rango (1-4)");
    error = 1;
}
else if (edad < 0)
{
    Console.WriteLine("Edad fuera de rango");
    error = 1;
}
else if (edad > 120)
{
    Console.WriteLine("Imposible");
    error = 1;
}
else if (temp < 30)
{
    Console.WriteLine("Temperatura fuera de rango");
    error = 1;
}
else if (temp > 45)
{
    Console.WriteLine("Temperatura fuera de rango");
    error = 1;
}
else if (oxigeno < 50)
{
    Console.WriteLine("Saturación fuera de rango");
    error = 1;
}
else if (oxigeno > 100)
{
    Console.WriteLine("Saturación fuera de rango");
    error = 1;
}
else if (dolor < 0)
{
    Console.WriteLine("dolor fuera de rango");
    error = 1;
}
else if (dolor > 10)
{
    Console.WriteLine("Dolor fuera de rango");
    error = 1;
}
else if (presion < 50)
{
    Console.WriteLine("Presion sitolica fuera de rango");
    error = 1;
}
else if (presion > 250)
{
    Console.WriteLine("presion sistolica fuera de rango");
    error = 1;
}
else
{
    if (error == 0)
    {
        int prioridad = 3;
        string accion = "consulta normal";

        switch (tipo)
        {
            case 1:
                {
                    if (oxigeno < 90)
                    {
                        prioridad = 1;
                        accion = "Reanimar";
                    }
                    else
                    {
                        if (temp >= 39)
                        {
                            if (dolor > 8)
                            {
                                prioridad = 2;
                                accion = "atención urgente";
                            }
                            else
                            {
                                prioridad = 3;
                                accion = "consulta normal";
                            }
                        }
                        else
                        {
                            prioridad = 3;
                            accion = "consulta normal";
                        }
                    }

                }
                break;
            case 2:
                if (temp >= 39)
                {
                    prioridad = 2;
                    accion = "observación";
                }
                else
                {
                    prioridad = 3;
                    accion = "consulta normal";
                }
                break;
            case 3:
                if (edad < 12)
                {
                    if (temp >= 39)
                    {
                        prioridad = 2;
                        accion = "hacer observación pediatrica";
                    }
                    else
                    {
                        prioridad = 3;
                        accion = "simple consulta de pediatria";
                    }
                }
                else
                {
                    if(temp >= 39)
                    {
                        prioridad = 2;
                        accion = "Hacer chequeo";
                    }
                    else
                    {
                        prioridad = 3;
                        accion = "consulta normal";
                    }
                }
                break;
            case 4:
                if (presion < 90)
                {
                    prioridad = 1;
                    accion = "Evaluar de forma urgente";
                }
                else
                {
                    prioridad = 3;
                    accion = "consulta normal";
                }
                break;

        }
        Console.WriteLine("Resultado del triaje médico");
        Console.WriteLine($"Prioridad final: {prioridad}");
        Console.WriteLine($"Accion sugerida: {accion}");

    }
}