using DomainLayer.Contracts;
using DomainLayer.Models;
using PersistenceLayer.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersistenceLayer.Repositories
{
    public class UnitOfWork(StoreDbContext _dbContext) : IUnitOfWork
    {
        private readonly Dictionary<string, object> _repositories = [];
        public IGenericRepository<TEntity, Tkey> GetRepository<TEntity, Tkey>() where TEntity : BaseEntity<Tkey>
        {
            //Get Type Name
            var typeName = typeof(TEntity).Name;
            //Dic<string,Object> --> Product .. Object From GenericRepository<Product>
            if (_repositories.ContainsKey(typeName))
                return (GenericRepository<TEntity, Tkey>)_repositories[typeName];

            //if (_repositories.TryGetValue(typeName, out object? value))
            //    return (GenericRepository<TEntity, Tkey>)value;
            else
            {
                //Creating Object
                var repo = new GenericRepository<TEntity,Tkey>(_dbContext);

                //_repositories[typeName] = repo; //Store Repo In Dictionary
                _repositories.Add(typeName, repo);
                return repo;
            }
        }

        public async Task<int> SaveChangesAsync()
            => await _dbContext.SaveChangesAsync();
    }
}
