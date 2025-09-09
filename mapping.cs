using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

// Project Entity Model
public class Project
{
    public int Id { get; set; }
    public string Name { get; set; }
    [Column(TypeName = "money")]
    public decimal Cost { get; set; }
}

// Entity Configuration Class
public class ProjectConfiguration : IEntityTypeConfiguration<Project>
{
    public void Configure(EntityTypeBuilder<Project> builder)
    {
        // 1. Id PK with identity of (10,10)
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id)
            .UseIdentityColumn(10, 10); // Seed: 10, Increment: 10
        
        // 2. Name prop Map it to varchar(50), has default value of "OurProject", Required column
        builder.Property(p => p.Name)
            .HasColumnType("varchar(50)")
            .HasDefaultValue("OurProject")
            .IsRequired();
        
        // 3. Cost column make it Money datatype, make the Range between 500000 and 3500000
        builder.Property(p => p.Cost)
            .HasColumnType("money")
            .HasCheckConstraint("CK_Project_Cost_Range", "Cost >= 500000 AND Cost <= 3500000");
    }
}

// Alternative using Data Annotations (if preferred)
public class ProjectDataAnnotations
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }
    
    [Required]
    [StringLength(50)]
    [Column(TypeName = "varchar(50)")]
    public string Name { get; set; } = "OurProject";
    
    [Column(TypeName = "money")]
    [Range(500000, 3500000)]
    public decimal Cost { get; set; }
}

// DbContext Configuration
public class ApplicationDbContext : DbContext
{
    public DbSet<Project> Projects { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Apply the configuration
        modelBuilder.ApplyConfiguration(new ProjectConfiguration());
        
        base.OnModelCreating(modelBuilder);
    }
}