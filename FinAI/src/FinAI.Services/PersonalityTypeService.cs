using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using FinAI.Infrastructure.Data;
using FinAI.Infrastructure.Models;
using FinAI.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace FinAI.Services
{
    public class PersonalityTypeService : IPersonalityTypeService
    {
        public readonly FinAIDbContext _context;
        private readonly ILogger<PersonalityTypeService> _logger;
        public PersonalityTypeService(FinAIDbContext context, ILogger<PersonalityTypeService> logger)
        {
            _context = context;
            _logger = logger;
        }
        public async Task<bool> CreatePersonalityTypeAsync(CreatePersonalityTypeViewModel model)
        {
            try
            {
                var exists = await _context.PersonalityTypes
                    .AnyAsync(p => p.TypeCode == model.TypeCode);

                if (exists)
                {
                    _logger.LogWarning("Personality type with code {TypeCode} already exists", model.TypeCode);
                    return false;
                }

                var personalityType = new PersonalityType
                {
                    CategoryId = model.CategoryId,
                    TypeCode = model.TypeCode.ToUpperInvariant(), // INTJ, ESFP, etc.
                    TypeName = model.TypeName,
                    TypeNickname = model.TypeNickname,
                    Description = model.Description,
                    Strengths = ConvertTextToJsonArray(model.StrengthsText),
                    Weaknesses = ConvertTextToJsonArray(model.WeaknessesText),
                    CareerPaths = ConvertTextToJsonArray(model.CareerPathsText),
                    FamousPersons = ConvertTextToJsonArray(model.FamousPersonsText),
                    ColorCode = model.ColorCode,
                    ImageUrl = model.ImageUrl,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                _context.PersonalityTypes.Add(personalityType);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Created personality type: {TypeCode}", model.TypeCode);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating personality type");
                return false;
            }
        }

        public async Task<bool> DeletePersonalityTypeAsync(Guid id)
        {
            try
            {
                var personalityType = await _context.PersonalityTypes
                    .FirstOrDefaultAsync(p => p.TypeId == id);

                if (personalityType == null)
                {
                    _logger.LogWarning("Personality type not found: {TypeId}", id);
                    return false;
                }

                _context.PersonalityTypes.Remove(personalityType);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Deleted personality type: {TypeId}", id);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting personality type: {TypeId}", id);
                return false;
            }
        }

        public async Task<PersonalityTypeViewModel?> GetPersonalityTypeByIdAsync(Guid id)
        {
            try
            {
                return await _context.PersonalityTypes
                    .Include(p => p.Category)
                    .Where(p => p.TypeId == id)
                    .Select(p => new PersonalityTypeViewModel
                    {
                        TypeId = p.TypeId,
                        CategoryId = p.CategoryId,
                        CategoryName = p.Category.CategoryName,
                        TypeCode = p.TypeCode,
                        TypeName = p.TypeName,
                        TypeNickname = p.TypeNickname,
                        Description = p.Description,
                        Strengths = p.Strengths,
                        Weaknesses = p.Weaknesses,
                        CareerPaths = p.CareerPaths,
                        FamousPersons = p.FamousPersons,
                        ColorCode = p.ColorCode,
                        ImageUrl = p.ImageUrl,
                        CreatedAt = p.CreatedAt,
                        UpdatedAt = p.UpdatedAt
                    })
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting personality type by id: {Id}", id);
                return null;
            }
        }

        public async Task<PersonalityTypeManagementViewModel> GetPersonalityTypesAsync(
            int page,
            int pageSize,
            string? searchTerm = null,
            Guid? categoryFilter = null)
        {
            try
            {
                var query = _context.PersonalityTypes
                    .Include(p => p.Category)
                    .AsQueryable();

                // Apply filters
                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    query = query.Where(p =>
                        p.TypeCode.Contains(searchTerm) ||
                        p.TypeName.Contains(searchTerm) ||
                        (p.TypeNickname != null && p.TypeNickname.Contains(searchTerm)));
                }

                if (categoryFilter.HasValue)
                {
                    query = query.Where(p => p.CategoryId == categoryFilter.Value);
                }

                var totalCount = await query.CountAsync();
                var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

                var personalityTypes = await query
                    .OrderBy(p => p.TypeCode)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(p => new PersonalityTypeViewModel
                    {
                        TypeId = p.TypeId,
                        CategoryId = p.CategoryId,
                        CategoryName = p.Category.CategoryName,
                        TypeCode = p.TypeCode,
                        TypeName = p.TypeName,
                        TypeNickname = p.TypeNickname,
                        Description = p.Description,
                        Strengths = p.Strengths,
                        Weaknesses = p.Weaknesses,
                        CareerPaths = p.CareerPaths,
                        FamousPersons = p.FamousPersons,
                        ColorCode = p.ColorCode,
                        ImageUrl = p.ImageUrl,
                        CreatedAt = p.CreatedAt,
                        UpdatedAt = p.UpdatedAt
                    })
                    .ToListAsync();

                var categories = await _context.TestCategories
                    .Select(c => new TestCategoryViewModel
                    {
                        CategoryId = c.CategoryId,
                        CategoryName = c.CategoryName
                    })
                    .ToListAsync();

                return new PersonalityTypeManagementViewModel
                {
                    PersonalityTypes = personalityTypes,
                    CurrentPage = page,
                    TotalPages = totalPages,
                    PageSize = pageSize,
                    SearchTerm = searchTerm,
                    CategoryFilter = categoryFilter,
                    Categories = categories
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting personality types");
                throw;
            }
        }

        public async Task<bool> UpdatePersonalityTypeAsync(UpdatePersonalityTypeViewModel model)
        {
            try
            {
                var personalityType = await _context.PersonalityTypes
                    .FirstOrDefaultAsync(p => p.TypeId == model.TypeId);

                if (personalityType == null)
                {
                    _logger.LogWarning("Personality type not found: {TypeId}", model.TypeId);
                    return false;
                }

                // Check if new TypeCode conflicts with another record
                var codeConflict = await _context.PersonalityTypes
                    .AnyAsync(p => p.TypeCode == model.TypeCode && p.TypeId != model.TypeId);

                if (codeConflict)
                {
                    _logger.LogWarning("Personality type code conflict: {TypeCode}", model.TypeCode);
                    return false;
                }

                personalityType.CategoryId = model.CategoryId;
                personalityType.TypeCode = model.TypeCode.ToUpperInvariant();
                personalityType.TypeName = model.TypeName;
                personalityType.TypeNickname = model.TypeNickname;
                personalityType.Description = model.Description;
                personalityType.Strengths = ConvertTextToJsonArray(model.StrengthsText);
                personalityType.Weaknesses = ConvertTextToJsonArray(model.WeaknessesText);
                personalityType.CareerPaths = ConvertTextToJsonArray(model.CareerPathsText);
                personalityType.FamousPersons = ConvertTextToJsonArray(model.FamousPersonsText);
                personalityType.ColorCode = model.ColorCode;
                personalityType.ImageUrl = model.ImageUrl;
                personalityType.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                _logger.LogInformation("Updated personality type: {TypeId}", model.TypeId);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating personality type: {TypeId}", model.TypeId);
                return false;
            }
        }

        private string? ConvertTextToJsonArray(string? text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return null;

            var lines = text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(line => line.Trim())
                .Where(line => !string.IsNullOrEmpty(line))
                .ToList();

            return lines.Any() ? JsonSerializer.Serialize(lines) : null;
        }
    }
}
