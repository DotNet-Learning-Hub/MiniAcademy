using Dapper.Contrib.Extensions;
using Microsoft.Data.SqlClient;
using MiniAcademy.Common;
using MiniAcademy.Domain.Core.Contracts.Repositories;
using MiniAcademy.Domain.Core.Entities;

namespace MiniAcademy.Infrastructure.Repositories;

public class GenericRepository2<T> : IGenericRepository<T>
    where T : BaseEntity
{
    private readonly string connectionString;

    public GenericRepository2(string connectionString)
    {
        if (typeof(T) == typeof(Enrollment))
            throw new NotSupportedException("Use EnrollmentRepository for enrollments.");
        this.connectionString = connectionString;
    }

    public T? GetById(int id)
    {
        using var cn = new SqlConnection(connectionString);
        return cn.Get<T>(id);
    }

    public List<T> GetAll()
    {
        using var cn = new SqlConnection(connectionString);
        return cn.GetAll<T>().ToList();
    }

    public int Add(T item)
    {
        using var cn = new SqlConnection(connectionString);
        return checked((int)cn.Insert(item));
    }

    public bool Update(T item)
    {
        using var cn = new SqlConnection(connectionString);
        return cn.Update(item);
    }

    public bool Delete(int id)
    {
        using var cn = new SqlConnection(connectionString);
        var item = cn.Get<T>(id);
        return item != null && cn.Delete(item);
    }
}