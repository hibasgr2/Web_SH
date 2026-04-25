using Web_SH.Entity;
using Web_SH.Repos;

namespace Web_SH.Services
{
    public class CategoryService
    {
        private readonly CategoryRepos _categoryRepos;

        public CategoryService(CategoryRepos categoryRepos)
        {
            _categoryRepos = categoryRepos;
        }

        public List<Categorie> GetAllCategories()
        {
            return _categoryRepos.GetCategorieAll();
        }

        public Categorie? GetCategoryById(int id)
        {
            return _categoryRepos.GetCategorie(id);
        }
        public void CreateCategory(string nom)
        {
            var categorie = new Categorie();
            categorie.Nom = nom;
            _categoryRepos.AddCategory(categorie);
        }

        public void UpdateCategory(int id, string nom)
        {
            var categorie = _categoryRepos.GetCategorie(id);
            if (categorie == null)
                throw new KeyNotFoundException("Catégorie non trouvée");
            categorie.Nom = nom;
            _categoryRepos.UpdateCategorie(categorie);
        }
       
        public int CountCategories()
        {
            return _categoryRepos.GetCategorieAll().Count;
        }

    }

}