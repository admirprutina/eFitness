using EFitness.Application.Common.Exceptions;
using EFitness.Domain.Entities;

namespace EFitness.Application.Modules.Communication.Feedbacks.Services
{
    public interface IFeedbackValidationService
    {
        void ValidateFeedbackTarget(int? trainerId, int? productId);
        void ValidateFeedbackEntity(FeedbackEntity feedback);
    }

    public class FeedbackValidationService : IFeedbackValidationService
    {
        /// <summary>
        /// Validates that exactly one target (Trainer OR Product) is specified
        /// </summary>
        public void ValidateFeedbackTarget(int? trainerId, int? productId)
        {
            var targetCount = (trainerId.HasValue ? 1 : 0) + (productId.HasValue ? 1 : 0);

            if (targetCount == 0)
            {
                throw new BusinessRuleException(
                    "FEEDBACK_NO_TARGET",
                    "Feedback must have a target. Please specify either TrainerId or ProductId.");
            }

            if (targetCount > 1)
            {
                throw new BusinessRuleException(
                    "FEEDBACK_MULTIPLE_TARGETS",
                    "Feedback can only have one target. Specify either TrainerId or ProductId, not both.");
            }
        }

        /// <summary>
        /// Validates that the feedback entity has exactly one valid target
        /// </summary>
        public void ValidateFeedbackEntity(FeedbackEntity feedback)
        {
            if (!feedback.HasValidTarget())
            {
                throw new BusinessRuleException(
                    "FEEDBACK_INVALID_TARGET",
                    "Feedback must have exactly one target (Trainer or Product).");
            }
        }
    }
}
