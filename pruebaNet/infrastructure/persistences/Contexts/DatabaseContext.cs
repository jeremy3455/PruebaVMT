using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using System.Xml.Schema;

namespace infrastructure.persistences.Contexts
{
    public partial class DatabaseContext : DbContext
    {
        public DatabaseContext() {}

        public DatabaseContext(DbContextOptions<DatabaseContext> Options)
            : base(Options) {}

        public virtual DbSet<Rol> Rol { get; set; } = null;
        public virtual DbSet<Persona> Persona { get; set; } = null;
        public virtual DbSet<RolOpciones> RolOpciones { get; set; } = null;
        public virtual DbSet<Session> Session { get; set; } = null;
        public virtual DbSet<Usuarios> Usuarios { get; set; } = null;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasAnnotation("Relational:Collation", "Moder_Spanish_CI_AS");
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            OnModelCreatingPartial(modelBuilder);

        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);

    }
}
