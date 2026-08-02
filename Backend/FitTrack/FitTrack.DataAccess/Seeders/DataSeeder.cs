using FitTrack.DataAccess.Models;
using FitTrack.Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FitTrack.DataAccess.Seeders
{
    public class DataSeeder
    {
        private readonly UserManager<UserEM> _userManager;
        private readonly FitTrackDbContext _context;
        private readonly ILogger<DataSeeder> _logger;

        public DataSeeder(
            UserManager<UserEM> userManager,
            FitTrackDbContext context,
            ILogger<DataSeeder> logger)
        {
            _userManager = userManager;
            _context = context;
            _logger = logger;
        }

        public async Task SeedAsync()
        {
            try
            {
                // Ensure the database is created and migrations are applied
                if ((await _context.Database.GetPendingMigrationsAsync()).Any())
                {
                    _logger.LogInformation("Applying pending migrations...");
                    await _context.Database.MigrateAsync();
                }

                // 1. Seed Admin User
                var adminEmail = "admin@fittrack.com";
                var adminUser = await _userManager.FindByEmailAsync(adminEmail);

                if (adminUser == null)
                {
                    _logger.LogInformation("Seeding Admin user...");
                    adminUser = new UserEM
                    {
                        UserName = adminEmail,
                        Email = adminEmail,
                        FullName = "System Admin",
                        EmailConfirmed = true,
                        BirthDay = new DateTime(1990, 1, 1),
                        Gender = Gender.Male,
                        WeightKg = 80f,
                        FitnessLevel = FitnessLevel.Intermediate
                    };

                    var result = await _userManager.CreateAsync(adminUser, "Admin123.");
                    if (!result.Succeeded)
                    {
                        var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                        _logger.LogError("Failed to create admin user: {Errors}", errors);
                        return; // Stop seeding if admin fails
                    }
                }

                // 2. Seed Default Exercises
                _logger.LogInformation("Checking and seeding default exercises...");

                var defaultExercises = new List<ExerciseEM>
                {
                    new ExerciseEM { Name = "Bench Press", Description = "A classic upper-body strength exercise that targets the chest, shoulders, and triceps.", TargetMuscleGroup = MuscleGroup.Chest, AuthorId = adminUser.Id, IsPublic = true },
                    new ExerciseEM { Name = "Squat", Description = "A compound full-body exercise that trains primarily the muscles of the thighs, hips, and buttocks.", TargetMuscleGroup = MuscleGroup.Legs, AuthorId = adminUser.Id, IsPublic = true },
                    new ExerciseEM { Name = "Deadlift", Description = "A weight training exercise in which a loaded barbell or bar is lifted off the ground to the level of the hips, torso perpendicular to the floor.", TargetMuscleGroup = MuscleGroup.Back, AuthorId = adminUser.Id, IsPublic = true },
                    new ExerciseEM { Name = "Pull-up", Description = "An upper-body strength exercise. The pull-up is a closed-chain movement where the body is suspended by the hands and pulls up.", TargetMuscleGroup = MuscleGroup.Back, AuthorId = adminUser.Id, IsPublic = true },
                    new ExerciseEM { Name = "Overhead Press", Description = "A weight training exercise with many variations, typically performed while standing, in which a weight is pressed straight upwards from racking position.", TargetMuscleGroup = MuscleGroup.Shoulders, AuthorId = adminUser.Id, IsPublic = true },
                    new ExerciseEM { Name = "Barbell Row", Description = "A weight training exercise that targets a variety of back muscles.", TargetMuscleGroup = MuscleGroup.Back, AuthorId = adminUser.Id, IsPublic = true },
                    new ExerciseEM { Name = "Bicep Curl", Description = "Any of a number of weight training exercises that target the biceps brachii muscle.", TargetMuscleGroup = MuscleGroup.Arms, AuthorId = adminUser.Id, IsPublic = true },
                    new ExerciseEM { Name = "Tricep Extension", Description = "An isolation exercise that targets the triceps muscles.", TargetMuscleGroup = MuscleGroup.Arms, AuthorId = adminUser.Id, IsPublic = true },
                    new ExerciseEM { Name = "Lunges", Description = "A single-leg bodyweight exercise that works your hips, glutes, quads, hamstrings, and core.", TargetMuscleGroup = MuscleGroup.Legs, AuthorId = adminUser.Id, IsPublic = true },
                    new ExerciseEM { Name = "Plank", Description = "An isometric core strength exercise that involves maintaining a position similar to a push-up for the maximum possible time.", TargetMuscleGroup = MuscleGroup.Core, AuthorId = adminUser.Id, IsPublic = true },
                    new ExerciseEM { Name = "Leg Press", Description = "A compound weight training exercise in which the individual pushes a weight or resistance away from them using their legs.", TargetMuscleGroup = MuscleGroup.Legs, AuthorId = adminUser.Id, IsPublic = true },
                    new ExerciseEM { Name = "Calf Raises", Description = "A method of exercising the gastrocnemius, tibialis posterior, peroneals and soleus muscles of the lower leg.", TargetMuscleGroup = MuscleGroup.Legs, AuthorId = adminUser.Id, IsPublic = true },
                    new ExerciseEM { Name = "Lat Pulldown", Description = "A strength training exercise designed to develop the latissimus dorsi muscle.", TargetMuscleGroup = MuscleGroup.Back, AuthorId = adminUser.Id, IsPublic = true },
                    new ExerciseEM { Name = "Dumbbell Flyes", Description = "A strength training exercise for the chest that involves a sweeping, hugging motion.", TargetMuscleGroup = MuscleGroup.Chest, AuthorId = adminUser.Id, IsPublic = true },
                    new ExerciseEM { Name = "Lateral Raises", Description = "An isolation exercise that targets the shoulder muscles, specifically the lateral deltoids.", TargetMuscleGroup = MuscleGroup.Shoulders, AuthorId = adminUser.Id, IsPublic = true },
                    new ExerciseEM { Name = "Hammer Curls", Description = "A variation of the bicep curl that targets the brachialis and brachioradialis in addition to the biceps.", TargetMuscleGroup = MuscleGroup.Arms, AuthorId = adminUser.Id, IsPublic = true },
                    new ExerciseEM { Name = "Skull Crushers", Description = "An isolation exercise that targets the triceps, typically performed lying down on a bench with an EZ bar.", TargetMuscleGroup = MuscleGroup.Arms, AuthorId = adminUser.Id, IsPublic = true },
                    new ExerciseEM { Name = "Russian Twists", Description = "A core exercise performed while sitting on the floor with knees bent and leaning back, twisting the torso from side to side.", TargetMuscleGroup = MuscleGroup.Core, AuthorId = adminUser.Id, IsPublic = true },
                    new ExerciseEM { Name = "Bicycle Crunches", Description = "A core exercise that mimics the motion of pedaling a bicycle while crunching the torso.", TargetMuscleGroup = MuscleGroup.Core, AuthorId = adminUser.Id, IsPublic = true },
                    new ExerciseEM { Name = "Glute Bridges", Description = "A lower body exercise that strengthens the glutes and hamstrings, performed by lying on the back and lifting the hips.", TargetMuscleGroup = MuscleGroup.Legs, AuthorId = adminUser.Id, IsPublic = true }
                };

                var existingExercises = await _context.Set<ExerciseEM>().Where(e => e.AuthorId == adminUser.Id).Select(e => e.Name).ToListAsync();
                var exercisesToAdd = defaultExercises.Where(e => !existingExercises.Contains(e.Name)).ToList();

                if (exercisesToAdd.Any())
                {
                    await _context.Set<ExerciseEM>().AddRangeAsync(exercisesToAdd);
                    await _context.SaveChangesAsync();
                    _logger.LogInformation("Successfully seeded {Count} new default exercises.", exercisesToAdd.Count);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while seeding the database.");
            }
        }
    }
}
