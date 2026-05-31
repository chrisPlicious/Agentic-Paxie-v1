using NPaxAIChatAssistant.Api.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NPaxAIChatAssistant.Api.EFModels
{
    public class ConversationHistory
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [Column("user_id")]
        public string UserId { get; set; } = string.Empty;

        [Required]
        [Column("session_id")]
        public string SessionId { get; set; } = Guid.NewGuid().ToString();

        [Column("session_title")]
        public string? SessionTitle { get; set; }

        [Required]
        [Column("user_message")]
        public string UserMessage { get; set; } = string.Empty;

        [Required]
        [Column("ai_response")]
        public string AiResponse { get; set; } = string.Empty;

        [Column("timestamp")]
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    }
}
