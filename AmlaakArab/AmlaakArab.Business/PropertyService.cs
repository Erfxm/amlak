using System;
using System.Collections.Generic;
using AmlaakArab.Models;
using AmlaakArab.Data.Repositories;

namespace AmlaakArab.Business
{
    public class PropertyService
    {
        private PropertyRepository _repository;

        public PropertyService()
        {
            _repository = new PropertyRepository();
        }

        public List<Property> GetAllProperties()
        {
            return _repository.GetAll();
        }

        public Property GetPropertyById(int id)
        {
            return _repository.GetById(id);
        }

        public void CreateProperty(Property property)
        {
            if (property == null)
                throw new ArgumentNullException(nameof(property));

            property.FileCode = GenerateFileCode();
            property.RegistrationDate = DateTime.Now;
            _repository.Add(property);
        }

        public void UpdateProperty(Property property)
        {
            if (property == null)
                throw new ArgumentNullException(nameof(property));

            _repository.Update(property);
        }

        public void DeleteProperty(int id)
        {
            _repository.Delete(id);
        }

        public List<Property> SearchProperties(int? minPrice, int? maxPrice, int? minArea, int? maxArea)
        {
            return _repository.Search(minPrice, maxPrice, minArea, maxArea);
        }

        private string GenerateFileCode()
        {
            return "FILE-" + DateTime.Now.ToString("yyyyMMddHHmmss");
        }
    }
}