using Ecom.Core.Interfaces;
using Ecom.Core.Services;
using Ecom.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecom.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        public ICategoryRepository CategoryRepository { get; }

        public IProductRepository ProductRepository { get; }

        public IPhotoRepository PhotoRepository { get; }

        private readonly AppDbContext _context;
        private readonly IImageManagementService  _imageservice;
        public UnitOfWork(AppDbContext context, IImageManagementService imageservice)
        {
            _context = context;
            _imageservice = imageservice;

            CategoryRepository = new CategoryRepository(_context);
            ProductRepository = new ProductRepository(_context, _imageservice);
            PhotoRepository = new PhotoRepository(_context);
        }
    }
}
