using Microsoft.AspNetCore.Identity;

namespace NPaxAIChatAssistant.Api.EFModels
{
    public class Admin : IdentityUser<int>
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateTime CreateAt { get; set; }
    }
}
