using Ecom.Core.DTO;
using Ecom.Core.Entities;
using Ecom.Core.Entities.product;
using Ecom.Core.Interfaces;
using Ecom.Core.Services;
using Ecom.Core.Sharing;
using Ecom.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.EntityFrameworkCore;

namespace Ecom.Infrastructure.Repositories
{
    public class ProductRepository : GenericRepository<Product>, IProductRepository
    {
        private readonly IImageManagementService imageService;

        public ProductRepository(AppDbContext context,IImageManagementService imageService) : base(context)
        {
            this.imageService = imageService;
        }

        public async Task<IEnumerable<ProductDTO>> GetAllAsync(ProductParams productParams)
        {
            var query = _context.Products
                                                 .Include(x => x.Category)
                                                 .Include(x => x.Photos)
                                                 .AsNoTracking();


            if (!String.IsNullOrEmpty(productParams.Search))
            {
                var SearchWords = productParams.Search.Split(' ');

                query = query.Where(x => SearchWords.All(m =>      
                    x.Name.ToLower().Contains(m.ToLower())
                )); 

            }

            if(productParams.CategoryId.HasValue)
            {
                query = query.Where(p => p.CategoryId == productParams.CategoryId.Value);
            }

            if (!string.IsNullOrEmpty(productParams.Sort))
            {
                query = productParams.Sort switch
                {
                    "price_asc" => query.OrderBy(p => p.NewPrice),
                    "price_desc" => query.OrderByDescending(p => p.NewPrice),
                    _ => query.OrderBy(p => p.Name),
                };
            }

            query = query.Skip((productParams.PageNumber - 1) * productParams.PageSize)
                         .Take(productParams.PageSize);

            return await query.Select(x=>x.ToProductDTO()).ToListAsync() ;
        }

        public async Task<bool> AddAsync(AddProductDTO addProductDTO)
        {
            if (addProductDTO is null) return false;

            var product = addProductDTO.ToProduct();

            await _context.Products.AddAsync(product);
            await _context.SaveChangesAsync(); 


            if(addProductDTO.Photos is not null&& addProductDTO.Photos.Any())
            {
                var Paths = await imageService.AddImageAsync(addProductDTO.Photos,addProductDTO.Name);
                
                var photos = Paths.Select(path => new Photo
                {
                    ProductId = product.Id,
                    ImageName = path
                }).ToList();

                await _context.Photos.AddRangeAsync(photos);
                await _context.SaveChangesAsync();
            }
            return true; 
        }


        public async Task<bool> UpdateAsync(UpdateProductDTO updatedProductDTO)
        {
            if (updatedProductDTO is null) return false;

            var product = await _context.Products.Include(x => x.Category).Include(x => x.Photos)
                .FirstOrDefaultAsync(x => x.Id == updatedProductDTO.Id);

            if (product is null) return false; 
            product.Name = updatedProductDTO.Name;
            product.Description = updatedProductDTO.Description;
            product.NewPrice = updatedProductDTO.NewPrice;
            product.OldPrice = updatedProductDTO.OldPrice;
            product.CategoryId = updatedProductDTO.CategoryId;


           

            if (updatedProductDTO.Photos is not null && updatedProductDTO.Photos.Count > 0)
            {
                var findPhotos = await _context.Photos.Where(x => x.ProductId == updatedProductDTO.Id).ToListAsync();
                foreach (var photo in findPhotos)
                {
                    imageService.DeleteImageAsync(photo.ImageName);
                }
                _context.Photos.RemoveRange(findPhotos);
                var ImagesSrc = await imageService.AddImageAsync(updatedProductDTO.Photos, updatedProductDTO.Name); 
                _context.Photos.AddRange(ImagesSrc.Select(p => new Photo { ProductId = product.Id, ImageName = p }));

            }
            await _context.SaveChangesAsync(); 

            return true; 
        }


        public override async Task DeleteAsync(int id)
        {
            var product = _context.Products.Include(x => x.Photos).FirstOrDefault(x => x.Id == id);
            if(product is not null)
            {
                var photos = _context.Photos.Where(x => x.ProductId == id).ToList();
                foreach (var photo in photos)
                {
                    imageService.DeleteImageAsync(photo.ImageName);
                }
                _context.Products.Remove(product);
                await _context.SaveChangesAsync(); 
            }



        }
    
    }
}
