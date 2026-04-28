using System.Threading.Tasks;
using ApplicationCore.Contracts.Services;
using ApplicationCore.Entities;
using Microsoft.AspNetCore.Mvc;

namespace eShopReviews.Controllers
{
    public class ReviewsController : Controller
    {
        private readonly IReviewService _reviewService;

        public ReviewsController(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        // For demo, we’ll use a fixed ProductId = 1
        private const int DemoProductId = 1;

        public async Task<IActionResult> Index()
        {
            var reviews = await _reviewService.GetReviewsForProductAsync(DemoProductId);
            ViewBag.ProductId = DemoProductId;
            return View(reviews);
        }

        [HttpGet]
        public IActionResult Create(int productId)
        {
            var review = new Review
            {
                ProductId = productId
            };
            return View(review);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Review review)
        {
            if (!ModelState.IsValid)
            {
                return View(review);
            }

            await _reviewService.AddReviewAsync(review);
            return RedirectToAction(nameof(Index), new { productId = review.ProductId });
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var review = await _reviewService.GetReviewAsync(id);
            if (review == null)
            {
                return NotFound();
            }
            return View(review);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Review review)
        {
            if (id != review.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View(review);
            }

            await _reviewService.UpdateReviewAsync(review);
            return RedirectToAction(nameof(Index), new { productId = review.ProductId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, int productId)
        {
            await _reviewService.DeleteReviewAsync(id);
            return RedirectToAction(nameof(Index), new { productId });
        }
    }
}
