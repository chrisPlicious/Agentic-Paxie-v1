using NPaxAIChatAssistant.Api.Data;
using NPaxAIChatAssistant.Api.Repositories.GenericRepo;

namespace NPaxAIChatAssistant.Api.Repositories.DocumentTagRepo
{
    public class DocumentTagRepository : GenericRepository<EFModels.DocumentTags>, IDocumentTagRepository
    {
        public DocumentTagRepository(AppDbContext context) : base(context)
        {
        }
    }
}
