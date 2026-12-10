using FitnessTracker.Models;
using Microsoft.EntityFrameworkCore;

namespace FitnessTracker.Data
{
    /// <summary>
    /// Контекст Entity Framework для базы данных тренировок.
    /// </summary>
    public class FitnessContext : DbContext
    {
        /// <summary>
        /// Создает контекст с указанными параметрами.
        /// </summary>
        /// <param name="options">Параметры контекста.</param>
        public FitnessContext(DbContextOptions<FitnessContext> options)
            : base(options)
        {
        }

        /// <summary>
        /// Тренировочные программы.
        /// </summary>
        public DbSet<TrainingProgram> TrainingPrograms => Set<TrainingProgram>();

        /// <summary>
        /// Упражнения.
        /// </summary>
        public DbSet<Exercise> Exercises => Set<Exercise>();

        /// <summary>
        /// Выполненные активности.
        /// </summary>
        public DbSet<Activity> Activities => Set<Activity>();

        /// <inheritdoc />
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<TrainingProgram>(entity =>
            {
                // Оставляем диапазон идентификаторов для начальных данных PostgreSQL.
                if (Database.IsNpgsql())
                {
                    entity.Property(item => item.Id).HasIdentityOptions(startValue: 100);
                }

                entity.Property(program => program.Name)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(program => program.Type)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.HasData(
                    new TrainingProgram { Id = 1, Name = "Силовая тренировка", Type = "Силовая", IsActive = true },
                    new TrainingProgram { Id = 2, Name = "Бег", Type = "Кардио", IsActive = true },
                    new TrainingProgram { Id = 3, Name = "Йога", Type = "Растяжка", IsActive = false });
            });

            modelBuilder.Entity<Exercise>(entity =>
            {
                // Оставляем диапазон идентификаторов для начальных данных PostgreSQL.
                if (Database.IsNpgsql())
                {
                    entity.Property(item => item.Id).HasIdentityOptions(startValue: 100);
                }

                entity.Property(exercise => exercise.Name)
                    .IsRequired()
                    .HasMaxLength(100);

                // Связь 1:N: у программы много упражнений.
                entity.HasOne(exercise => exercise.TrainingProgram)
                    .WithMany(program => program.Exercises)
                    .HasForeignKey(exercise => exercise.TrainingProgramId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasData(
                    new Exercise { Id = 1, Name = "Приседания со штангой", TrainingProgramId = 1, IsActive = true },
                    new Exercise { Id = 2, Name = "Жим лежа", TrainingProgramId = 1, IsActive = true },
                    new Exercise { Id = 3, Name = "Утренняя пробежка", TrainingProgramId = 2, IsActive = true },
                    new Exercise { Id = 4, Name = "Вечерняя пробежка", TrainingProgramId = 2, IsActive = true },
                    new Exercise { Id = 5, Name = "Асаны для спины", TrainingProgramId = 3, IsActive = false });
            });

            modelBuilder.Entity<Activity>(entity =>
            {
                entity.Property(activity => activity.Notes)
                    .IsRequired()
                    .HasMaxLength(500);

                // Связь 1:N: у упражнения много активностей.
                entity.HasOne(activity => activity.Exercise)
                    .WithMany(exercise => exercise.Activities)
                    .HasForeignKey(activity => activity.ExerciseId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Индекс ускоряет выборку активностей по дате.
                entity.HasIndex(activity => activity.Date);
            });
        }
    }
}
