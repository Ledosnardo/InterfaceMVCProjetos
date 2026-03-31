namespace Trabalho.Repositories
{
    public class ProjetoRepository : IProjetoRepository
    {
        private readonly AppDbContext _context;

        public ProjetoRepository(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Projeto> GetAll()
            => _context.Projetos.ToList();

        public Projeto GetById(int id)
            => _context.Projetos.Find(id);

        public void Add(Projeto projeto)
        {
            _context.Projetos.Add(projeto);
        }

        public void Update(Projeto projeto)
        {
            _context.Projetos.Update(projeto);
        }

        public void Delete(int id)
        {
            var projeto = GetById(id);
            if (projeto != null)
                _context.Projetos.Remove(projeto);
        }

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}
