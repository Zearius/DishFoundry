using System;
using System.Collections.Generic;
using System.Text;

namespace Dishfoundry.Domain.Models;

public class Recipe
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public required string Author { get; set; }
    public DateTime CreatedAt { get; set; }

    public List<RecipeIngredient> Ingredients { get; set; } = [];

    public List<RecipeInstruction> Instructions { get; set; } = [];

    public TimeSpan TotalTimeRequiredInMinutes { get; set; } // in minutes



}
