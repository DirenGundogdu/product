using System;

namespace Product.Application.Repositories;

public interface IRepository<T> where T : class
{
    Task Create(T entity);
    Task<IEnumerable<T>> GetAll(int pageNumber);
    Task<T> GetById(int id);
    Task Update(T entity);
    Task Delete(T entity);
}