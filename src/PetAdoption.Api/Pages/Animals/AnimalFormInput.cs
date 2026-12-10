using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using PetAdoption.Core.Animals;

namespace PetAdoption.Api.Pages.Animals;

/// <summary>
/// Form fields shared by the Create and Edit pages. Name, species and age
/// rules live in <see cref="AnimalService"/>; only "age must be a number"
/// is checked here because the service needs an int.
/// </summary>
public sealed class AnimalFormInput
{
    public string? Name { get; set; }

    public string? Species { get; set; }

    [Required(ErrorMessage = "Age is required.")]
    public int? AgeInYears { get; set; }

    public string? Description { get; set; }

    public static AnimalFormInput From(Animal animal) => new()
    {
        Name = animal.Name,
        Species = animal.Species,
        AgeInYears = animal.AgeInYears,
        Description = animal.Description
    };
}

public static class AnimalModelStateExtensions
{
    /// <summary>
    /// Copies each <see cref="AnimalValidationException"/> error onto the
    /// matching form field, e.g. "Name" becomes "Input.Name".
    /// </summary>
    public static void AddAnimalErrors(
        this ModelStateDictionary modelState,
        AnimalValidationException exception,
        string prefix)
    {
        foreach (var (field, message) in exception.Errors)
        {
            modelState.AddModelError($"{prefix}.{field}", message);
        }
    }
}
