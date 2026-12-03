using Dishfoundry.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Dishfoundry.Domain.Models;

public class RecipeIngredient
{
    public Guid Id { get; set; }
    public required Ingredient Ingredient { get; set; } 

    public double Quantity { get; set; }
    public MeasurementUnit Measurement { get; set; } // e.g., grams, liters, cups, etc.


    public IngredientQuantityType QuantityType { get; set; } // e.g., measured, to taste, etc.they

    public IngredientPreparationType PreparationType { get; set; } // e.g., chopped, minced, etc.
}
