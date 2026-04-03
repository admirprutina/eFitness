using EFitness.Application.Abstractions;
using EFitness.Application.Common.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace EFitness.Application.Modules.Communication.Reviews.Validators
{
    public sealed class ReviewValidationService(IAppDbContext ctx)
    {
        public async Task ValidateReviewCreationAsync(int userId, int trainerId, CancellationToken ct)
        {
            var user = await ctx.Users.FirstOrDefaultAsync(u => u.UserId == userId, ct);
            if (user == null)
            {
                throw new NotFoundException("User not found.");
            }

            if (!user.IsActive)
            {
                throw new ValidationException("User account is not active.");
            }

            var trainer = await ctx.Trainers.FirstOrDefaultAsync(t => t.TrainerId == trainerId, ct);
            if (trainer == null)
            {
                throw new NotFoundException("Trainer not found.");
            }

            if (user.UserId == trainer.UserId)
            {
                throw new ValidationException("Users cannot review themselves.");
            }

            var existingReview = await ctx.Reviews
                .FirstOrDefaultAsync(r => r.UserId == userId && r.TrainerId == trainerId, ct);

            if (existingReview != null)
            {
                throw new ConflictException("User has already reviewed this trainer.");
            }
        }

        public void ValidateRating(int rating)
        {
            if (rating < 1 || rating > 5)
            {
                throw new ValidationException("Rating must be between 1 and 5.");
            }
        }

        public void ValidateComment(string? comment)
        {
            if (!string.IsNullOrEmpty(comment))
            {
                if (comment.Length > 500)
                {
                    throw new ValidationException("Comment must not exceed 500 characters.");
                }

                if (comment.Length < 3)
                {
                    throw new ValidationException("Comment must be at least 3 characters long.");
                }

                // Check for spam-like content (multiple consecutive special characters)
                var consecutiveSpecialChars = 0;
                foreach (var c in comment)
                {
                    if (!char.IsLetterOrDigit(c) && !char.IsWhiteSpace(c))
                    {
                        consecutiveSpecialChars++;
                        if (consecutiveSpecialChars > 3)
                        {
                            throw new ValidationException("Comment contains too many special characters.");
                        }
                    }
                    else
                    {
                        consecutiveSpecialChars = 0;
                    }
                }
            }
        }
    }
}
