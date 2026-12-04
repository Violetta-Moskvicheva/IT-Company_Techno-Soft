using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace IT_Company_Techno_Soft;

public partial class ItCompanyDbContext : DbContext
{
    public ItCompanyDbContext()
    {
    }

    public ItCompanyDbContext(DbContextOptions<ItCompanyDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<JobTitle> JobTitles { get; set; }

    public virtual DbSet<Priority> Priorities { get; set; }

    public virtual DbSet<Project> Projects { get; set; }

    public virtual DbSet<ProjectAssignment> ProjectAssignments { get; set; }

    public virtual DbSet<RoleInProject> RoleInProjects { get; set; }

    public virtual DbSet<StatusesProject> StatusesProjects { get; set; }

    public virtual DbSet<StatusesTask> StatusesTasks { get; set; }

    public virtual DbSet<Task> Tasks { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=it_company_db;Username=postgres;Password=1111");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<JobTitle>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("job_title_pkey");

            entity.ToTable("job_titles");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("nextval('job_title_id_seq'::regclass)")
                .HasColumnName("id");
            entity.Property(e => e.JobTitleName).HasColumnName("job_title_name");
        });

        modelBuilder.Entity<Priority>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("priorities_pkey");

            entity.ToTable("priorities");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.PriorityName).HasColumnName("priority_name");
        });

        modelBuilder.Entity<Project>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("projects_pkey");

            entity.ToTable("projects");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.DateStart).HasColumnName("date_start");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.IdManagerProject).HasColumnName("id_manager_project");
            entity.Property(e => e.IdStatusProjectName).HasColumnName("id_status_project_name");
            entity.Property(e => e.Image).HasColumnName("image");
            entity.Property(e => e.NameProject).HasColumnName("name_project");

            entity.HasOne(d => d.IdManagerProjectNavigation).WithMany(p => p.Projects)
                .HasForeignKey(d => d.IdManagerProject)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("projects_id_manager_project_fkey");

            entity.HasOne(d => d.IdStatusProjectNameNavigation).WithMany(p => p.Projects)
                .HasForeignKey(d => d.IdStatusProjectName)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("projects_id_status_project_name_fkey");
        });

        modelBuilder.Entity<ProjectAssignment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("project_assignments_pkey");

            entity.ToTable("project_assignments");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.IdEmployee).HasColumnName("id_employee");
            entity.Property(e => e.IdProject).HasColumnName("id_project");
            entity.Property(e => e.IdRoleInProject).HasColumnName("id_role_in_project");

            entity.HasOne(d => d.IdEmployeeNavigation).WithMany(p => p.ProjectAssignments)
                .HasForeignKey(d => d.IdEmployee)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("project_assignments_id_employee_fkey");

            entity.HasOne(d => d.IdProjectNavigation).WithMany(p => p.ProjectAssignments)
                .HasForeignKey(d => d.IdProject)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("project_assignments_id_project_fkey");

            entity.HasOne(d => d.IdRoleInProjectNavigation).WithMany(p => p.ProjectAssignments)
                .HasForeignKey(d => d.IdRoleInProject)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("project_assignments_id_role_in_project_fkey");
        });

        modelBuilder.Entity<RoleInProject>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("role_in_project_pkey");

            entity.ToTable("role_in_projects");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("nextval('role_in_project_id_seq'::regclass)")
                .HasColumnName("id");
            entity.Property(e => e.RoleName).HasColumnName("role_name");
        });

        modelBuilder.Entity<StatusesProject>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("statuses_projects_pkey");

            entity.ToTable("statuses_projects");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.StatusProjectName).HasColumnName("status_project_name");
        });

        modelBuilder.Entity<StatusesTask>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("statuses_tasks_pkey");

            entity.ToTable("statuses_tasks");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.StatusTaskName).HasColumnName("status_task_name");
        });

        modelBuilder.Entity<Task>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("tasks_pkey");

            entity.ToTable("tasks");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.DateCreated).HasColumnName("date_created");
            entity.Property(e => e.DateExecute).HasColumnName("date_execute");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.IdExecuter).HasColumnName("id_executer");
            entity.Property(e => e.IdPriority).HasColumnName("id_priority");
            entity.Property(e => e.IdProject).HasColumnName("id_project");
            entity.Property(e => e.IdStatusTaskName).HasColumnName("id_status_task_name");
            entity.Property(e => e.NameTask).HasColumnName("name_task");

            entity.HasOne(d => d.IdExecuterNavigation).WithMany(p => p.Tasks)
                .HasForeignKey(d => d.IdExecuter)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("tasks_id_executer_fkey");

            entity.HasOne(d => d.IdPriorityNavigation).WithMany(p => p.Tasks)
                .HasForeignKey(d => d.IdPriority)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("tasks_id_priority_fkey");

            entity.HasOne(d => d.IdProjectNavigation).WithMany(p => p.Tasks)
                .HasForeignKey(d => d.IdProject)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("tasks_id_project_fkey");

            entity.HasOne(d => d.IdStatusTaskNameNavigation).WithMany(p => p.Tasks)
                .HasForeignKey(d => d.IdStatusTaskName)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("tasks_id_status_task_name_fkey");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("users_pkey");

            entity.ToTable("users");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Email).HasColumnName("email");
            entity.Property(e => e.FirstName).HasColumnName("first_name");
            entity.Property(e => e.IdJobTitle).HasColumnName("id_job_title");
            entity.Property(e => e.LastName).HasColumnName("last_name");
            entity.Property(e => e.MiddleName).HasColumnName("middle_name");

            entity.HasOne(d => d.IdJobTitleNavigation).WithMany(p => p.Users)
                .HasForeignKey(d => d.IdJobTitle)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("users_id_job_title_fkey");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
