namespace APIGPT.Services;
    using APIGPT.Interfaces;
using APIGPT.Models;

    public class LibrosServices : ILibrosService

{
    private static List<Libro> libros = new List<Libro>
    {
        new Libro {
            Id = Guid.NewGuid(),
            Titulo = "El Quijote",
            Autor = "Miguel de Cervantes",
            Disponible = true

        }

    };

    public List<Libro> GetAll() => libros.Where(l => l.Disponible).ToList();

    public Libro GetById(Guid id)
    {
        return libros.FirstOrDefault(l => l.Id == id);
    }
    public Libro Create(Libro libro)
    {
        libro.Id = Guid.NewGuid();
        libros.Add(libro);
        return libro;
    }
    public bool Update(Guid id, Libro libro)
    {
        var existingLibro = GetById(id);
        if (existingLibro == null) return false;
        existingLibro.Titulo = libro.Titulo;
        existingLibro.Autor = libro.Autor;
        existingLibro.Disponible = libro.Disponible;
        return true;
    }
    public bool ChangeStatus(Guid id)
    {
        var libro = GetById(id);
        if (libro == null) return false;
        libro.Disponible = !libro.Disponible;
        return true;
    }
}

