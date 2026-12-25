using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Labb4Skola.Models;

public partial class SkolaContext : DbContext
{
    public SkolaContext()
    {
    }

    public SkolaContext(DbContextOptions<SkolaContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Avdelningar> Avdelningars { get; set; }

    public virtual DbSet<Betyg> Betygs { get; set; }

    public virtual DbSet<ElevBetyg> ElevBetygs { get; set; }

    public virtual DbSet<Elever> Elevers { get; set; }

    public virtual DbSet<Klasser> Klassers { get; set; }

    public virtual DbSet<Kurser> Kursers { get; set; }

    public virtual DbSet<Kursregistreringar> Kursregistreringars { get; set; }

    public virtual DbSet<Personal> Personals { get; set; }

    public virtual DbSet<Status> Statuses { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=DESKTOP-C6P4B6I;Initial Catalog=SkolaLabb2;Integrated Security=True;Trust Server Certificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Avdelningar>(entity =>
        {
            entity.HasKey(e => e.AvdelningId).HasName("PK__Avdelnin__1766D8BB1024755C");

            entity.ToTable("Avdelningar");

            entity.Property(e => e.AvdelningId).ValueGeneratedNever();
            entity.Property(e => e.Avdelningsnamn).HasMaxLength(50);
        });

        modelBuilder.Entity<Betyg>(entity =>
        {
            entity.HasKey(e => e.BetygId).HasName("PK__Betyg__E90ED1A85E6B78B2");

            entity.ToTable("Betyg");

            entity.HasIndex(e => e.Betygsvarde, "UQ__Betyg__12D668EEF66E24E7").IsUnique();

            entity.Property(e => e.BetygId).ValueGeneratedNever();
            entity.Property(e => e.Betygsvarde).HasMaxLength(1);
        });

        modelBuilder.Entity<ElevBetyg>(entity =>
        {
            entity.HasKey(e => e.ElevBetygId).HasName("PK__ElevBety__9E766CE2113E8E05");

            entity.ToTable("ElevBetyg");

            entity.HasIndex(e => new { e.ElevId, e.KursId }, "UQ__ElevBety__E124F29F56661E6A").IsUnique();

            entity.Property(e => e.ElevBetygId).ValueGeneratedNever();

            entity.HasOne(d => d.Betyg).WithMany(p => p.ElevBetygs)
                .HasForeignKey(d => d.BetygId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ElevBetyg__Betyg__5BE2A6F2");

            entity.HasOne(d => d.Elev).WithMany(p => p.ElevBetygs)
                .HasForeignKey(d => d.ElevId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ElevBetyg__ElevI__59063A47");

            entity.HasOne(d => d.Kurs).WithMany(p => p.ElevBetygs)
                .HasForeignKey(d => d.KursId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ElevBetyg__KursI__59FA5E80");

            entity.HasOne(d => d.Larare).WithMany(p => p.ElevBetygs)
                .HasForeignKey(d => d.LarareId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ElevBetyg__Larar__5AEE82B9");
        });

        modelBuilder.Entity<Elever>(entity =>
        {
            entity.HasKey(e => e.ElevId).HasName("PK__Elever__4AE80D632A681058");

            entity.ToTable("Elever");

            entity.HasIndex(e => e.Personnummer, "UQ__Elever__245B03C181E5E1E7").IsUnique();

            entity.Property(e => e.ElevId).ValueGeneratedNever();
            entity.Property(e => e.Efternamn).HasMaxLength(50);
            entity.Property(e => e.Fornamn).HasMaxLength(50);
            entity.Property(e => e.Personnummer).HasMaxLength(13);

            entity.HasOne(d => d.Klass).WithMany(p => p.Elevers)
                .HasForeignKey(d => d.KlassId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Elever__KlassId__5070F446");
        });

        modelBuilder.Entity<Klasser>(entity =>
        {
            entity.HasKey(e => e.KlassId).HasName("PK__Klasser__CF47A62DD4584D98");

            entity.ToTable("Klasser");

            entity.Property(e => e.KlassId).ValueGeneratedNever();
            entity.Property(e => e.Klassnamn).HasMaxLength(50);

            entity.HasOne(d => d.AnsvarigLarare).WithMany(p => p.Klassers)
                .HasForeignKey(d => d.AnsvarigLarareId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Klasser__Ansvari__4CA06362");
        });

        modelBuilder.Entity<Kurser>(entity =>
        {
            entity.HasKey(e => e.KursId).HasName("PK__Kurser__BCCFFFDB272D4982");

            entity.ToTable("Kurser");

            entity.Property(e => e.KursId).ValueGeneratedNever();
            entity.Property(e => e.Kursnamn).HasMaxLength(50);

            entity.HasOne(d => d.KursstatusNavigation).WithMany(p => p.Kursers)
                .HasForeignKey(d => d.Kursstatus)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Kurser_Status");
        });

        modelBuilder.Entity<Kursregistreringar>(entity =>
        {
            entity.HasKey(e => e.KursregistreringarId).HasName("PK__Kursregi__061A1F3218E4CC74");

            entity.ToTable("Kursregistreringar");

            entity.Property(e => e.KursregistreringarId).ValueGeneratedNever();

            entity.HasOne(d => d.Elev).WithMany(p => p.Kursregistreringars)
                .HasForeignKey(d => d.ElevId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Kursregis__ElevI__6FE99F9F");

            entity.HasOne(d => d.Kurs).WithMany(p => p.Kursregistreringars)
                .HasForeignKey(d => d.KursId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Kursregis__KursI__70DDC3D8");

            entity.HasOne(d => d.RegistreringsstatusNavigation).WithMany(p => p.Kursregistreringars)
                .HasForeignKey(d => d.Registreringsstatus)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Kursregistreringar_Status");
        });

        modelBuilder.Entity<Personal>(entity =>
        {
            entity.HasKey(e => e.PersonalId).HasName("PK__Personal__283437F3731FC652");

            entity.ToTable("Personal");

            entity.Property(e => e.PersonalId).ValueGeneratedNever();
            entity.Property(e => e.Befattning).HasMaxLength(50);
            entity.Property(e => e.Efternamn).HasMaxLength(50);
            entity.Property(e => e.Fornamn).HasMaxLength(50);
            entity.Property(e => e.Månadslön).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.AvdelningNavigation).WithMany(p => p.Personals)
                .HasForeignKey(d => d.Avdelning)
                .HasConstraintName("FK__Personal__Avdeln__693CA210");
        });

        modelBuilder.Entity<Status>(entity =>
        {
            entity.HasKey(e => e.StatusId).HasName("PK__Status__C8EE20635DF24F98");

            entity.ToTable("Status");

            entity.Property(e => e.StatusId).ValueGeneratedNever();
            entity.Property(e => e.Statusnamn).HasMaxLength(20);
            entity.Property(e => e.Statustyp).HasMaxLength(50);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
