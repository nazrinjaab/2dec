using System.ComponentModel.DataAnnotations;

namespace Proniatrue.ViewModels
{
    public class UpdateSlideVM
    {
        [MaxLength(50, ErrorMessage = "value cant be more than 50!")]
        public string Title { get; set; }
        public string SubTitle { get; set; }
        public string Description { get; set; }
        public string Image { get; set; }
        public int Order { get; set; }
        public IFormFile? Photo { get; set; }
    }
}
