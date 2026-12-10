using System;
using BrincaSpace.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

#nullable disable

namespace BrincaSpace.Migrations;

[DbContext(typeof(DatabaseContext))]
partial class DatabaseContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
    {
#pragma warning disable 612, 618
        modelBuilder
            .HasAnnotation("ProductVersion", "10.0.12")
            .HasAnnotation("Relational:MaxIdentifierLength", 64);

        MySqlModelBuilderExtensions.AutoIncrementColumns(modelBuilder);

        modelBuilder.Entity("BrincaSpace.Models.Brinquedo", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
            MySqlPropertyBuilderExtensions.UseMySqlIdentityColumn(b.Property<int>("Id"));
            b.Property<int>("Avaliacao").HasColumnType("int");
            b.Property<string>("Marca").IsRequired().HasMaxLength(120).HasColumnType("varchar(120)");
            b.Property<string>("Imagem").HasMaxLength(255).HasColumnType("varchar(255)");
            b.Property<string>("Descricao").HasMaxLength(2000).HasColumnType("varchar(2000)");
            b.Property<DateTime>("DataCadastroBrinquedo").HasColumnType("datetime(6)");
            b.Property<string>("Categoria").IsRequired().HasMaxLength(80).HasColumnType("varchar(80)");
            b.Property<string>("Nome").IsRequired().HasMaxLength(150).HasColumnType("varchar(150)");
            b.Property<int>("UsuarioId").HasColumnType("int");
            b.HasKey("Id");
            b.HasIndex("UsuarioId");
            b.ToTable("Brinquedos");
        });

        modelBuilder.Entity("BrincaSpace.Models.Usuario", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
            MySqlPropertyBuilderExtensions.UseMySqlIdentityColumn(b.Property<int>("Id"));
            b.Property<DateTime>("DataCadastro").HasColumnType("datetime(6)");
            b.Property<string>("Email").IsRequired().HasColumnType("longtext");
            b.Property<int>("NivelPermissao").HasColumnType("int");
            b.Property<string>("Nome").IsRequired().HasColumnType("longtext");
            b.Property<string>("Senha").IsRequired().HasColumnType("longtext");
            b.HasKey("Id");
            b.ToTable("Usuarios");
        });

        modelBuilder.Entity("BrincaSpace.Models.Brinquedo", b =>
        {
            b.HasOne("BrincaSpace.Models.Usuario", "Usuario")
                .WithMany("Brinquedos")
                .HasForeignKey("UsuarioId")
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();
            b.Navigation("Usuario");
        });

        modelBuilder.Entity("BrincaSpace.Models.Usuario", b =>
        {
            b.Navigation("Brinquedos");
        });
#pragma warning restore 612, 618
    }
}
