Console.WriteLine("----------------------------------------------------------------");
Console.WriteLine("+++++++++++++++++++++++ 3D SERVICES S.A. +++++++++++++++++++++++");
Console.WriteLine("++++++++++++++++SISTEMA DE CÁLCULO DE MATERIALES++++++++++++++++");
Console.WriteLine("----------------------------------------------------------------");

Console.Write("Por favor, ingrese el volúmen de la pieza (ml): ");
double volumen=double.Parse(Console.ReadLine());
Console.Write("Ahora ingrese el costo de la resina por ml ($): ");
double costo_ml=double.Parse(Console.ReadLine());
double costo_total=volumen*costo_ml;

Console.WriteLine($"El costo total de la manufactura es: ${costo_total}");