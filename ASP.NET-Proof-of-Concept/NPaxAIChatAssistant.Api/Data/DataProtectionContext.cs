using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.DataProtection.EntityFrameworkCore;

namespace NPaxAIChatAssistant.Api.Data
{
    public class DataProtectionContext : DbContext
    {
        public DataProtectionContext(DbContextOptions<DataProtectionContext> options) : base(options)
        {

        }
    }
}
