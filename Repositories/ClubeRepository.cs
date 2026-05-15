using FUTEBOL_MVC.context;
using FUTEBOL_MVC.Models;

namespace FUTEBOL_MVC.Repositories
{
    public class ClubeRepository
    {
        private readonly ClubeDBContext _context;

        public ClubeRepository(ClubeDBContext context)
        {
             _context = context;   
        }

        public List<Clube> ObterClubes()
        {
            return _context.Clube.ToList();
        }

        public void Adicionar(Clube c)
        {
            _context.Clube.Add(c);
            _context.SaveChanges();
        }

        public void Remover(int id)
        {
            var clube = _context.Clube.FirstOrDefault(c => c.Id == id);

            if (clube == null)return;

            _context.Clube.Remove(clube);
            _context.SaveChanges();                  
        }
    }
}