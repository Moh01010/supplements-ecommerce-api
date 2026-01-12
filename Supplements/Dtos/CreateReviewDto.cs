using System.ComponentModel.DataAnnotations;

namespace Supplements.Dtos
{
    public class CreateReviewDto
    {
        [Range(1, 5)]
        public int Rating { get; set; }

        public string Comment { get; set; }
    }
}
