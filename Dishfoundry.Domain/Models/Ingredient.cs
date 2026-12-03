using Dishfoundry.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Dishfoundry.Domain.Models;

public class Ingredient
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public required IngredientType Type { get; set; }
}