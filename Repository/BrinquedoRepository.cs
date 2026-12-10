using BrincaSpace.Data;
using BrincaSpace.Models;

namespace BrincaSpace.Repository;

public class BrinquedoRepository : IBrinquedoRepository
{
    private readonly DatabaseContext db;

    public BrinquedoRepository(DatabaseContext context) => db = context;

    public List<Brinquedo> ListarPorUsuario(int usuarioId) =>
        db.Brinquedos.Where(l => l.UsuarioId == usuarioId)
            .OrderByDescending(l => l.DataCadastroBrinquedo).ToList();

    public Brinquedo? BuscarPorId(int id, int usuarioId) =>
        db.Brinquedos.FirstOrDefault(l => l.Id == id && l.UsuarioId == usuarioId);

    public void Adicionar(Brinquedo brinquedo)
    {
        db.Brinquedos.Add(brinquedo);
        db.SaveChanges();
    }

    public void Atualizar(Brinquedo brinquedo) => db.SaveChanges();

    public void Excluir(Brinquedo brinquedo)
    {
        db.Brinquedos.Remove(brinquedo);
        db.SaveChanges();
    }
}
