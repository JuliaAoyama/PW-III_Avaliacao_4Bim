using BrincaSpace.Data;
using BrincaSpace.Models;

namespace BrincaSpace.Repository;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly DatabaseContext db;

    public UsuarioRepository(DatabaseContext context) => db = context;

    public Usuario? BuscarPorEmail(string email) =>
        db.Usuarios.FirstOrDefault(u => u.Email == email);

    public Usuario? BuscarPorId(int id) =>
        db.Usuarios.FirstOrDefault(u => u.Id == id);

    public void Adicionar(Usuario usuario)
    {
        db.Usuarios.Add(usuario);
        db.SaveChanges();
    }

    public bool EmailExistente(string email) =>
        db.Usuarios.Any(u => u.Email == email);
}
