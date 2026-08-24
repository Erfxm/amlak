using System;
using System.Collections.Generic;
using System.Linq;
using AmlaakArab.Models;

namespace AmlaakArab.Data.Repositories
{
    public class PropertyRepository
    {
        private ApplicationDbContext _context;

        public PropertyRepository()
        {
            _context = new ApplicationDbContext();
        }

        public List<Property> GetAll()
        {
            return _context.Properties.ToList();
        }

        public Property GetById(int id)
        {
            return _context.Properties.FirstOrDefault(p => p.Id == id);
        }

        public void Add(Property property)
        {
            property.CreatedAt = DateTime.Now;
            _context.Properties.Add(property);
            _context.SaveChanges();
        }

        public void Update(Property property)
        {
            property.UpdatedAt = DateTime.Now;
            _context.Entry(property).State = System.Data.Entity.EntityState.Modified;
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var property = GetById(id);
            if (property != null)
            {
                _context.Properties.Remove(property);
                _context.SaveChanges();
            }
        }

        public List<Property> Search(int? minPrice, int? maxPrice, int? minArea, int? maxArea)
        {
            var query = _context.Properties.AsQueryable();

            if (minPrice.HasValue)
                query = query.Where(p => p.SalePrice >= minPrice);

            if (maxPrice.HasValue)
                query = query.Where(p => p.SalePrice <= maxPrice);

            if (minArea.HasValue)
                query = query.Where(p => p.Area >= minArea);

            if (maxArea.HasValue)
                query = query.Where(p => p.Area <= maxArea);

            return query.ToList();
        }
    }
}