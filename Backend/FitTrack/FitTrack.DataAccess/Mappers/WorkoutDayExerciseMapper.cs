using FitTrack.DataAccess.Models;
using FitTrack.Domain.Entities;

namespace FitTrack.DataAccess.Mappers
{
    public class WorkoutDayExerciseMapper : IEntityMapper<WorkoutDayExercise, WorkoutDayExercisesEM>
    {
        public WorkoutDayExercise ToDomain(WorkoutDayExercisesEM entityModel)
        {
            if (entityModel == null) return null;
            return new WorkoutDayExercise
            {
                Id = entityModel.Id,
                WorkoutDayId = entityModel.WorkoutDayId,
                ExerciseId = entityModel.ExerciseId,
                Sets = entityModel.Sets,
                SetOrder = entityModel.SetOrder,
                Reps = entityModel.Reps,
                Exercise = entityModel.Exercise != null ? new Exercise
                {
                    Id = entityModel.Exercise.Id,
                    Name = entityModel.Exercise.Name,
                    Description = entityModel.Exercise.Description,
                    TargetMuscleGroup = entityModel.Exercise.TargetMuscleGroup,
                    DifficultyLevel = entityModel.Exercise.DifficultyLevel,
                    ImageUrl = entityModel.Exercise.ImageUrl,
                    VideoUrl = entityModel.Exercise.VideoUrl
                } : null
            };
        }

        public WorkoutDayExercisesEM ToModel(WorkoutDayExercise domainEntity)
        {
            if (domainEntity == null) return null;
            return new WorkoutDayExercisesEM
            {
                Id = domainEntity.Id,
                WorkoutDayId = domainEntity.WorkoutDayId,
                ExerciseId = domainEntity.ExerciseId,
                Sets = domainEntity.Sets,
                SetOrder = domainEntity.SetOrder,
                Reps = domainEntity.Reps 
            };
        }
    }
}
