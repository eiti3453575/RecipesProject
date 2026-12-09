using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.EntityFrameworkCore;

namespace RecipesProject;

public class RecipesContext : DbContext
{
    public DbSet<Category> Categories { get; set; }
    public DbSet<Recipe> Recipes { get; set; }
    public DbSet<Ingredient> Ingredients { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(
            @"Server=(localdb)\MSSQLLocalDB;Database=RecipesDb;Trusted_Connection=True;");
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Ingredient>()
            .Property(i => i.Name)
            .HasMaxLength(50);

        modelBuilder.Entity<Category>().HasData(
    new Category { Id = 100, Name = "Soups" },
    new Category { Id = 101, Name = "Salads" });

        modelBuilder.Entity<Recipe>().HasData(
            new Recipe { Id = 100, Name = "Tomato soup", Instructions = "Cook", PrepTimeMinutes = 40, CategoryId = 100 },
            new Recipe { Id = 101, Name = "Greek salad", Instructions = "Chop", PrepTimeMinutes = 10, CategoryId = 101 });

        modelBuilder.Entity<Ingredient>().HasData(
            new Ingredient { Id = 100, Name = "Tomato", Amount = "4 units", RecipeId = 100 },
            new Ingredient { Id = 101, Name = "Cucumber", Amount = "2 units", RecipeId = 101 });
    }
}