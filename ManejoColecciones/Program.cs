using ManejoColecciones.Features.Entidades;

List<Maestro> maestros = new List<Maestro>();

Maestro maestro1 = new Maestro
{
    Nombre = "Juan",
    Apellido = "Connor",
    Edad = 20,
    FechaIngreso = new DateTime(2000, 11, 6)
};

Maestro maestro2 = new Maestro
{
    Nombre = "John",
    Apellido = "Connor",
    Edad = 60,
    FechaIngreso = new DateTime(2000, 11, 6)
};

Maestro maestro3 = new Maestro
{
    Nombre = "Ramon",
    Apellido = "Ventura",
    Edad = 50,
    FechaIngreso = new DateTime(2000, 11, 6)
};

Maestro maestro4 = new Maestro
{
    Nombre = "Sergio",
    Apellido = "Marquina",
    Edad = 60,
    FechaIngreso = new DateTime(2000, 11, 6)
};

Maestro maestro5 = new Maestro
{
    Nombre = "Alejandro",
    Apellido = "Ramirez",
    Edad = 25,
    FechaIngreso = new DateTime(2000, 11, 6)
};

Maestro maestro6 = new Maestro
{
    Nombre = "Nasry",
    Apellido = "Asfura",
    Edad = 45,
    FechaIngreso = new DateTime(2005, 11, 6)
};

maestros.Add(maestro1);
maestros.Add(maestro2);
maestros.Add(maestro3);
maestros.Add(maestro4);
maestros.Add(maestro5);
maestros.Add(maestro6);

foreach (var maestro in maestros)
{
    Console.WriteLine($"|Nombre: {maestro.Nombre} | Apellido: {maestro.Apellido} | Edad: {maestro.Edad} \n");
}

// Filtros
List<Maestro> maestrosMenoresDe50 = 
    maestros.Where(x => x.Edad < 50).ToList();

List<Maestro> maestrosMayoresDe50 =
    maestros.Where(x => x.Edad >= 50).ToList();

Console.WriteLine("Maestros menores de 50");
foreach (var maestro in maestrosMenoresDe50)
{
    Console.WriteLine($"|Nombre: {maestro.Nombre} | Apellido: {maestro.Apellido} | Edad: {maestro.Edad} \n");
}

Console.WriteLine("Maestros mayores de 50");
foreach (var maestro in maestrosMayoresDe50)
{
    Console.WriteLine($"|Nombre: {maestro.Nombre} | Apellido: {maestro.Apellido} | Edad: {maestro.Edad} \n");
}

// Filtrando por apellido
string filtroApellido = "Goku";

List<Maestro> maestrosConApellidoFiltrado = 
    maestros.Where(x => x.Apellido == filtroApellido).ToList();

if (!maestrosConApellidoFiltrado.Any())
{
    Console.WriteLine($"No se han encontrado maestros con el apellido: {filtroApellido}");
}else
{
    Console.WriteLine("Filtrando por apellido");
    foreach (var maestro in maestrosConApellidoFiltrado)
    {
        Console.WriteLine($"|Nombre: {maestro.Nombre} | Apellido: {maestro.Apellido} | Edad: {maestro.Edad} \n");
    }
}

// Filtrando por fecha de ingreso
DateTime filtroFecha = new DateTime(2001, 1, 1);
List<Maestro> maestrosConFiltroDeFecha =
    maestros.Where(x => x.FechaIngreso < filtroFecha).ToList();

Console.WriteLine("Filtrando por fecha de ingreso");
foreach (Maestro maestro in maestrosConFiltroDeFecha)
{
    Console.WriteLine($"|Nombre: {maestro.Nombre} | Apellido: {maestro.Apellido} | Edad: {maestro.Edad} \n");
}

// Sacando promedio de edad

// forma larga
int sumatoriaEdad = 0;
foreach (var maestro in maestros)
{
    sumatoriaEdad = sumatoriaEdad + maestro.Edad;
}
double promedioEdadConFor = sumatoriaEdad / maestros.Count;
Console.WriteLine($"Promedio de edades (usando foreach): {promedioEdadConFor}");

// Forma corta
int sumatoriaEdadConSum = maestros.Sum(x => x.Edad);
double promedioEdadConSum = sumatoriaEdadConSum / maestros.Count;
Console.WriteLine($"Promedio de edades (usando sum): {promedioEdadConSum}\nSumatoria: {sumatoriaEdadConSum}");

// Sacando edades en una lista aparte
Console.WriteLine("\n Imprimiendo edades");
List<int> listaEdades = maestros.Select(x => x.Edad).ToList();
foreach (var edad in listaEdades)
{
    Console.WriteLine($"\n{edad}");
}

// Ordenar maestros por edad 
Console.WriteLine("\nOrdenando maestros por edad");
List<Maestro> maestrosOrdenadosPorEdad =
    maestros.OrderByDescending(x => x.Edad).ToList();

foreach (Maestro maestro in maestrosOrdenadosPorEdad)
{
    Console.WriteLine($"|Nombre: {maestro.Nombre} | Apellido: {maestro.Apellido} | Edad: {maestro.Edad} \n");
}

for (int i = 0; i <= maestros.Count; i++)
{
    Maestro maestro = maestros[i];
}




