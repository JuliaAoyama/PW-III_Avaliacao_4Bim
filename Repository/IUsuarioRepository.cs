using BrincaSpace.Models;

namespace BrincaSpace.Repository;

public interface IUsuarioRepository
{
    Usuario? BuscarPorEmail(string email);
    Usuario? BuscarPorId(int id);
    void Adicionar(Usuario usuario);
    bool EmailExistente(string email);
}
