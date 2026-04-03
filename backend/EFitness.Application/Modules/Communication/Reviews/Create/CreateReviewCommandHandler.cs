using EFitness.Application.Abstractions;
using EFitness.Application.Common.Exceptions;
using EFitness.Application.Modules.Communication.Feedbacks.Services;
using EFitness.Application.Modules.Communication.Reviews.Validators;
using EFitness.Domain.Entities;
using MediatR;

namespace EFitness.Application.Modules.Communication.Reviews.Create
{
    public sealed class CreateReviewCommandHandler(
        IAppDbContext ctx,
        IFeedbackValidationService feedbackValidation) : IRequestHandler<CreateReviewCommand, CreateReviewCommandDto>
    {
        public async Task<CreateReviewCommandDto> Handle(CreateReviewCommand request, CancellationToken ct)
        {
            var validationService = new ReviewValidationService(ctx);

            // Validate review creation prerequisites
            await validationService.ValidateReviewCreationAsync(request.UserId, request.TrainerId, ct);

            // Validate rating
            validationService.ValidateRating(request.Rating);

            // Validate comment
            validationService.ValidateComment(request.Comment);

            // Validate feedback target (TrainerId only for reviews)
            feedbackValidation.ValidateFeedbackTarget(request.TrainerId, productId: null);

            // Create Feedback entity instead of Review
            var feedback = new FeedbackEntity
            {
                UserId = request.UserId,
                TrainerId = request.TrainerId,
                ProductId = null, // Reviews are for trainers only
                Rating = request.Rating,
                Comment = request.Comment ?? string.Empty,
                CreatedAt = DateTime.UtcNow
            };

            ctx.Feedbacks.Add(feedback);
            await ctx.SaveChangesAsync(ct);

            // Return DTO mapped from Feedback (ReviewId -> FeedbackId)
            return new CreateReviewCommandDto(
                feedback.FeedbackId, // Map FeedbackId to ReviewId
                feedback.UserId,
                feedback.TrainerId!.Value, // Safe because we validated it exists
                feedback.Rating,
                feedback.Comment,
                feedback.CreatedAt);
        }
    }
}
