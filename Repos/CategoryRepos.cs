using Microsoft.EntityFrameworkCore;
using Web_SH.Data;
using Web_SH.Entity;
namespace Web_SH.Repos
{
    public class CategoryRepos
    {
        public readonly MyDBContext _dbContext;
        public CategoryRepos(MyDBContext dbContext)
        {
            _dbContext = dbContext;
        }
        public List<Categorie> GetCategorieAll()
        {
            return _dbContext.Categories.ToList();
        }

        public Categorie? GetCategorie(int id)
        {
            return _dbContext.Categories.Find(id);
        }

        public void UpdateCategorie(Categorie Categorie)
        {
            _dbContext.Categories.Update(Categorie);
            _dbContext.SaveChanges();
        }

        public void DeleteCategory(int id)
        {
            var categorie = _dbContext.Categories.Find(id);
            if (categorie != null)
            {
                _dbContext.Categories.Remove(categorie);
                _dbContext.SaveChanges();
            }
        }

        public void AddCategory(Categorie categorie)
        {
            _dbContext.Categories.Add(categorie);
            _dbContext.SaveChanges();
        }
    }
}
