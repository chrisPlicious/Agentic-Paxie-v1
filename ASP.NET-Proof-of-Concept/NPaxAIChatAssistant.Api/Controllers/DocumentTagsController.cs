using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NPaxAIChatAssistant.Api.Data;
using NPaxAIChatAssistant.Api.Dtos;
using NPaxAIChatAssistant.Api.EFModels;
using NPaxAIChatAssistant.Api.Repositories.DocumentTagRepo;

namespace NPaxAIChatAssistant.Api.Controllers
{
    [ApiController]
    [Route("/api/[controller]")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class DocumentTagsController : ControllerBase
    {
        private IDocumentTagRepository _repository;
        public DocumentTagsController(IDocumentTagRepository repo)
        {
            _repository = repo;
        }


        [HttpGet]
        public async Task<IActionResult> GetDocumentTags(bool IsProductTag)
        {
            try
            {
                IEnumerable<DocumentTags> tags = (await _repository.GetAllAsync())
                            .Where(tag => tag.IsProductTag ==IsProductTag);

                return Ok(tags.Select(tag => new DocumentTagsResponse(tag.Id, tag.TagName)));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }

        [HttpPost]
        public async Task<IActionResult> CreateDocumentTag(DocumentCreateRequest dto)
        {
            try
            {
                DocumentTags entity = await _repository.AddAsync(new DocumentTags
                {
                    TagName = dto.TagName,
                    IsProductTag = dto.IsProductTag
                });
                return Ok(new { entity.Id, Message = "Successfully created document tag" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }
    }
}
