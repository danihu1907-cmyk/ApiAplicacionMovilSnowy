
using AReyes.Models;
using Microsoft.EntityFrameworkCore;
namespace Areyes.BaseDedatos
{
    public class AbarrotesReyesContext : DbContext
    {
        public AbarrotesReyesContext(DbContextOptions<AbarrotesReyesContext> options) : base(options) { }

        public virtual DbSet<ProductoEntity> Productos { get; set; }

        public virtual DbSet<EmpleadoEntity> Empleados { get; set; }

        public virtual DbSet<ProveedorEntity> Proveedores { get; set; }

        public virtual DbSet<UsuarioEntity> Usuarios { get; set; }

        public virtual DbSet<PagoEntity> Pagos { get; set; }

        public virtual DbSet<ClienteEntity> Clientes { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            modelBuilder.Entity<ProductoEntity>(entity =>

            {
                entity.ToTable("Productos");
                entity.HasKey(p => p.ProductoId).HasName("PK_productoId");

                entity.Property(u => u.ProductoId)
                   .HasColumnType("varchar")
                   .HasDefaultValueSql("generar_clave_producto()");


                entity.Property(p => p.NombreProducto)
                    .IsRequired();

                entity.Property(p => p.Cantidad)
                    .IsRequired();

                entity.Property(p => p.Precio)
                    .HasColumnType("numeric(10,2)");

                entity.Property(p => p.Descripcion)
                 .HasColumnType("varchar(200)")
                .IsRequired();

                entity.Property(p => p.Imagen)
               .HasColumnType("varchar(300)")
              .IsRequired();

            }
         );
            modelBuilder.Entity<EmpleadoEntity>(entity =>

            {
                entity.ToTable("Empleados");
                entity.HasKey(p => p.EmpleadoId).HasName("PK_EmpleadoId");

                entity.Property(u => u.EmpleadoId)
                   .HasColumnType("varchar")
                   .HasDefaultValueSql("generar_clave_Empleado()");

                entity.Property(p => p.NombreEmpleado)
                    .HasColumnType("varchar(70)")
                    .IsRequired();

                entity.Property(p => p.ApellidoPaterno)
                    .HasColumnType("varchar(70)")
                    .IsRequired();

                entity.Property(p => p.ApellidoMaterno)
                     .HasColumnType("varchar(70)");
                   

                entity.Property(p => p.Telefono)
                  .HasColumnType("varchar(15)")
                    .IsRequired();

                entity.Property(p => p.Curp)
                 .HasColumnType("varchar(18)")
                    .IsRequired();

            });

            modelBuilder.Entity<ProveedorEntity>(entity =>

            {
                entity.ToTable("Proveedores");
                entity.HasKey(p => p.ProveedorId).HasName("PK_ProveedorId");

                entity.Property(u => u.ProveedorId)
                   .HasColumnType("varchar")
                   .HasDefaultValueSql("generar_clave_Proveedor()");

                entity.Property(p => p.NombreProveedor)
                 .HasColumnType("varchar(70)")
                    .IsRequired();

                entity.Property(p => p.ApellidoPaterno)
                 .HasColumnType("varchar(70)")
                    .IsRequired();

                entity.Property(p => p.ApellidoMaterno)
                   .HasColumnType("varchar(70)");
                    

                entity.Property(p => p.Telefono)
                  .HasColumnType("varchar(15)")
                    .IsRequired();

                entity.Property(p => p.Rfc)
                 .HasColumnType("varchar(13)")
                    .IsRequired();
            });

            modelBuilder.Entity<UsuarioEntity>(entity =>
            {
                entity.ToTable("Usuarios");
                entity.HasKey(u => u.UsuarioId).HasName("PK_UsuarioId");

                entity.Property(u => u.UsuarioId)
                    .HasColumnType("varchar")
                    .HasDefaultValueSql("generar_clave_Usuario()");

                entity.Property(u => u.NombreUsuario)
                    .HasColumnType("varchar(70)")
                    .IsRequired();

                entity.Property(u => u.ApellidoPaterno)
                    .HasColumnType("varchar(70)")
                    .IsRequired();

                entity.Property(u => u.ApellidoMaterno)
                    .HasColumnType("varchar(70)");// opcional, sin IsRequired

                entity.Property(u => u.Telefono)
                    .HasColumnType("varchar(15)")
                    .IsRequired();

                entity.Property(u => u.CorreoElectronico)
                    .HasColumnType("varchar(150)") // suficiente para la mayoría de casos
                    .IsRequired();

                entity.Property(u => u.Contrasena)
                    .HasColumnType("varchar(256)") // recomendado para almacenar hash
                    .IsRequired();

                entity.Property(u => u.Rol)
                    .HasColumnType("varchar(50)")
                    .IsRequired();

            });

            modelBuilder.Entity<PagoEntity>(entity =>
            {
                entity.ToTable("Pagos");
                entity.HasKey(p => p.PagoId).HasName("PK_PagoId");

                entity.Property(u => u.PagoId).HasColumnType("varchar")
                .HasDefaultValueSql("generar_clave_Pago()");

                entity.Property(p => p.MercadoPagoId)
                    .HasColumnType("varchar(100)")
                    .IsRequired();

                entity.Property(p => p.Folio)
                    .HasColumnType("varchar(50)");
                // .IsRequired();

                entity.Property(p => p.MontoTotal)
                    .HasColumnType("numeric(10,2)")
                    .IsRequired();

                entity.Property(p => p.Moneda)
                    .HasColumnType("varchar(3)")
                    .IsRequired()
                    .HasDefaultValue("MXN");

                entity.Property(p => p.Estado)
                    .HasColumnType("varchar(50)")
                    .IsRequired();

                entity.Property(p => p.MetodoPago)
                    .HasColumnType("varchar(100)");

                entity.Property(p => p.UltimosDigitos)
                    .HasColumnType("varchar(50)");

                entity.Property(p => p.FechaPago)
                    .HasColumnType("timestamp")
                    .IsRequired()
                    .HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.Property(p => p.EmailCliente)
                    .HasColumnType("varchar(200)");

                entity.Property(p => p.NombreCliente)
                    .HasColumnType("varchar(200)");

                entity.Property(p => p.DireccionEnvio)
                    .HasColumnType("varchar(500)");

            });

            modelBuilder.Entity<ClienteEntity>(entity =>
            {
                entity.ToTable("Clientes");

                entity.HasKey(c => c.ClienteId).HasName("PK_ClienteId");

                entity.Property(c => c.ClienteId)
                    .HasColumnType("varchar")
                    .HasDefaultValueSql("generar_clave_Cliente()");

                entity.Property(c => c.NombreUsuario)
                    .HasColumnType("varchar(70)")
                    .IsRequired();

                entity.Property(c => c.Correo)
                    .HasColumnType("varchar(150)") // suficiente para la mayoría de casos
                    .IsRequired();

                entity.Property(c => c.Contrasena)
                    .HasColumnType("varchar(256)") // recomendado para almacenar hash
                    .IsRequired();
            });

        }
    }
}
