using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using NPaxAIChatAssistant.Api.EFModels;
using NPaxAIChatAssistant.Api.Enums;

namespace NPaxAIChatAssistant.Api.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<EFModels.Document> Documents { get; set; }
        public DbSet<EFModels.NpaxJobs> JobOpenings { get; set; }
        public DbSet<EFModels.QueryLog> QueryLogs { get; set; }
        public DbSet<EFModels.ServiceProvider> ServiceProviders { get; set; }
        public DbSet<EFModels.AccountProvider> AccountProviders { get; set; }
        public DbSet<EFModels.Key> Keys { get; set; }
        public DbSet<EFModels.EmbeddingLogs> EmbeddingLogs { get; set; }
        public DbSet<EFModels.DocumentTags> DocumentTags { get; set; }
        public DbSet<EFModels.ProviderModelPricingMaster> ProviderModelPricingMaster { get; set; }
        public DbSet<EFModels.FeatureFlag> FeatureFlags { get; set; }
        public DbSet<EFModels.AgentSystemPrompt> AgentSystemPrompts { get; set; }
        public DbSet<EFModels.Feedback> Feedbacks { get; set; }
        public DbSet<EFModels.ConversationHistory> ConversationHistories { get; set; }
        
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<EFModels.Document>( b =>
            {
                b.Property(b => b.DocumentId).ValueGeneratedOnAdd();    
                b.Property(d => d.FileName).IsUnicode(false);  // unicode set to false, to set the column into varchar insted of nvarchar
                b.Property(d => d.Data).HasColumnType("BYTEA");    
                b.Property(d => d.InterpretedContent).IsUnicode(false);
                b.Property( d => d.ProductName).IsUnicode(false);
                b.Property(d => d.DocumentType)
                        .HasConversion<string>()
                        .IsUnicode(false);
                b.HasIndex(b => b.FileName)
                    .IsUnique(true);
            });

            modelBuilder.Entity<EFModels.NpaxJobs>( b =>
            {
                b.HasQueryFilter(b => b.IsActive);
            });

            modelBuilder.Entity<EFModels.QueryLog>(b =>
            {
                b.Property(c => c.UserQuery).IsUnicode(false);
                b.Property(c => c.AIResponse).IsUnicode(false);
                b.Property(c => c.UserId).IsUnicode(false).IsRequired(false).HasMaxLength(256);
            });

            modelBuilder.Entity<EFModels.ServiceProvider>(provider =>
            {
                provider.Property(p => p.Name).IsRequired().IsUnicode(false);
                provider.HasIndex(p => p.Name).IsUnique();
            });

            modelBuilder.Entity<EFModels.AccountProvider>()
                .HasOne<EFModels.ServiceProvider>(acc => acc.Provider)
                .WithMany(provider => provider.AccountProviders)
                .HasForeignKey(acc => acc.ServiceProviderId);

            modelBuilder.Entity<EFModels.AccountProvider>(edit =>
            {
                edit.Property(prop => prop.ApiEndpoint).IsRequired(false);
                edit.Property(prop => prop.ApiVersion).IsRequired(false);
            });

            modelBuilder.Entity<EFModels.DocumentTags>(tag =>
            {
                tag.HasMany<EFModels.Document>()
                    .WithOne(prop => prop.DocumentTag)
                    .HasForeignKey(prop => prop.DocumentTagsId);
                tag.Property(prop => prop.TagName).IsUnicode(false);
                tag.HasIndex(prop => prop.TagName);

            });

            modelBuilder.Entity<EFModels.EmbeddingLogs>(prop =>
            {
                prop.Property(p => p.DocumentName).IsUnicode(false);
                prop.Property(p => p.EmbeddingModel).IsUnicode(false);
                prop.Property(p => p.LLMModel).IsUnicode(false);
                prop.Property(b => b.LLMProviderId).HasDefaultValue(1);
                prop.Property(b => b.EmbeddingProviderId).HasDefaultValue(1);
            });

            modelBuilder.Entity<EFModels.ProviderModelPricingMaster>(prop =>
            {
                prop.Property(p => p.ModelName).IsUnicode(false);
                prop.HasIndex(p => p.ModelName).IsUnique();
            });

            modelBuilder.Entity<AgentSystemPrompt>().Property(prop => prop.AgentType).HasConversion<string>();

            // query filters to get only active records
            modelBuilder.Entity<EFModels.ServiceProvider>().HasQueryFilter(filter => filter.IsActive);
            modelBuilder.Entity<EFModels.AccountProvider>().HasQueryFilter(filter => filter.IsActive);
            modelBuilder.Entity<EFModels.ProviderModelPricingMaster>().HasQueryFilter(filter => !filter.IsDeleted);

            modelBuilder.Entity<EFModels.Feedback>(b =>
            {
                b.Property(f => f.Comment).IsUnicode(false).IsRequired(false);
                b.HasOne(f => f.QueryLog)
                    .WithMany()
                    .HasForeignKey(f => f.QueryLogId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
