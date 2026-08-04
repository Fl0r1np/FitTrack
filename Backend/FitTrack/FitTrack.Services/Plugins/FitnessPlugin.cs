using FitTrack.DataAccess.Repositories.Interfaces;
using Microsoft.SemanticKernel;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;

namespace FitTrack.Services.Plugins
{
    public class FitnessPlugin
    {
        private readonly IWorkoutPlanRepository _workoutPlanRepository;
        private readonly IExerciseRepository _exerciseRepository;

        public FitnessPlugin(IWorkoutPlanRepository workoutPlanRepository, IExerciseRepository exerciseRepository)
        {
            _workoutPlanRepository = workoutPlanRepository;
            _exerciseRepository = exerciseRepository;
        }

        [KernelFunction("get_user_exercises")]
        [Description("Gets the exercises for a specific day in a workout plan")]
        public async Task<string> GetUserExercisesAsync(
            [Description("The ID of the workout plan")] int planId, 
            [Description("The day of the week (0=Sunday, 1=Monday, etc.)")] int dayOfWeek)
        {
            var plan = await _workoutPlanRepository.GetWorkoutPlanByIdAsync(planId);
            if (plan == null) return "Plan not found.";

            var day = plan.WorkoutDays.FirstOrDefault(d => d.DayOfWeek == dayOfWeek);
            if (day == null) return "No workout scheduled for this day.";

            if (day.WorkoutExercises == null || !day.WorkoutExercises.Any())
                return "No exercises found for this day.";

            var exercises = day.WorkoutExercises.Select(e => $"- {e.Exercise?.Name}: {e.Sets} sets of {e.Reps} reps.");
            return string.Join("\n", exercises);
        }
        
        [KernelFunction("search_global_exercises")]
        [Description("Searches available exercises")]
        public async Task<string> SearchGlobalExercisesAsync([Description("Filter text for exercise name")] string filter)
        {
            var exercises = await _exerciseRepository.GetAvailableExercisesAsync();
            if (!string.IsNullOrEmpty(filter))
            {
                exercises = exercises.Where(e => e.Name.Contains(filter, StringComparison.OrdinalIgnoreCase)).ToList();
            }
            
            if (!exercises.Any()) return "No exercises found matching the criteria.";
            
            return string.Join("\n", exercises.Take(10).Select(e => $"- {e.Name} (Target Muscle: {e.TargetMuscleGroup})"));
        }
    }
}
