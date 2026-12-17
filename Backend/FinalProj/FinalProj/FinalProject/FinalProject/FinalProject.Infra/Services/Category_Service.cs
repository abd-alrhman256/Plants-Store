using FinalProject.Core.Models;
using FinalProject.Core.Repository;
using FinalProject.Core.Services;
using Oracle.ManagedDataAccess.Client;

namespace FinalProject.Infra.Services
{
    public class Category_Service : ICategory_Service
    {
        private readonly ICategory_Repository categoryRepository;

        public Category_Service(ICategory_Repository categoryRepository)
        {
            this.categoryRepository = categoryRepository;
        }

        public List<Category> GET_ALL_CATEGORIES()
        {
            return categoryRepository.GET_ALL_CATEGORIES();
        }

        public Category? GET_CATEGORY_BY_ID(int categoryId)
        {
            return categoryRepository.GET_CATEGORY_BY_ID(categoryId);
        }

        public void CREATE_CATEGORY(Category category)
        {
            categoryRepository.CREATE_CATEGORY(category);
        }

        public void UPDATE_CATEGORY(Category category)
        {
            categoryRepository.UPDATE_CATEGORY(category);
        }

        public void DELETE_CATEGORY(int categoryId)
        {
            try
            {
                categoryRepository.DELETE_CATEGORY(categoryId);
            }
            catch (OracleException exception) when (exception.Number == 20001)
            {
                throw new InvalidOperationException("Cannot delete a category that still has products.");
            }
        }
    }
}
