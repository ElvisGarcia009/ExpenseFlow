using ExpenseFlow.Core.Models;
using Microsoft.EntityFrameworkCore;


namespace ExpenseFlow.Core.DB
{
    public class ExpenseFlowDB(DbContextOptions<ExpenseFlowDB> options) : DbContext(options)
    {
        public DbSet<Transaccion> Transacciones { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
    }
}
