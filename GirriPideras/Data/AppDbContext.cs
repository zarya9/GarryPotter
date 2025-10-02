using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace GirriPideras.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AchievCat> AchievCats { get; set; }

    public virtual DbSet<Achievment> Achievments { get; set; }

    public virtual DbSet<Faculty> Faculties { get; set; }

    public virtual DbSet<Login> Logins { get; set; }

    public virtual DbSet<MissionParticipant> MissionParticipants { get; set; }

    public virtual DbSet<MissionRole> MissionRoles { get; set; }

    public virtual DbSet<Rating> Ratings { get; set; }

    public virtual DbSet<RustyMission> RustyMissions { get; set; }

    public virtual DbSet<Spell> Spells { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserRole> UserRoles { get; set; }

    public virtual DbSet<VolandemortLoyality> VolandemortLoyalities { get; set; }

    public virtual DbSet<Wizard> Wizards { get; set; }

    public virtual DbSet<WizardAchievment> WizardAchievments { get; set; }

    public virtual DbSet<WizardSpell> WizardSpells { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=GarriPider;Trusted_Connection=True;Encrypt=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AchievCat>(entity =>
        {
            entity.HasKey(e => e.IdAc);

            entity.ToTable("AchievCat");

            entity.Property(e => e.IdAc).HasColumnName("Id_AC");
            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<Achievment>(entity =>
        {
            entity.HasKey(e => e.IdAchievment);

            entity.Property(e => e.IdAchievment).HasColumnName("Id_Achievment");
            entity.Property(e => e.Name).HasMaxLength(100);

            entity.HasOne(d => d.Category).WithMany(p => p.Achievments)
                .HasForeignKey(d => d.Categoryid)
                .HasConstraintName("FK_Achievments_AchievCat");
        });

        modelBuilder.Entity<Faculty>(entity =>
        {
            entity.HasKey(e => e.IdFaculty);

            entity.ToTable("Faculty");

            entity.Property(e => e.IdFaculty).HasColumnName("Id_Faculty");
            entity.Property(e => e.ColorCode)
                .HasMaxLength(7)
                .IsUnicode(false);
            entity.Property(e => e.EmblemUrl).HasMaxLength(250);
            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<Login>(entity =>
        {
            entity.HasKey(e => e.IdLogin);

            entity.ToTable("Login");

            entity.Property(e => e.IdLogin).HasColumnName("Id_Login");
            entity.Property(e => e.Login1)
                .HasMaxLength(50)
                .HasColumnName("Login");
            entity.Property(e => e.Password).HasMaxLength(50);
            entity.Property(e => e.UserId).HasColumnName("User_Id");

            entity.HasOne(d => d.User).WithMany(p => p.Logins)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_Login_User");
        });

        modelBuilder.Entity<MissionParticipant>(entity =>
        {
            entity.HasKey(e => e.IdMp);

            entity.Property(e => e.IdMp).HasColumnName("Id_MP");
            entity.Property(e => e.MissionId).HasColumnName("Mission_Id");
            entity.Property(e => e.MissionRoleId).HasColumnName("MissionRole_Id");
            entity.Property(e => e.WizardId).HasColumnName("Wizard_Id");

            entity.HasOne(d => d.Mission).WithMany(p => p.MissionParticipants)
                .HasForeignKey(d => d.MissionId)
                .HasConstraintName("FK_MissionParticipants_RustyMissions");

            entity.HasOne(d => d.MissionRole).WithMany(p => p.MissionParticipants)
                .HasForeignKey(d => d.MissionRoleId)
                .HasConstraintName("FK_MissionParticipants_MissionRoles");

            entity.HasOne(d => d.Wizard).WithMany(p => p.MissionParticipants)
                .HasForeignKey(d => d.WizardId)
                .HasConstraintName("FK_MissionParticipants_Wizard");
        });

        modelBuilder.Entity<MissionRole>(entity =>
        {
            entity.HasKey(e => e.IdMissionRole);

            entity.ToTable("MissionRoles");

            entity.Property(e => e.IdMissionRole).HasColumnName("Id_MissionRole");
            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<Rating>(entity =>
        {
            entity.HasKey(e => e.IdRating);

            entity.Property(e => e.IdRating).HasColumnName("Id_Rating");
            entity.Property(e => e.Rating1).HasColumnName("Rating");
            entity.Property(e => e.Reason).HasMaxLength(250);
            entity.Property(e => e.WizardId).HasColumnName("Wizard_Id");

            entity.HasOne(d => d.Wizard).WithMany(p => p.Ratings)
                .HasForeignKey(d => d.WizardId)
                .HasConstraintName("FK_Ratings_Wizard");
        });

        modelBuilder.Entity<RustyMission>(entity =>
        {
            entity.HasKey(e => e.IdMission);

            entity.Property(e => e.IdMission).HasColumnName("Id_Mission");
            entity.Property(e => e.EndLoc).HasMaxLength(50);
            entity.Property(e => e.StartLoc).HasMaxLength(50);
            entity.Property(e => e.Title).HasMaxLength(50);
        });

        modelBuilder.Entity<Spell>(entity =>
        {
            entity.HasKey(e => e.IdSpell);

            entity.ToTable("Spell");

            entity.Property(e => e.IdSpell).HasColumnName("Id_Spell");
            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.IdUser);

            entity.ToTable("User");

            entity.Property(e => e.IdUser).HasColumnName("Id_User");
            entity.Property(e => e.Username).HasMaxLength(50);

            entity.HasOne(d => d.Role).WithMany(p => p.Users)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_User_UserRole");
        });

        modelBuilder.Entity<UserRole>(entity =>
        {
            entity.HasKey(e => e.IdUserRole);

            entity.ToTable("UserRole");

            entity.Property(e => e.IdUserRole).HasColumnName("Id_UserRole");
            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<VolandemortLoyality>(entity =>
        {
            entity.HasKey(e => e.IdVl);

            entity.ToTable("VolandemortLoyality");

            entity.Property(e => e.IdVl).HasColumnName("Id_VL");
            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<Wizard>(entity =>
        {
            entity.HasKey(e => e.IdWizard);

            entity.ToTable("Wizard");

            entity.Property(e => e.IdWizard).HasColumnName("Id_Wizard");
            entity.Property(e => e.AvatarUrl).HasMaxLength(250);
            entity.Property(e => e.Fname)
                .HasMaxLength(50)
                .HasColumnName("FName");
            entity.Property(e => e.Name).HasMaxLength(50);
            entity.Property(e => e.NumberGroup)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.Vlid).HasColumnName("VLId");

            entity.HasOne(d => d.Faculty).WithMany(p => p.Wizards)
                .HasForeignKey(d => d.FacultyId)
                .HasConstraintName("FK_Wizard_Faculty");

            entity.HasOne(d => d.User).WithMany(p => p.Wizards)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_Wizard_User");

            entity.HasOne(d => d.Vl).WithMany(p => p.Wizards)
                .HasForeignKey(d => d.Vlid)
                .HasConstraintName("FK_Wizard_VolandemortLoyality");

            // Mentor self-reference (optional mentor)
            entity.HasOne<Wizard>(d => d.Mentor)
                .WithMany(p => p.Mentees)
                .HasForeignKey(d => d.MentorId)
                .HasConstraintName("FK_Wizard_Mentor");
        });

        modelBuilder.Entity<WizardAchievment>(entity =>
        {
            entity.HasKey(e => e.IdWa);

            entity.ToTable("Wizard_Achievment");

            entity.Property(e => e.IdWa).HasColumnName("Id_WA");
            entity.Property(e => e.AchievmentId).HasColumnName("Achievment_Id");
            entity.Property(e => e.ApprovedId).HasColumnName("Approved_Id");
            entity.Property(e => e.RustyMissionId).HasColumnName("RustyMission_Id");
            entity.Property(e => e.WizardId).HasColumnName("Wizard_Id");

            entity.HasOne(d => d.Achievment).WithMany(p => p.WizardAchievments)
                .HasForeignKey(d => d.AchievmentId)
                .HasConstraintName("FK_Wizard_Achievment_Achievments");

            entity.HasOne(d => d.ApprovedNavigation).WithMany(p => p.WizardAchievmentApprovedNavigations)
                .HasForeignKey(d => d.ApprovedId)
                .HasConstraintName("FK_Wizard_Achievment_Wizard1");

            entity.HasOne(d => d.RustyMission).WithMany(p => p.WizardAchievments)
                .HasForeignKey(d => d.RustyMissionId)
                .HasConstraintName("FK_Wizard_Achievment_RustyMissions");

            entity.HasOne(d => d.Wizard).WithMany(p => p.WizardAchievmentWizards)
                .HasForeignKey(d => d.WizardId)
                .HasConstraintName("FK_Wizard_Achievment_Wizard");
        });

        modelBuilder.Entity<WizardSpell>(entity =>
        {
            entity.HasKey(e => e.IdWs);

            entity.ToTable("Wizard_Spells");

            entity.Property(e => e.IdWs).HasColumnName("Id_WS");
            entity.Property(e => e.SpellId).HasColumnName("Spell_Id");
            entity.Property(e => e.WizardId).HasColumnName("Wizard_Id");

            entity.HasOne(d => d.Spell).WithMany(p => p.WizardSpells)
                .HasForeignKey(d => d.SpellId)
                .HasConstraintName("FK_Wizard_Spells_Spell");

            entity.HasOne(d => d.Wizard).WithMany(p => p.WizardSpells)
                .HasForeignKey(d => d.WizardId)
                .HasConstraintName("FK_Wizard_Spells_Wizard");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
