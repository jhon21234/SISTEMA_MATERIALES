Console.WriteLine("----------------------------------------------------------------");
Console.WriteLine("+++++++++++++++++++++++ 3D SERVICES S.A. +++++++++++++++++++++++");
Console.WriteLine("++++++++++++++++SISTEMA DE CÁLCULO DE MATERIALES++++++++++++++++");
Console.WriteLine("----------------------------------------------------------------");

double CapacidadMax=500.00;
Console.Write("Por favor, ingrese el volúmen de la pieza (ml): ");
double volumen=double.Parse(Console.ReadLine());

if (volumen>500)
{
    Console.WriteLine("Categoria: RECHAZADA. Excede el límite de impresión (500 ml)");
}
else if (volumen>300)
{
    Console.WriteLine("Categoría: PIEZA GRANDE. Tiempo de estimado de impresión: ALTO.");
}
else if (volumen>100)
{
    Console.WriteLine("Categoría: PIEZA MEDIANA. Tiempo estimado de impresión: MEDIO.");
}
else
{
    Console.WriteLine("Categoría: PIEZA PEQUEÑA. Tiempo estimado de impresión: BAJO.");
}

if (volumen>CapacidadMax)
{
    Console.WriteLine("¡Error! La pieza excede el límite máximo permitido de la impresora (500 ml).");
    Console.WriteLine("Consejo: Divida el modelo en partes más pequeñas.");
}
else
{
if (volumen<500)
{
Console.Write("Ahora ingrese el costo de la resina por ml ($): ");
double costo_ml=double.Parse(Console.ReadLine());
double costo_total=volumen*costo_ml;

Console.WriteLine("Analizando....");
Console.WriteLine("Cargando... Por favor espere...");
Console.WriteLine("....");
Console.WriteLine("....");
Console.WriteLine("....");
Console.WriteLine("¡Aprobado! Puede proceder con la impresión");
Console.WriteLine($"El costo total de la manufactura es: ${costo_total}");
}
}