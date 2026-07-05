using GestionVideojuegos.Models;
using GestionVideojuegos.Services;
using Spectre.Console;

VideojuegoService servicio = new VideojuegoService();

servicio.Agregar(new Videojuego(1, "Minecraft", "Sandbox", "PC", 29.99m));
servicio.Agregar(new Videojuego(2, "GTA V", "Acción", "PC", 39.99m));

bool salir = false;

while (!salir)
{
    Console.Clear();

    var opcion = AnsiConsole.Prompt(
        new SelectionPrompt<string>()
            .Title("[green]=== GESTIÓN DE VIDEOJUEGOS ===[/]")
            .AddChoices("Listar videojuegos", "Registrar videojuego", "Eliminar videojuego", "Salir"));

    switch (opcion)
    {
        case "Listar videojuegos":

            var tabla = new Table();
            tabla.Border(TableBorder.Rounded);

            tabla.AddColumn("ID");
            tabla.AddColumn("Nombre");
            tabla.AddColumn("Género");
            tabla.AddColumn("Plataforma");
            tabla.AddColumn("Precio");

            foreach (var juego in servicio.ObtenerTodos())
            {
                tabla.AddRow(
                    juego.Id.ToString(),
                    juego.Nombre,
                    juego.Genero,
                    juego.Plataforma,
                    "$" + juego.Precio);
            }

            AnsiConsole.Write(tabla);

            Console.ReadKey();
            break;

        case "Registrar videojuego":

            int id = AnsiConsole.Ask<int>("Ingrese el ID:");
            string nombre = AnsiConsole.Ask<string>("Ingrese el nombre:");
            string genero = AnsiConsole.Ask<string>("Ingrese el género:");
            string plataforma = AnsiConsole.Ask<string>("Ingrese la plataforma:");
            decimal precio = AnsiConsole.Ask<decimal>("Ingrese el precio:");

            if (servicio.Agregar(new Videojuego(id, nombre, genero, plataforma, precio)))
                AnsiConsole.MarkupLine("[green]Videojuego registrado correctamente.[/]");
            else
                AnsiConsole.MarkupLine("[red]Ya existe un videojuego con ese ID.[/]");

            Console.ReadKey();
            break;

        case "Eliminar videojuego":

            int eliminar = AnsiConsole.Ask<int>("Ingrese el ID del videojuego:");

            if (servicio.Eliminar(eliminar))
                AnsiConsole.MarkupLine("[green]Videojuego eliminado correctamente.[/]");
            else
                AnsiConsole.MarkupLine("[red]No existe un videojuego con ese ID.[/]");

            Console.ReadKey();
            break;

        case "Salir":
            salir = true;
            break;
    }
}