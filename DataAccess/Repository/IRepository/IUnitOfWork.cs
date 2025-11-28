using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccess.Repository.IRepository
{
    public interface IUnitOfWork
    {
        IProductRepository? Product { get; }
        ICategoryRepository? Category { get; }
        void Save();
    }
}
