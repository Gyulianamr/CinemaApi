using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CinemaApi.Models;

public partial class CinemaDbContext : DbContext
{
    public CinemaDbContext()
    {
    }

    public CinemaDbContext(DbContextOptions<CinemaDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Actore> Actores { get; set; }

    public virtual DbSet<Boleto> Boletos { get; set; }

    public virtual DbSet<Butaca> Butacas { get; set; }

    public virtual DbSet<ButacasDisponiblesPorFuncion> ButacasDisponiblesPorFuncions { get; set; }

    public virtual DbSet<Cartelera> Carteleras { get; set; }

    public virtual DbSet<CarteleraActiva> CarteleraActivas { get; set; }

    public virtual DbSet<CategoriasProducto> CategoriasProductos { get; set; }

    public virtual DbSet<ClasificacionesPelicula> ClasificacionesPeliculas { get; set; }

    public virtual DbSet<Cliente> Clientes { get; set; }

    public virtual DbSet<Combo> Combos { get; set; }

    public virtual DbSet<CombosVendido> CombosVendidos { get; set; }

    public virtual DbSet<Departamento> Departamentos { get; set; }

    public virtual DbSet<DetallesProductosTamano> DetallesProductosTamanos { get; set; }

    public virtual DbSet<Directore> Directores { get; set; }

    public virtual DbSet<Empleado> Empleados { get; set; }

    public virtual DbSet<EmpleadosDepartamento> EmpleadosDepartamentos { get; set; }

    public virtual DbSet<Factura> Facturas { get; set; }

    public virtual DbSet<FacturasBoleto> FacturasBoletos { get; set; }

    public virtual DbSet<FacturasCombo> FacturasCombos { get; set; }

    public virtual DbSet<FacturasProducto> FacturasProductos { get; set; }

    public virtual DbSet<FormatosPelicula> FormatosPeliculas { get; set; }

    public virtual DbSet<Funcione> Funciones { get; set; }

    public virtual DbSet<GenerosPelicula> GenerosPeliculas { get; set; }

    public virtual DbSet<HorariosFuncione> HorariosFunciones { get; set; }

    public virtual DbSet<HorariosFuncionesActuale> HorariosFuncionesActuales { get; set; }

    public virtual DbSet<Idioma> Idiomas { get; set; }

    public virtual DbSet<IngresosPorFecha> IngresosPorFechas { get; set; }

    public virtual DbSet<MetodosPago> MetodosPagos { get; set; }

    public virtual DbSet<Pelicula> Peliculas { get; set; }

    public virtual DbSet<PeliculasActore> PeliculasActores { get; set; }

    public virtual DbSet<Persona> Personas { get; set; }

    public virtual DbSet<ProductosDulcerium> ProductosDulceria { get; set; }

    public virtual DbSet<ProductosPorCombo> ProductosPorCombos { get; set; }

    public virtual DbSet<Promocione> Promociones { get; set; }

    public virtual DbSet<PromocionesBoleto> PromocionesBoletos { get; set; }

    public virtual DbSet<Sala> Salas { get; set; }

    public virtual DbSet<StockDulcerium> StockDulceria { get; set; }

    public virtual DbSet<TamanosProducto> TamanosProductos { get; set; }

    public virtual DbSet<Telefono> Telefonos { get; set; }

    public virtual DbSet<TiposButaca> TiposButacas { get; set; }

    public virtual DbSet<TiposEntrada> TiposEntradas { get; set; }

    public virtual DbSet<TiposSala> TiposSalas { get; set; }

    public virtual DbSet<TurnosEmpleado> TurnosEmpleados { get; set; }

    public virtual DbSet<TurnosEmpleadosHoy> TurnosEmpleadosHoys { get; set; }

    public virtual DbSet<VentasPorFactura> VentasPorFacturas { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=tcp:cine.database.windows.net,1433;Initial Catalog=cinemaDB;User ID=cineadmin;Password=cine0529*;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Actore>(entity =>
        {
            entity.HasKey(e => e.IdActor).HasName("PK__Actores__77018F4A50B93BFF");

            entity.HasOne(d => d.IdPersonaNavigation).WithMany(p => p.Actores)
                .HasForeignKey(d => d.IdPersona)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Actores_Personas");
        });

        modelBuilder.Entity<Boleto>(entity =>
        {
            entity.HasKey(e => e.IdBoleto).HasName("PK__Boletos__362F6EA0EEC91283");

            entity.Property(e => e.EstadoBoleto).HasMaxLength(50);
            entity.Property(e => e.Precio).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.IdButacaNavigation).WithMany(p => p.Boletos)
                .HasForeignKey(d => d.IdButaca)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Boletos_Butacas");

            entity.HasOne(d => d.IdFuncionNavigation).WithMany(p => p.Boletos)
                .HasForeignKey(d => d.IdFuncion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Boletos_Funciones");

            entity.HasOne(d => d.IdTipoEntradaNavigation).WithMany(p => p.Boletos)
                .HasForeignKey(d => d.IdTipoEntrada)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Boletos_TiposEntradas");
        });

        modelBuilder.Entity<Butaca>(entity =>
        {
            entity.HasKey(e => e.IdButaca).HasName("PK__Butacas__4AE63A04C4E44196");

            entity.Property(e => e.Disponible).HasDefaultValue(true);
            entity.Property(e => e.Fila).HasMaxLength(5);

            entity.HasOne(d => d.IdSalaNavigation).WithMany(p => p.Butacas)
                .HasForeignKey(d => d.IdSala)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Butacas_Salas");

            entity.HasOne(d => d.IdTipoButacaNavigation).WithMany(p => p.Butacas)
                .HasForeignKey(d => d.IdTipoButaca)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Butacas_TiposButacas");
        });

        modelBuilder.Entity<ButacasDisponiblesPorFuncion>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("ButacasDisponiblesPorFuncion");

            entity.Property(e => e.Fila).HasMaxLength(5);
            entity.Property(e => e.Pelicula).HasMaxLength(100);
            entity.Property(e => e.PrecioAdicional).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Sala).HasMaxLength(10);
            entity.Property(e => e.TipoButaca).HasMaxLength(50);
        });

        modelBuilder.Entity<Cartelera>(entity =>
        {
            entity.HasKey(e => e.IdCartelera).HasName("PK__Carteler__61A13F6A04227F25");

            entity.ToTable("Cartelera");

            entity.HasOne(d => d.IdFormatoNavigation).WithMany(p => p.Carteleras)
                .HasForeignKey(d => d.IdFormato)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Cartelera_Formatos");

            entity.HasOne(d => d.IdPeliculaNavigation).WithMany(p => p.Carteleras)
                .HasForeignKey(d => d.IdPelicula)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Cartelera_Peliculas");

            entity.HasOne(d => d.IdSalaNavigation).WithMany(p => p.Carteleras)
                .HasForeignKey(d => d.IdSala)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Cartelera_Salas");
        });

        modelBuilder.Entity<CarteleraActiva>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("CarteleraActiva");

            entity.Property(e => e.Formato).HasMaxLength(50);
            entity.Property(e => e.Genero).HasMaxLength(50);
            entity.Property(e => e.Pelicula).HasMaxLength(100);
            entity.Property(e => e.Sala).HasMaxLength(10);
        });

        modelBuilder.Entity<CategoriasProducto>(entity =>
        {
            entity.HasKey(e => e.IdCategoriaProducto).HasName("PK__Categori__8A4F21C333F3AF62");

            entity.HasIndex(e => e.Nombre, "UQ_CategoriasProductos_Nombre").IsUnique();

            entity.Property(e => e.Nombre).HasMaxLength(50);
        });

        modelBuilder.Entity<ClasificacionesPelicula>(entity =>
        {
            entity.HasKey(e => e.IdClasificacion).HasName("PK__Clasific__4CABC778530FCB93");

            entity.HasIndex(e => e.Nombre, "UQ_ClasificacionesPeliculas_Nombre").IsUnique();

            entity.Property(e => e.Nombre).HasMaxLength(10);
        });

        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.HasKey(e => e.IdCliente).HasName("PK__Clientes__D5946642FDEA6BCF");

            entity.Property(e => e.FechaRegistro).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.IdPersonaNavigation).WithMany(p => p.Clientes)
                .HasForeignKey(d => d.IdPersona)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Clientes_Personas");
        });

        modelBuilder.Entity<Combo>(entity =>
        {
            entity.HasKey(e => e.IdCombo).HasName("PK__Combos__D65BF2C8CC02B9FF");

            entity.HasIndex(e => e.Nombre, "UQ_Combos_Nombre").IsUnique();

            entity.Property(e => e.Nombre).HasMaxLength(100);
            entity.Property(e => e.Precio).HasColumnType("decimal(10, 2)");
        });

        modelBuilder.Entity<CombosVendido>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("CombosVendidos");

            entity.Property(e => e.Combo).HasMaxLength(100);
            entity.Property(e => e.PrecioUnitario).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Producto).HasMaxLength(100);
            entity.Property(e => e.Subtotal).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Tamano).HasMaxLength(50);
        });

        modelBuilder.Entity<Departamento>(entity =>
        {
            entity.HasKey(e => e.IdDepartamento).HasName("PK__Departam__787A433D249B1ED0");

            entity.HasIndex(e => e.Nombre, "UQ_Departamentos_Nombre").IsUnique();

            entity.Property(e => e.Nombre).HasMaxLength(50);
        });

        modelBuilder.Entity<DetallesProductosTamano>(entity =>
        {
            entity.HasKey(e => e.IdDetalle).HasName("PK__Detalles__E43646A58A651CF1");

            entity.Property(e => e.Precio).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.IdProductoNavigation).WithMany(p => p.DetallesProductosTamanos)
                .HasForeignKey(d => d.IdProducto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DetallesProductosTamanos_Productos");

            entity.HasOne(d => d.IdTamanoProductoNavigation).WithMany(p => p.DetallesProductosTamanos)
                .HasForeignKey(d => d.IdTamanoProducto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DetallesProductosTamanos_Tamanos");
        });

        modelBuilder.Entity<Directore>(entity =>
        {
            entity.HasKey(e => e.IdDirector).HasName("PK__Director__FE31570D254F9AEB");

            entity.HasOne(d => d.IdPersonaNavigation).WithMany(p => p.Directores)
                .HasForeignKey(d => d.IdPersona)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Directores_Personas");
        });

        modelBuilder.Entity<Empleado>(entity =>
        {
            entity.HasKey(e => e.IdEmpleado).HasName("PK__Empleado__CE6D8B9E23577F61");

            entity.Property(e => e.Puesto).HasMaxLength(50);
            entity.Property(e => e.Salario).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.IdPersonaNavigation).WithMany(p => p.Empleados)
                .HasForeignKey(d => d.IdPersona)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Empleados_Personas");
        });

        modelBuilder.Entity<EmpleadosDepartamento>(entity =>
        {
            entity.HasKey(e => new { e.IdEmpleado, e.IdDepartamento }).HasName("PK__Empleado__09EA2FAD9B433459");

            entity.Property(e => e.FechaAsignacion).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.IdDepartamentoNavigation).WithMany(p => p.EmpleadosDepartamentos)
                .HasForeignKey(d => d.IdDepartamento)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpleadosDepartamentos_Departamentos");

            entity.HasOne(d => d.IdEmpleadoNavigation).WithMany(p => p.EmpleadosDepartamentos)
                .HasForeignKey(d => d.IdEmpleado)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpleadosDepartamentos_Empleados");
        });

        modelBuilder.Entity<Factura>(entity =>
        {
            entity.HasKey(e => e.IdFactura).HasName("PK__Facturas__50E7BAF1DE808572");

            entity.Property(e => e.FechaVenta)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.MontoTotal).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.IdClienteNavigation).WithMany(p => p.Facturas)
                .HasForeignKey(d => d.IdCliente)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Facturas_Clientes");

            entity.HasOne(d => d.IdEmpleadoNavigation).WithMany(p => p.Facturas)
                .HasForeignKey(d => d.IdEmpleado)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Facturas_Empleados");

            entity.HasOne(d => d.IdMetodoPagoNavigation).WithMany(p => p.Facturas)
                .HasForeignKey(d => d.IdMetodoPago)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Facturas_MetodosPago");
        });

        modelBuilder.Entity<FacturasBoleto>(entity =>
        {
            entity.HasKey(e => new { e.IdFactura, e.IdBoleto }).HasName("PK__Facturas__43854C1B285590F8");

            entity.Property(e => e.PrecioUnitario).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Subtotal).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.IdBoletoNavigation).WithMany(p => p.FacturasBoletos)
                .HasForeignKey(d => d.IdBoleto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_FacturasBoletos_Boletos");

            entity.HasOne(d => d.IdFacturaNavigation).WithMany(p => p.FacturasBoletos)
                .HasForeignKey(d => d.IdFactura)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_FacturasBoletos_Facturas");
        });

        modelBuilder.Entity<FacturasCombo>(entity =>
        {
            entity.HasKey(e => new { e.IdFactura, e.IdCombo }).HasName("PK__Facturas__CD8205DDE6EB33B3");

            entity.Property(e => e.PrecioUnitario).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Subtotal).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.IdComboNavigation).WithMany(p => p.FacturasCombos)
                .HasForeignKey(d => d.IdCombo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_FacturasCombos_Combos");

            entity.HasOne(d => d.IdFacturaNavigation).WithMany(p => p.FacturasCombos)
                .HasForeignKey(d => d.IdFactura)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_FacturasCombos_Facturas");
        });

        modelBuilder.Entity<FacturasProducto>(entity =>
        {
            entity.HasKey(e => new { e.IdFactura, e.IdDetalleProductoTamano }).HasName("PK__Facturas__7A6B9A64E9A47EF9");

            entity.Property(e => e.PrecioUnitario).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Subtotal).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.IdDetalleProductoTamanoNavigation).WithMany(p => p.FacturasProductos)
                .HasForeignKey(d => d.IdDetalleProductoTamano)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_FacturasProductos_Detalles");

            entity.HasOne(d => d.IdFacturaNavigation).WithMany(p => p.FacturasProductos)
                .HasForeignKey(d => d.IdFactura)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_FacturasProductos_Facturas");
        });

        modelBuilder.Entity<FormatosPelicula>(entity =>
        {
            entity.HasKey(e => e.IdFormato).HasName("PK__Formatos__A704316442F5FB47");

            entity.HasIndex(e => e.Nombre, "UQ_FormatosPeliculas_Nombre").IsUnique();

            entity.Property(e => e.Nombre).HasMaxLength(50);
        });

        modelBuilder.Entity<Funcione>(entity =>
        {
            entity.HasKey(e => e.IdFuncion).HasName("PK__Funcione__7D41328867BB5360");

            entity.Property(e => e.Precio).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.IdCarteleraNavigation).WithMany(p => p.Funciones)
                .HasForeignKey(d => d.IdCartelera)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Funciones_Cartelera");

            entity.HasOne(d => d.IdIdiomaNavigation).WithMany(p => p.Funciones)
                .HasForeignKey(d => d.IdIdioma)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Funciones_Idiomas");
        });

        modelBuilder.Entity<GenerosPelicula>(entity =>
        {
            entity.HasKey(e => e.IdGenero).HasName("PK__GenerosP__0F834988043B96C3");

            entity.HasIndex(e => e.Nombre, "UQ_GenerosPeliculas_Nombre").IsUnique();

            entity.Property(e => e.Nombre).HasMaxLength(50);
        });

        modelBuilder.Entity<HorariosFuncione>(entity =>
        {
            entity.HasKey(e => e.IdHorarioFuncion).HasName("PK__Horarios__8D3C10D886507D58");

            entity.HasOne(d => d.IdFuncionNavigation).WithMany(p => p.HorariosFunciones)
                .HasForeignKey(d => d.IdFuncion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HorariosFunciones_Funciones");
        });

        modelBuilder.Entity<HorariosFuncionesActuale>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("HorariosFuncionesActuales");

            entity.Property(e => e.Formato).HasMaxLength(50);
            entity.Property(e => e.Idioma).HasMaxLength(50);
            entity.Property(e => e.Pelicula).HasMaxLength(100);
            entity.Property(e => e.Precio).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Sala).HasMaxLength(10);
        });

        modelBuilder.Entity<Idioma>(entity =>
        {
            entity.HasKey(e => e.IdIdioma).HasName("PK__Idiomas__C867BD36BE2B9F79");

            entity.HasIndex(e => e.CodigoIso, "UQ_Idiomas_CodigoIso").IsUnique();

            entity.Property(e => e.CodigoIso).HasMaxLength(5);
            entity.Property(e => e.Nombre).HasMaxLength(50);
        });

        modelBuilder.Entity<IngresosPorFecha>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("IngresosPorFecha");

            entity.Property(e => e.IngresosTotales).HasColumnType("decimal(38, 2)");
        });

        modelBuilder.Entity<MetodosPago>(entity =>
        {
            entity.HasKey(e => e.IdMetodoPago).HasName("PK__MetodosP__6F49A9BE056CC26A");

            entity.ToTable("MetodosPago");

            entity.HasIndex(e => e.Nombre, "UQ_MetodosPago_Nombre").IsUnique();

            entity.Property(e => e.Nombre).HasMaxLength(50);
        });

        modelBuilder.Entity<Pelicula>(entity =>
        {
            entity.HasKey(e => e.IdPelicula).HasName("PK__Pelicula__60537FD00B8BB31B");
            entity.Property(e => e.Sinopsis).HasMaxLength(500);
            entity.Property(e => e.Titulo).HasMaxLength(100);

            entity.HasOne(d => d.IdClasificacionNavigation).WithMany(p => p.Peliculas)
                .HasForeignKey(d => d.IdClasificacion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Peliculas_Clasificaciones");

            entity.HasOne(d => d.IdDirectorNavigation).WithMany(p => p.Peliculas)
                .HasForeignKey(d => d.IdDirector)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Peliculas_Directores");

            entity.HasOne(d => d.IdGeneroNavigation).WithMany(p => p.Peliculas)
                .HasForeignKey(d => d.IdGenero)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Peliculas_Generos");

            entity.HasMany(d => d.IdIdiomas).WithMany(p => p.IdPeliculas)
                .UsingEntity<Dictionary<string, object>>(
                    "PeliculasIdioma",
                    r => r.HasOne<Idioma>().WithMany()
                        .HasForeignKey("IdIdioma")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_PeliculasIdiomas_Idiomas"),
                    l => l.HasOne<Pelicula>().WithMany()
                        .HasForeignKey("IdPelicula")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_PeliculasIdiomas_Peliculas"),
                    j =>
                    {
                        j.HasKey("IdPelicula", "IdIdioma").HasName("PK__Pelicula__1CD50403E1CA7D8A");
                        j.ToTable("PeliculasIdiomas");
                    });
        });

        modelBuilder.Entity<PeliculasActore>(entity =>
        {
            entity.HasKey(e => new { e.IdPelicula, e.IdActor }).HasName("PK__Pelicula__D7236724010C6150");

            entity.Property(e => e.Rol).HasMaxLength(100);

            entity.HasOne(d => d.IdActorNavigation).WithMany(p => p.PeliculasActores)
                .HasForeignKey(d => d.IdActor)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PeliculasActores_Actores");

            entity.HasOne(d => d.IdPeliculaNavigation).WithMany(p => p.PeliculasActores)
                .HasForeignKey(d => d.IdPelicula)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PeliculasActores_Peliculas");
        });

        modelBuilder.Entity<Persona>(entity =>
        {
            entity.HasKey(e => e.IdPersona).HasName("PK__Personas__2EC8D2AC03A210E1");

            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.Papellido)
                .HasMaxLength(50)
                .HasColumnName("PApellido");
            entity.Property(e => e.Pnombre)
                .HasMaxLength(50)
                .HasColumnName("PNombre");
            entity.Property(e => e.Sapellido)
                .HasMaxLength(50)
                .HasColumnName("SApellido");
            entity.Property(e => e.Snombre)
                .HasMaxLength(50)
                .HasColumnName("SNombre");
        });

        modelBuilder.Entity<ProductosDulcerium>(entity =>
        {
            entity.HasKey(e => e.IdProducto).HasName("PK__Producto__09889210CB32ED1E");

            entity.Property(e => e.Imagen)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("imagen");
            entity.Property(e => e.Nombre).HasMaxLength(100);

            entity.HasOne(d => d.IdCategoriaProductoNavigation).WithMany(p => p.ProductosDulceria)
                .HasForeignKey(d => d.IdCategoriaProducto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ProductosDulceria_Categorias");
        });

        modelBuilder.Entity<ProductosPorCombo>(entity =>
        {
            entity.HasKey(e => e.IdProductoPorCombo).HasName("PK__Producto__DB6D1C722E3EFAB5");

            entity.ToTable("ProductosPorCombo");

            entity.HasOne(d => d.IdComboNavigation).WithMany(p => p.ProductosPorCombos)
                .HasForeignKey(d => d.IdCombo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ProductosPorCombo_Combos");

            entity.HasOne(d => d.IdDetalleProductoTamanoNavigation).WithMany(p => p.ProductosPorCombos)
                .HasForeignKey(d => d.IdDetalleProductoTamano)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ProductosPorCombo_Detalles");
        });

        modelBuilder.Entity<Promocione>(entity =>
        {
            entity.HasKey(e => e.IdPromocion).HasName("PK__Promocio__35F6C2A5EDACB92E");

            entity.HasIndex(e => e.Nombre, "UQ_Promociones_Nombre").IsUnique();

            entity.Property(e => e.Nombre).HasMaxLength(100);
            entity.Property(e => e.PorcentajeDescuento).HasColumnType("decimal(5, 2)");
        });

        modelBuilder.Entity<PromocionesBoleto>(entity =>
        {
            entity.HasKey(e => e.IdPromocionBoleto).HasName("PK__Promocio__97804495709AF857");

            entity.Property(e => e.DescuentoAplicado).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.IdBoletoNavigation).WithMany(p => p.PromocionesBoletos)
                .HasForeignKey(d => d.IdBoleto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PromocionesBoletos_Boletos");

            entity.HasOne(d => d.IdPromocionNavigation).WithMany(p => p.PromocionesBoletos)
                .HasForeignKey(d => d.IdPromocion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PromocionesBoletos_Promociones");
        });

        modelBuilder.Entity<Sala>(entity =>
        {
            entity.HasKey(e => e.IdSala).HasName("PK__Salas__A04F9B3B1B6E23F4");

            entity.HasIndex(e => e.NumeroSala, "UQ_Salas_NumeroSala").IsUnique();

            entity.Property(e => e.NumeroSala).HasMaxLength(10);

            entity.HasOne(d => d.IdFormatoNavigation).WithMany(p => p.Salas)
                .HasForeignKey(d => d.IdFormato)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Salas_Formatos");

            entity.HasOne(d => d.IdTipoSalaNavigation).WithMany(p => p.Salas)
                .HasForeignKey(d => d.IdTipoSala)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Salas_TiposSalas");
        });

        modelBuilder.Entity<StockDulcerium>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("StockDulceria");

            entity.Property(e => e.Categoria).HasMaxLength(50);
            entity.Property(e => e.Precio).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Producto).HasMaxLength(100);
            entity.Property(e => e.Tamano).HasMaxLength(50);
        });

        modelBuilder.Entity<TamanosProducto>(entity =>
        {
            entity.HasKey(e => e.IdTamanoProducto).HasName("PK__TamanosP__30D9F99303C0B31F");

            entity.HasIndex(e => e.Nombre, "UQ_TamanosProductos_Nombre").IsUnique();

            entity.Property(e => e.Nombre).HasMaxLength(50);
        });

        modelBuilder.Entity<Telefono>(entity =>
        {
            entity.HasKey(e => e.IdTelefono).HasName("PK__Telefono__9B8AC753573290C8");

            entity.HasIndex(e => e.Numero, "UQ_Telefonos_Numero").IsUnique();

            entity.Property(e => e.Numero).HasMaxLength(15);

            entity.HasOne(d => d.IdPersonaNavigation).WithMany(p => p.Telefonos)
                .HasForeignKey(d => d.IdPersona)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Telefonos_Personas");
        });

        modelBuilder.Entity<TiposButaca>(entity =>
        {
            entity.HasKey(e => e.IdTipoButaca).HasName("PK__TiposBut__57094DEDF6CA76D3");

            entity.HasIndex(e => e.Nombre, "UQ_TiposButacas_Nombre").IsUnique();

            entity.Property(e => e.Nombre).HasMaxLength(50);
            entity.Property(e => e.PrecioAdicional).HasColumnType("decimal(10, 2)");
        });

        modelBuilder.Entity<TiposEntrada>(entity =>
        {
            entity.HasKey(e => e.IdTipoEntrada).HasName("PK__TiposEnt__00A2A1DE6949CDD6");

            entity.HasIndex(e => e.Nombre, "UQ_TiposEntradas_Nombre").IsUnique();

            entity.Property(e => e.Nombre).HasMaxLength(50);
            entity.Property(e => e.PrecioBase).HasColumnType("decimal(10, 2)");
        });

        modelBuilder.Entity<TiposSala>(entity =>
        {
            entity.HasKey(e => e.IdTipoSala).HasName("PK__TiposSal__7FD2F3E1DA2296D3");

            entity.HasIndex(e => e.Nombre, "UQ_TiposSalas_Nombre").IsUnique();

            entity.Property(e => e.Nombre).HasMaxLength(50);
        });

        modelBuilder.Entity<TurnosEmpleado>(entity =>
        {
            entity.HasKey(e => e.IdTurno).HasName("PK__TurnosEm__C1ECF79A9B731006");

            entity.HasOne(d => d.IdEmpleadoNavigation).WithMany(p => p.TurnosEmpleados)
                .HasForeignKey(d => d.IdEmpleado)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TurnosEmpleados_Empleados");
        });

        modelBuilder.Entity<TurnosEmpleadosHoy>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("TurnosEmpleadosHoy");

            entity.Property(e => e.Empleado).HasMaxLength(101);
            entity.Property(e => e.Puesto).HasMaxLength(50);
        });

        modelBuilder.Entity<VentasPorFactura>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("VentasPorFactura");

            entity.Property(e => e.Cliente).HasMaxLength(115);
            entity.Property(e => e.Empleado).HasMaxLength(115);
            entity.Property(e => e.FechaVenta).HasColumnType("datetime");
            entity.Property(e => e.MetodoPago).HasMaxLength(50);
            entity.Property(e => e.MontoTotal).HasColumnType("decimal(10, 2)");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
