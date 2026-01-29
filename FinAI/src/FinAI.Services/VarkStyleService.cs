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
    public class VarkStyleService : IVarkStyleService
    {

        private readonly FinAIDbContext _context;
        private readonly ILogger<VarkStyleService> _logger;
        public VarkStyleService(FinAIDbContext context, ILogger<VarkStyleService> logger)
        {
            _context = context;
            _logger = logger;
        }
        public async Task<bool> CreateVARKStyleAsync(CreateVARKStyleViewModel model)
        {
            try
            {
                var exists = await _context.Varkstyles
                    .AnyAsync(v => v.StyleCode == model.StyleCode);

                if (exists)
                {
                    _logger.LogWarning("VARK style with code {StyleCode} already exists", model.StyleCode);
                    return false;
                }

                var varkStyle = new Varkstyle
                {
                    StyleCode = model.StyleCode.ToUpperInvariant(),
                    StyleName = model.StyleName,
                    Description = model.Description,
                    LearningTips = ConvertTextToJsonArray(model.LearningTipsText),
                    Weaknesses = ConvertTextToJsonArray(model.WeaknessesText),
                    Tools = ConvertTextToJsonArray(model.ToolsText),
                    Advice = ConvertTextToJsonArray(model.AdviceText),
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                _context.Varkstyles.Add(varkStyle);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Created VARK style: {StyleCode}", model.StyleCode);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating VARK style");
                return false;
            }
        }

        public async Task<bool> DeleteVARKStyleAsync(Guid id)
        {
            try
            {
                var varkStyle = await _context.Varkstyles
                    .FirstOrDefaultAsync(v => v.StyleId == id);

                if (varkStyle == null)
                {
                    _logger.LogWarning("VARK style not found: {StyleId}", id);
                    return false;
                }

                _context.Varkstyles.Remove(varkStyle);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Deleted VARK style: {StyleId}", id);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting VARK style: {StyleId}", id);
                return false;
            }
        }

        public async Task<List<VARKStyleViewModel>> GetAllVARKStylesAsync()
        {
            var varkStyles = await _context.Varkstyles
                .OrderBy(v => v.StyleCode)
                .Select(v => new VARKStyleViewModel
                {
                    StyleId = v.StyleId,
                    StyleCode = v.StyleCode,
                    StyleName = v.StyleName,
                    Description = v.Description,
                    LearningTips = v.LearningTips,
                    Weaknesses = v.Weaknesses,
                    Tools = v.Tools,
                    Advice = v.Advice,
                    CreatedAt = v.CreatedAt,
                    UpdatedAt = v.UpdatedAt
                })
                .ToListAsync();

            return varkStyles;
        }

        public async Task<VARKStyleViewModel?> GetVARKStyleByCodeAsync(string styleCode)
        {
            try
            {
                return await _context.Varkstyles
                    .Where(v => v.StyleCode == styleCode.ToUpperInvariant())
                    .Select(v => new VARKStyleViewModel
                    {
                        StyleId = v.StyleId,
                        StyleCode = v.StyleCode,
                        StyleName = v.StyleName,
                        Description = v.Description,
                        LearningTips = v.LearningTips,
                        Weaknesses = v.Weaknesses,
                        Tools = v.Tools,
                        Advice = v.Advice,
                        CreatedAt = v.CreatedAt,
                        UpdatedAt = v.UpdatedAt
                    })
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting VARK style by code: {StyleCode}", styleCode);
                return null;
            }
        }

        public async Task<VARKStyleViewModel?> GetVARKStyleByIdAsync(Guid id)
        {
            try
            {
                return await _context.Varkstyles
                    .Where(v => v.StyleId == id)
                    .Select(v => new VARKStyleViewModel
                    {
                        StyleId = v.StyleId,
                        StyleCode = v.StyleCode,
                        StyleName = v.StyleName,
                        Description = v.Description,
                        LearningTips = v.LearningTips,
                        Weaknesses = v.Weaknesses,
                        Tools = v.Tools,
                        Advice = v.Advice,
                        CreatedAt = v.CreatedAt,
                        UpdatedAt = v.UpdatedAt
                    })
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting VARK style by id: {Id}", id);
                return null;
            }
        }

        public async Task<VARKStyleManagementViewModel> GetVARKStylesAsync(
            int page,
            int pageSize,
            string? searchTerm = null)
        {
            try
            {
                var query = _context.Varkstyles.AsQueryable();

                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    query = query.Where(v =>
                        v.StyleCode.Contains(searchTerm) ||
                        v.StyleName.Contains(searchTerm));
                }

                var totalCount = await query.CountAsync();
                var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

                var varkStyles = await query
                    .OrderBy(v => v.StyleCode)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(v => new VARKStyleViewModel
                    {
                        StyleId = v.StyleId,
                        StyleCode = v.StyleCode,
                        StyleName = v.StyleName,
                        Description = v.Description,
                        LearningTips = v.LearningTips,
                        Weaknesses = v.Weaknesses,
                        Tools = v.Tools,
                        Advice = v.Advice,
                        CreatedAt = v.CreatedAt,
                        UpdatedAt = v.UpdatedAt
                    })
                    .ToListAsync();

                return new VARKStyleManagementViewModel
                {
                    VARKStyles = varkStyles,
                    CurrentPage = page,
                    TotalPages = totalPages,
                    PageSize = pageSize,
                    SearchTerm = searchTerm
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting VARK styles");
                throw;
            }
        }

        public async Task<bool> UpdateVARKStyleAsync(UpdateVARKStyleViewModel model)
        {
            try
            {
                var varkStyle = await _context.Varkstyles
                    .FirstOrDefaultAsync(v => v.StyleId == model.StyleId);

                if (varkStyle == null)
                {
                    _logger.LogWarning("VARK style not found: {StyleId}", model.StyleId);
                    return false;
                }

                var codeConflict = await _context.Varkstyles
                    .AnyAsync(v => v.StyleCode == model.StyleCode && v.StyleId != model.StyleId);

                if (codeConflict)
                {
                    _logger.LogWarning("VARK style code conflict: {StyleCode}", model.StyleCode);
                    return false;
                }

                varkStyle.StyleCode = model.StyleCode.ToUpperInvariant();
                varkStyle.StyleName = model.StyleName;
                varkStyle.Description = model.Description;
                varkStyle.LearningTips = ConvertTextToJsonArray(model.LearningTipsText);
                varkStyle.Weaknesses = ConvertTextToJsonArray(model.WeaknessesText);
                varkStyle.Tools = ConvertTextToJsonArray(model.ToolsText);
                varkStyle.Advice = ConvertTextToJsonArray(model.AdviceText);
                varkStyle.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                _logger.LogInformation("Updated VARK style: {StyleId}", model.StyleId);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating VARK style: {StyleId}", model.StyleId);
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
