using EsercizioDB6.Model;

namespace EsercizioDB6.Service
{
    public interface IServiceRubrica
    {
        public IEnumerable<Contatto> GetAll();
        public Contatto? GetById(int Id);
        public Contatto Add(Contatto contatto);
        public bool Update(int Id, Contatto contatto);
        public bool Delete(int Id);
    }
}
