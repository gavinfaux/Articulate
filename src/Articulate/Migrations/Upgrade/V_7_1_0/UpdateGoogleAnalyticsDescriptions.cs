#nullable enable
using Microsoft.Extensions.Logging;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Services;
using Umbraco.Cms.Core.Services.OperationStatus;
using Umbraco.Cms.Infrastructure.Migrations;

namespace Articulate.Migrations.Upgrade.V_7_1_0;

/// <summary>
/// Corrects the Google Analytics property descriptions on the Articulate doc type: since Articulate 7 the ID is loaded
/// with the Google Tag Manager snippet and the name is not used.
/// </summary>
/// <remarks>
/// Runs on new and existing sites, because package.zip still contains the old text.
/// Editing package.zip instead would not fix existing sites: Umbraco would re-import it, but skip properties that already exist.
/// Descriptions that a site has customised are left alone.
/// </remarks>
public sealed class UpdateGoogleAnalyticsDescriptions(
    IMigrationContext context,
    IContentTypeService contentTypeService,
    ILogger<UpdateGoogleAnalyticsDescriptions> logger)
    : AsyncMigrationBase(context)
{
    private static readonly (string Alias, string OldDescription, string NewDescription)[] Descriptions =
    [
        ("googleAnalyticsId", "Your Google Analytics Id (i.e. UA-123456789 )", "Your Google Tag Manager container ID (e.g. GTM-ABC1234)"),
        ("googleAnalyticsName", "The site name associated with your Google Analytics (i.e. mysite.com )", "Not used since Articulate 7"),
    ];

    /// <inheritdoc/>
    protected override async Task MigrateAsync()
    {
        IContentType? contentType = contentTypeService.Get(ArticulateConstants.ContentType.Articulate);
        if (contentType is null)
        {
            return;
        }

        var updated = 0;
        foreach ((string alias, string oldDescription, string newDescription) in Descriptions)
        {
            IPropertyType? property = contentType.PropertyTypes.FirstOrDefault(p => p.Alias == alias);
            if (property?.Description?.Trim() != oldDescription)
            {
                continue;
            }

            property.Description = newDescription;
            updated++;
        }

        if (updated == 0)
        {
            return;
        }

        Attempt<ContentTypeOperationStatus> update = await contentTypeService.UpdateAsync(contentType, Constants.Security.SuperUserKey);
        if (!update.Success)
        {
            throw new InvalidOperationException($"Failed updating Google Analytics descriptions: {update.Result}", update.Exception);
        }

        logger.LogInformation("Updated {Count} Google Analytics property descriptions.", updated);
    }
}
