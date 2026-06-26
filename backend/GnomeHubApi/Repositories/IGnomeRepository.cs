public interface IGnomeRepository
{
    Task<List<Gnome>> GetAll();
    Task<Gnome?> GetById(Guid id);
    void Add(Gnome gnome);
    void Update(Gnome gnome);
    void Delete(Gnome gnome);
}