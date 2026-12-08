using Microsoft.EntityFrameworkCore;
using TARge25Shop.Core.Domain;
using TARge25Shop.Core.Dto;
using TARge25Shop.Core.ServiceInterface;
using TARge25Shop.Data;

namespace TARge25Shop.ApplicationServices.Services
{
    public class LibaryServices : ILibaryServices
    {
        private readonly TARge25ShopContext _context;
        

        public LibaryServices
            (
                TARge25ShopContext context
            )
        {
            _context = context;
        }

        

        public async Task<Libary> Create(LibaryDto dto)
        {
            Libary libary = new();

            libary.Id = Guid.NewGuid();
            libary.Title = dto.Title;
            libary.Author = dto.Author;
            libary.PublishedYear = dto.PublishedYear;
            libary.IsAvailable = dto.IsAvailable;
            libary.CreatedAt = DateTime.Now;
            libary.ModifiedAt = DateTime.Now;

 

            _context.Libaries.Add(libary);
            await _context.SaveChangesAsync();

            return libary;
        }

        public async Task<Libary> Update(LibaryDto dto)
        {
            Libary libary = new();

            libary.Id = dto.Id;
            libary.Title = dto.Title;
            libary.Author = dto.Author;
            libary.PublishedYear = dto.PublishedYear;
            libary.IsAvailable = dto.IsAvailable;
            libary.CreatedAt = dto.CreatedAt;
            libary.ModifiedAt = DateTime.Now;

            _context.Libaries.Update(libary);
            await _context.SaveChangesAsync();

            return libary;
        }


        public async Task<Libary> DetailAsync(Guid id)
        {
            var liBary = await _context.Libaries
                .FirstOrDefaultAsync(x => x.Id == id);

            return liBary;
        }

        public async Task<Libary> Delete(Guid id)
        {
            var liBary = await _context.Libaries
                .FirstOrDefaultAsync(x => x.Id == id);


            _context.Libaries.Remove(liBary);
            await _context.SaveChangesAsync();

            return liBary;
        }
    }
}
