// triaje medico y prioridad de atencion

Console.WriteLine("Prioridad médica");
Console.WriteLine("Tipo de atención: 1 Emergencia, 2 Consulta, 3 Pediatría, 4 Traumatología");
int tipoatencion = int.Parse(Console.ReadLine()); 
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
int prioridad = int.Parse(Console.ReadLine());
string accion = Console.ReadLine();

if (edad < 0 || temp < 30 || temp > 45 || oxigeno < 0 || oxigeno > 100 || dolor < 0 || dolor > 10 || presion < 50 || presion > 250)
{
    Console.WriteLine("Datos fuera de rango");
}

prioridad = 3;
accion = "consulta normal";
switch (tipoatencion)
{
    case 1:
        {
            if (oxigeno < 90)
            {
                prioridad = 1;
                accion = "Reanimar inmediatamente";
            }
            else if(temp >= 39 && dolor >= 8)
            {
                prioridad = 2;
                accion = "Observación urgente";
            }
        }
        break;
    case 2:
        {
            prioridad = 3;
            accion = "consulta normal";
        }
        break;
    case 3:
        {
            if(edad < 12)
            {
                if(temp >= 38)
                {
                    prioridad = 1;
                    accion = "Urgente atención pediatrica";
                }
                else
                {
                    prioridad = 2;
                    accion = "atención pediatrica";
                }
            }

        }
        break;
    case 4:
        {
            if(dolor >= 9)
            {
                prioridad = 1;
                accion = "trauatologia urgente";
            }
            else
            {
                prioridad = 2;
                accion = "Realizar radiografias y examenes";
            }
        }
        break;

}