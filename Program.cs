using System;
using System.Collections.Generic;
using System.Linq;
using EJERCICIOS.Models;
class Program
{
    static void Main()
    {

        List<Persona> personas =
        [
            new Persona("david", 18),
           new Persona("juan", 29),
           new Persona("jose", 16),
           new Persona("steven", 24),
       ];
        var mayores = personas.Where(e => e.edad > 17);
        foreach (var e in mayores)
        {
            e.Saludar();
        }
        Console.WriteLine("ejericio 2");
        List<Producto> productos = new List<Producto>()
        {
            new Producto { Id = 1, Nombre = "Laptop", Precio = 800 },
            new Producto { Id = 2, Nombre = "Mouse", Precio = 20 },
            new Producto { Id = 3, Nombre = "Teclado", Precio = 50 }
        };

        var caros = productos
                    .Where(p => p.Precio > 30)
                    .OrderBy(p => p.Precio);

        foreach (var p in caros)
        {
            Console.WriteLine($"{p.Nombre} - {p.Precio}");
        }
        Console.WriteLine("ejercicio 3");
        List<Estudiante> estudiantes = new List<Estudiante>()
{
    new Estudiante { Id = 1, Nombre = "Ana", CursoId = 1 },
    new Estudiante { Id = 2, Nombre = "Luis", CursoId = 2 },
    new Estudiante { Id = 3, Nombre = "Carlos", CursoId = 1 }
};

        List<Curso> cursos = new List<Curso>()
{
    new Curso { Id = 1, Nombre = "Matemáticas" },
    new Curso { Id = 2, Nombre = "Programación" }
};
          var resultado =
    from e in estudiantes
    join c in cursos
    on e.CursoId equals c.Id
    select new
    {
        Estudiante = e.Nombre,
        Curso = c.Nombre
    };

foreach (var r in resultado)
{
    Console.WriteLine($"{r.Estudiante} - {r.Curso}");
}
    }
}
class Persona
{
    public string nombre { get; set; }
    public int edad { get; set; }

    public Persona(string nombre, int edad)
    {
        this.nombre = nombre;
        this.edad = edad;

    }
    public void Saludar()
    {
        Console.WriteLine($"hola soy {this.nombre} tengo {this.edad} de edad");
    }
}
