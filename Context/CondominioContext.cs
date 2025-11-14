using Microsoft.EntityFrameworkCore;
using login_e_cadastro.Models; // ou ajuste se necessário
using CondominioApp.Models;

namespace CondominioApp.Context
{
    public class CondominioContext : DbContext
    {
        public CondominioContext(DbContextOptions<CondominioContext> options) : base(options) { }

        public DbSet<ContaMensal> ContasMensais { get; set; }
        public DbSet<ClienteInadimplente> ClientesInadimplentes { get; set; }
    }
}
