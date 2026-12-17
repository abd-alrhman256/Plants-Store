using FinalProject.Core.Models;

namespace FinalProject.Core.Repository
{
    public interface ICategory_Repository
    {
        List<Category> GET_ALL_CATEGORIES();

        Category? GET_CATEGORY_BY_ID(int categoryId);

        void CREATE_CATEGORY(Category category);

        void UPDATE_CATEGORY(Category category);

        void DELETE_CATEGORY(int categoryId);
    }
}
