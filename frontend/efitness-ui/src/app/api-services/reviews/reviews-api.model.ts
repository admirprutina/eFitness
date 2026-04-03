export interface GetProductReviewDto {
  reviewId: number;
  userId: number;
  userName: string;
  productId: number;
  productName: string;
  rating: number;
  comment: string | null;
  createdAtUtc: string;
}

export interface GetAverageRatingDto {
  trainerId: number | null;
  productId: number | null;
  averageRating: number;
  totalReviews: number;
}
