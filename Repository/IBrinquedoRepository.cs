using BrincaSpace.Models;

namespace BrincaSpace.Repository;

public interface IBrinquedoRepository
{
    List<Brinquedo> ListarPorUsuario(int usuarioId);
    Brinquedo? BuscarPorId(int id, int usuarioId);
    void Adicionar(Brinquedo brinquedo);
    void Atualizar(Brinquedo brinquedo);
    void Excluir(Brinquedo brinquedo);
}
