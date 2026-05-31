using Microsoft.EntityFrameworkCore;
using NPaxAIChatAssistant.Api.Data;
using NPaxAIChatAssistant.Api.EFModels;
using System.ComponentModel;

namespace NPaxAIChatAssistant.Api.DataSeeder
{
    public static class DataSeeding
    {
        public static void EnsurePopulated(this WebApplication app)
        {
            using (var scope = app.Services.CreateScope())
            {
                IServiceProvider? services = scope.ServiceProvider;
                AppDbContext context = services.GetRequiredService<AppDbContext>();
                NpaxIdentityContext identity = services.GetRequiredService<NpaxIdentityContext>();
                try
                {
                    if (context.Database.GetPendingMigrations().Any())
                    {
                        context.Database.Migrate();
                    }

                    context.Database.EnsureCreated();
                    if (!context.ServiceProviders.Any())
                    {
                        // default service providers, these are seeded to ensure that providers are present
                        context.ServiceProviders.AddRange(
                            [new EFModels.ServiceProvider{Name="AzureAIFoundry", IsActive = true},
                            new NPaxAIChatAssistant.Api.EFModels.ServiceProvider { Name = "OpenAI", IsActive = true },
                            new NPaxAIChatAssistant.Api.EFModels.ServiceProvider { Name = "Gemini", IsActive = true },
                            new NPaxAIChatAssistant.Api.EFModels.ServiceProvider { Name = "Mistral", IsActive = true },
                            new NPaxAIChatAssistant.Api.EFModels.ServiceProvider { Name = "Anthropic", IsActive = true }]
                        );
                        context.SaveChanges();
                    }

                    if (!context.DocumentTags.Any())
                    {
                        context.DocumentTags.AddRange([
                            new EFModels.DocumentTags {TagName="Company_Profile", IsProductTag = false},
                            new EFModels.DocumentTags {TagName="Product_Service_Profile", IsProductTag = false},
                            new EFModels.DocumentTags {TagName="Company_Management", IsProductTag = false},
                            new EFModels.DocumentTags {TagName="Policy_Profile", IsProductTag = false},
                            new EFModels.DocumentTags {TagName="MCFrameGA", IsProductTag = true},
                            new EFModels.DocumentTags {TagName="MCFrame7", IsProductTag = true},
                            new EFModels.DocumentTags {TagName="MotionBoard", IsProductTag = true},
                            new EFModels.DocumentTags {TagName="Dr. Sum", IsProductTag = true},
                        ]);
                        context.SaveChanges();
                    }

                    if (!context.AgentSystemPrompts.Any())
                    {
                        context.AgentSystemPrompts.AddRange([
                            new EFModels.AgentSystemPrompt { SystemPrompt = "", AgentType = Enums.AgentType.QueryIdentifier }
                            ,new EFModels.AgentSystemPrompt { SystemPrompt = "", AgentType = Enums.AgentType.Answering }
                            ,new EFModels.AgentSystemPrompt { SystemPrompt = "", AgentType = Enums.AgentType.Reflection }
                        ]);
                        context.SaveChanges();
                    }

                    if (!context.ProviderModelPricingMaster.Any())
                    {
                        // changing of embedding models should be added in this seeding data
                        context.ProviderModelPricingMaster.AddRange([
                            new ProviderModelPricingMaster{ServiceProviderId = 1 ,ModelName="text-embedding-ada-002-FG01", InputPricePerMillionToken=0.1, CachedInputPricePerMillionToken=0,
                            OutputPricePerMillionToken=0}
                            ]);
                        context.SaveChanges();
                    }
                    if (identity.Database.GetPendingMigrations().Any())
                    {
                        identity.Database.Migrate();
                    }
                    identity.Database.EnsureCreated();

                    NpaxUserIdentityContext userIdentity = services.GetRequiredService<NpaxUserIdentityContext>();
                    if (userIdentity.Database.GetPendingMigrations().Any())
                    {
                        userIdentity.Database.Migrate();
                    }
                    userIdentity.Database.EnsureCreated();
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }

        }
    }
}
