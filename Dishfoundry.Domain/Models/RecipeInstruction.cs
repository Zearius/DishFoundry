using Dishfoundry.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Dishfoundry.Domain.Models;

public class RecipeInstruction
{
    public Guid Id { get; set; }
    public required string Description { get; set; }
    public int StepNumber { get; set; }

    public RecipeStepType StepType { get; set; }

    public TimeSpan Duration { get; set; } // Duration of the step
}
