using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NPaxAIChatAssistant.Api.Dtos;
using NPaxAIChatAssistant.Api.TokensGenerator;

namespace NPaxAIChatAssistant.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GuestAuthController : ControllerBase
    {
        private readonly ITokenGenerator _tokenGen;

        public GuestAuthController(ITokenGenerator tokenGen)
        {
            _tokenGen = tokenGen;
        }

        /// <summary>
        /// Issues a guest JWT for anonymous users.
        /// If a valid guest-&lt;uuid&gt; is supplied, re-issues a token for the same identity (session recovery).
        /// Otherwise generates a new guest identity.
        /// No authentication required — public endpoint.
        /// </summary>
        [AllowAnonymous]
        [HttpPost("token")]
        public IActionResult GetGuestToken([FromBody] GuestTokenRequestDto body)
        {
            var guestId = IsValidGuestId(body.GuestId)
                ? body.GuestId!
                : $"guest-{Guid.NewGuid()}";

            var token = _tokenGen.GenerateToken(new GuestTokenRequestDto(guestId));

            if (token is null)
                return StatusCode(500, "Token generation failed.");

            return Ok(new { guestId, token });
        }

        private static bool IsValidGuestId(string? guestId)
        {
            if (string.IsNullOrEmpty(guestId)) return false;
            if (!guestId.StartsWith("guest-", StringComparison.Ordinal)) return false;
            return Guid.TryParse(guestId.AsSpan(6), out _);
        }
    }
}
