using System;
using System.Collections.Generic;
using System.Text;

namespace Dishfoundry.Domain.Enums;

public enum IngredientPreparationType
{

    //Cutting / size
    Whole,
    Halved,
    Quartered,
    Chopped,
    Diced,
    FinelyDiced,
    Minced,
    Sliced,
    ThinlySliced,
    Julienned,
    Cubed,
        
   // Breaking down / texture
    Crushed,
    Grated,
    Shredded,
    Ground,
    Mashed,
    Pureed,
        
    // Ingredient condition
    Melted,
    Softened,
    RoomTemperature,
    Chilled,
    Frozen,

    // Basic preparation
    Peeled,
    Seeded,
    Pitted,
    Trimmed,
    Drained,
    Rinsed,
    Sifted,
}
