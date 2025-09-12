using System.ComponentModel.DataAnnotations;

namespace EventBoardTestBackend.DTO
{
    public class TokenResponseModel
    {
        [Required]
        [MinLength(1)]
        public string Token { get; set; }
    }
}
