using GestionIT.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace GestionIT.Data;

public class DGDbContext : DbContext
{
    public DGDbContext(DbContextOptions<DGDbContext> options) : base(options)
    {
    }

    public DbSet<Persona> Personas => Set<Persona>();
    public DbSet<Ticket> Tickets => Set<Ticket>();
    public DbSet<MensajeTicket> Mensajes => Set<MensajeTicket>();
    public DbSet<AdjuntoTicket> Adjuntos => Set<AdjuntoTicket>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Persona>(entity =>
        {
            entity.ToTable("PERSONA");
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Id).HasColumnName("IdPersona");
            entity.Property(p => p.NombreCompleto)
                .HasColumnName("NombrePersona")
                .IsRequired()
                .HasMaxLength(200);
            entity.Property(p => p.Correo)
                .HasColumnName("Correo")
                .IsRequired()
                .HasMaxLength(100);
            entity.Property(p => p.Password)
                .HasColumnName("Password")
                .HasMaxLength(200);
            entity.Property(p => p.Rol)
                .HasColumnName("Rol")
                .HasConversion<string>()
                .HasMaxLength(100)
                .IsRequired();
            entity.Property(p => p.FechaCreacion)
                .HasColumnName("FechaCreacion")
                .HasColumnType("datetime");
            entity.Property(p => p.Estado)
                .HasColumnName("Estado");
        });

        modelBuilder.Entity<Ticket>(entity =>
        {
            entity.ToTable("TICKETS");
            entity.HasKey(t => t.Id);
            entity.Property(t => t.Id).HasColumnName("IdTicket");
            entity.Property(t => t.SolicitanteId).HasColumnName("IdPersona");
            entity.Property(t => t.SupervisorAsignadoId).HasColumnName("SupervisorAsignadoId");
            entity.Property(t => t.Titulo)
                .HasColumnName("Titulo")
                .IsRequired()
                .HasMaxLength(250);
            entity.Property(t => t.Descripcion)
                .HasColumnName("Descripcion")
                .IsRequired();
            entity.Property(t => t.Prioridad)
                .HasColumnName("Prioridad")
                .HasConversion<int>();
            entity.Property(t => t.EstadoAuditoria)
                .HasColumnName("EstadoAuditoria")
                .HasDefaultValue(1);
            entity.Property(t => t.EstadoAtencion)
                .HasColumnName("Estado")
                .HasConversion<int>();
            entity.Property(t => t.ComentarioEstado)
                .HasColumnName("ComentarioEstado")
                .HasMaxLength(500);
            entity.Property(t => t.FechaCreacion)
                .HasColumnName("FechaCreacion")
                .HasColumnType("datetime");
            entity.Property(t => t.UltimaActividad)
                .HasColumnName("FechaActualizacion")
                .HasColumnType("datetime");

            entity.HasOne(t => t.Solicitante)
                .WithMany(p => p.TicketsSolicitados)
                .HasForeignKey(t => t.SolicitanteId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(t => t.SupervisorAsignado)
                .WithMany(p => p.TicketsAsignados)
                .HasForeignKey(t => t.SupervisorAsignadoId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<MensajeTicket>(entity =>
        {
            entity.ToTable("MENSAJESTICKETS");
            entity.HasKey(m => m.Id);
            entity.Property(m => m.Id).HasColumnName("IdMensajeTicket");
            entity.Property(m => m.TicketId).HasColumnName("TicketId");
            entity.Property(m => m.AutorId).HasColumnName("PersonaId");
            entity.Property(m => m.Contenido)
                .HasColumnName("Mensaje")
                .IsRequired()
                .HasMaxLength(2000);
            entity.Property(m => m.FechaCreacion)
                .HasColumnName("FechaMensaje")
                .HasColumnType("datetime");

            entity.HasOne(m => m.Ticket)
                .WithMany(t => t.Mensajes)
                .HasForeignKey(m => m.TicketId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(m => m.Autor)
                .WithMany(p => p.Mensajes)
                .HasForeignKey(m => m.AutorId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<AdjuntoTicket>(entity =>
        {
            entity.ToTable("ADJUNTOTICKETS");
            entity.HasKey(a => a.Id);
            entity.Property(a => a.Id).HasColumnName("IdAdjuntosTickets");
            entity.Property(a => a.TicketId).HasColumnName("TicketId");
            entity.Property(a => a.NombreArchivo)
                .HasColumnName("NombreArchivo")
                .IsRequired()
                .HasMaxLength(300);
            entity.Property(a => a.UrlArchivo)
                .HasColumnName("RutaArchivo")
                .IsRequired()
                .HasMaxLength(500);
            entity.Property(a => a.FechaCreacion)
                .HasColumnName("Fecha")
                .HasColumnType("datetime");
            entity.Property(a => a.SubidoPorId)
                .HasColumnName("PersonaId");

            entity.HasOne(a => a.Ticket)
                .WithMany(t => t.Adjuntos)
                .HasForeignKey(a => a.TicketId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(a => a.SubidoPor)
                .WithMany()
                .HasForeignKey(a => a.SubidoPorId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        base.OnModelCreating(modelBuilder);
    }
}
