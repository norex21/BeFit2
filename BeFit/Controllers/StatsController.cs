using BeFit.Data;
using BeFit.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace BeFit.Controllers
{
    [Authorize]
    public class StatsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StatsController(ApplicationDbContext context)
        {
            _context = context;
        }
        private string GetCurrentUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier);
        }
        public async Task<IActionResult> Index()
        {
            var userId = GetCurrentUserId();
            var dateThreshold = DateTime.Now.AddDays(-28);

            var stats = await _context.ExerciseTypes
                .Select(type => new ExerciseStatsViewModel
                {
                    ExerciseName = type.Name,

                    TimesPerformed = type.ExerciseEntries
                        .Count(e => e.UserId == userId && e.TrainingSession.StartDateTime >= dateThreshold),

                    TotalReps = type.ExerciseEntries
                        .Where(e => e.UserId == userId && e.TrainingSession.StartDateTime >= dateThreshold) 
                        .Sum(e => e.Series * e.Reps),

                    MaxWeight = type.ExerciseEntries
                        .Where(e => e.UserId == userId && e.TrainingSession.StartDateTime >= dateThreshold)
                        .Max(e => (double?)e.Weight) ?? 0,

                    AvgWeight = type.ExerciseEntries
                        .Where(e => e.UserId == userId && e.TrainingSession.StartDateTime >= dateThreshold)
                        .Average(e => (double?)e.Weight) ?? 0
                })
                .ToListAsync();

            return View(stats);
        }
    }
}