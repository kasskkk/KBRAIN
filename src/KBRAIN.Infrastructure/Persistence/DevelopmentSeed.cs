using KBRAIN.Domain.Tiles;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace KBRAIN.Infrastructure.Persistence
{
    public class DevelopmentSeed
    {
        private const string AboutMeTitle = "O mnie";
        private const string AboutMeContent = "Programista przyszły potentat światowy. Student na magisterce. 23 lata";

        public static void Seed(DbContext context, bool _)
        {
            var tiles = context.Set<KnowledgeTile>();

            if (tiles.Any(tile => tile.Title == AboutMeTitle))
            {
                return;
            }

            tiles.Add(CreateAboutMe());
            context.SaveChanges();
        }

        public static async Task SeedAsync(DbContext context, bool _, CancellationToken cancellationToken)
        {
            var tiles = context.Set<KnowledgeTile>();

            if (await tiles.AnyAsync(tile => tile.Title == AboutMeTitle, cancellationToken))
            {
                return;
            }

            tiles.Add(CreateAboutMe());
            await context.SaveChangesAsync(cancellationToken);
        }

        private static KnowledgeTile CreateAboutMe()
        {
            var tile = KnowledgeTile.Create(AboutMeTitle, AboutMeContent);
            tile.Pin();
            return tile;
        }
    }
}
