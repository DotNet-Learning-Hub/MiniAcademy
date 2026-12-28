using MiniAcademy.Common;

namespace MiniAcademy.Domain.Core.Contracts.Repositories;

public interface IGenericRepository<T> where T : BaseEntity
{
    T? GetById(int id);
    List<T> GetAll();
    int Add(T item);
    bool Update(T item);
    bool Delete(int id);
}