using Microsoft.EntityFrameworkCore;
using WildWatch.ApiService.Models;

namespace WildWatch.ApiService.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(WildWatchDbContext context)
    {
        var attempts = 0;
        while (true)
        {
            try
            {
                await context.Database.EnsureCreatedAsync();
                break;
            }
            catch when (attempts++ < 10)
            {
                await Task.Delay(2000);
            }
        }

        if (!await context.Species.AnyAsync())
        {
            context.Species.AddRange(GetSeedSpecies());
            await context.SaveChangesAsync();
        }

        if (!await context.Badges.AnyAsync())
        {
            context.Badges.AddRange(GetSeedBadges());
            await context.SaveChangesAsync();
        }
    }

    private static IEnumerable<Species> GetSeedSpecies() =>
    [
        new Species { CommonName = "Red Fox", ScientificName = "Vulpes vulpes", Category = SpeciesCategory.Mammal, ConservationStatus = ConservationStatus.LeastConcern, Description = "A small omnivorous mammal with a distinctive russet coat and bushy tail." },
        new Species { CommonName = "European Robin", ScientificName = "Erithacus rubecula", Category = SpeciesCategory.Bird, ConservationStatus = ConservationStatus.LeastConcern, Description = "A small insectivorous passerine bird known for its orange-red breast." },
        new Species { CommonName = "Common Kingfisher", ScientificName = "Alcedo atthis", Category = SpeciesCategory.Bird, ConservationStatus = ConservationStatus.LeastConcern, Description = "A brightly coloured bird that hunts fish from riverside perches." },
        new Species { CommonName = "European Hedgehog", ScientificName = "Erinaceus europaeus", Category = SpeciesCategory.Mammal, ConservationStatus = ConservationStatus.NearThreatened, Description = "A nocturnal, spine-covered mammal common in gardens and woodland edges." },
        new Species { CommonName = "Grass Snake", ScientificName = "Natrix helvetica", Category = SpeciesCategory.Reptile, ConservationStatus = ConservationStatus.LeastConcern, Description = "A non-venomous snake often found near water and compost heaps." },
        new Species { CommonName = "Common Frog", ScientificName = "Rana temporaria", Category = SpeciesCategory.Amphibian, ConservationStatus = ConservationStatus.LeastConcern, Description = "A widespread amphibian that breeds in ponds during early spring." },
        new Species { CommonName = "Atlantic Salmon", ScientificName = "Salmo salar", Category = SpeciesCategory.Fish, ConservationStatus = ConservationStatus.Vulnerable, Description = "A migratory fish that returns from the sea to spawn in freshwater rivers." },
        new Species { CommonName = "Peacock Butterfly", ScientificName = "Aglais io", Category = SpeciesCategory.Insect, ConservationStatus = ConservationStatus.LeastConcern, Description = "A colourful butterfly with distinctive eyespots on its wings." },
        new Species { CommonName = "Eurasian Otter", ScientificName = "Lutra lutra", Category = SpeciesCategory.Mammal, ConservationStatus = ConservationStatus.NearThreatened, Description = "A semi-aquatic mammal that hunts fish and crustaceans in clean rivers." },
        new Species { CommonName = "Barn Owl", ScientificName = "Tyto alba", Category = SpeciesCategory.Bird, ConservationStatus = ConservationStatus.LeastConcern, Description = "A pale, nocturnal bird of prey that hunts small mammals in open country." },
        new Species { CommonName = "Common Toad", ScientificName = "Bufo bufo", Category = SpeciesCategory.Amphibian, ConservationStatus = ConservationStatus.LeastConcern, Description = "A warty amphibian that migrates to ancestral ponds to breed." },
        new Species { CommonName = "Garden Spider", ScientificName = "Araneus diadematus", Category = SpeciesCategory.Arachnid, ConservationStatus = ConservationStatus.LeastConcern, Description = "An orb-weaving spider recognised by the white cross on its abdomen." }
    ];

    private static IEnumerable<Badge> GetSeedBadges() =>
    [
        new Badge { Code = "FIRST_SIGHTING", Name = "First Steps", Description = "Log your very first sighting.", Type = BadgeType.SightingCount, Threshold = 1 },
        new Badge { Code = "EXPLORER", Name = "Explorer", Description = "Observe five different species.", Type = BadgeType.SpeciesCount, Threshold = 5 },
        new Badge { Code = "PROLIFIC", Name = "Prolific Observer", Description = "Log twenty-five sightings.", Type = BadgeType.SightingCount, Threshold = 25 },
        new Badge { Code = "PHOTOGRAPHER", Name = "Field Photographer", Description = "Attach ten photos across your sightings.", Type = BadgeType.PhotoCount, Threshold = 10 }
    ];
}
