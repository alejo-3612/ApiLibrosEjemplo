using APIGPT.Models;

namespace APIGPT.Interfaces
{
      public interface ILibrosService
    {
            List<Libro> GetAll();
            Libro GetById(Guid id);
            Libro Create(Libro libro);
            bool Update(Guid id, Libro libro);
            bool ChangeStatus(Guid id);

        }
}

