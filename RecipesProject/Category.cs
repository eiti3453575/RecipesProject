using System;
using System.Collections.Generic;
using System.Text;

namespace RecipesProject
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";

        public List<Recipe> Recipes { get; set; } = new();
    }
}