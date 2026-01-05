using AfricanProverAPI.Models;
using Microsoft.EntityFrameworkCore;
using AfricanProverAPI.DataContext;
using Microsoft.Extensions.Logging;

public static class Seeder
{
    public static void SeedData(IApplicationBuilder app)
    {
        using (var scope = app.ApplicationServices.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<ProverDbcontext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("Seeder");


            try
            {
                context.Database.Migrate();

                var existingProverbs = context.AfricanProverbs.Select(p => p.Title).ToHashSet();




                var proverbs = new List<AfricanProverb>
                {
                    new AfricanProverb
                    {
                        Title = "A single bracelet does not jingle.",
                        Meaning = "You need help from others to succeed.",
                        Language = "Fulani",
                        Country = "West Africa",
                        Category = "Wisdom",
                        Author = "Unknown"
                    },
                    new AfricanProverb
                    {
                        Title = "Wisdom is like a baobab tree; no one individual can embrace it.",
                        Meaning = "Knowledge is vast and requires collective effort to understand.",
                        Language = "Akan",
                        Country = "Ghana",
                        Category = "Knowledge",
                        Author = "Unknown"
                    },
                    new AfricanProverb
                    {
                        Title = "The child who is not embraced by the village will burn it down to feel its warmth.",
                        Meaning = "Neglecting children can lead to rebellion and chaos.",
                        Language = "Igbo",
                        Country = "Nigeria",
                        Category = "Society",
                        Author = "Unknown"
                    },
                    new AfricanProverb { Title = "Ubuntu ngumuntu ngabantu.", Meaning = "A person is a person through others.", Language = "Zulu", Country = "South Africa", Category = "Wisdom", Author = "Unknown" },
                    new AfricanProverb { Title = "Uwa nka chi ya.", Meaning = "Everyone carries their own destiny.", Language = "Igbo", Country = "Nigeria", Category = "Fate", Author = "Unknown" },
                    new AfricanProverb { Title = "Ifumo lyapampanga litulikila umunobe.", Meaning = "A sharp knife cuts its owner's hand.", Language = "Bemba", Country = "Zambia", Category = "Caution", Author = "Unknown" },
                    new AfricanProverb { Title = "Mugumo tree does not fall in a day.", Meaning = "Big things take time.", Language = "Kikuyu", Country = "Kenya", Category = "Patience", Author = "Unknown" },
                    new AfricanProverb { Title = "Akpa etuk onono odu.", Meaning = "A crab does not give birth to a bird.", Language = "Efik", Country = "Nigeria", Category = "Heritage", Author = "Unknown" },
                    new AfricanProverb { Title = "Omwana takulila nju emoi.", Meaning = "A child does not grow up only in one home.", Language = "Luganda", Country = "Uganda", Category = "Community", Author = "Unknown" },
                    new AfricanProverb { Title = "A chianye ma ka chi banyi egbu.", Meaning = "A child who does not listen to elders gets lost.", Language = "Igbo", Country = "Nigeria", Category = "Discipline", Author = "Unknown" },
                    new AfricanProverb { Title = "Kila ndege huruka na mbawa zake.", Meaning = "Every bird flies with its own wings.", Language = "Swahili", Country = "East Africa", Category = "Independence", Author = "Unknown" },
                    new AfricanProverb { Title = "Ntcheu uli m’mbale, samadziwika.", Meaning = "A fool is known by his words.", Language = "Chichewa", Country = "Malawi", Category = "Wisdom", Author = "Unknown" },
                    new AfricanProverb { Title = "Ba kata boma bika boma.", Meaning = "If you do not tighten your fence, goats will destroy your farm.", Language = "Lingala", Country = "Congo", Category = "Responsibility", Author = "Unknown" },
                    new AfricanProverb { Title = "Bembe a kanga bazita bazoba.", Meaning = "A crocodile does not eat its own eggs.", Language = "Kikongo", Country = "Congo", Category = "Family", Author = "Unknown" },
                    new AfricanProverb { Title = "Mapenzi si mchezo.", Meaning = "Love is not a game.", Language = "Swahili", Country = "East Africa", Category = "Love", Author = "Unknown" },
                    new AfricanProverb { Title = "Ngo tu ya bana yakinda.", Meaning = "A child’s belly is never full.", Language = "Kikongo", Country = "Congo", Category = "Growth", Author = "Unknown" },
                    new AfricanProverb { Title = "Maji yakimwagika hayazoleki.", Meaning = "Spilled water cannot be gathered back.", Language = "Swahili", Country = "East Africa", Category = "Regret", Author = "Unknown" },
                    new AfricanProverb { Title = "Ala de de, ibi la ma lo.", Meaning = "No matter how far the night goes, the dawn will surely come.", Language = "Yoruba", Country = "Nigeria", Category = "Hope", Author = "Unknown" },
                    new AfricanProverb { Title = "Ndiwe ndine.", Meaning = "You are because I am.", Language = "Shona", Country = "Zimbabwe", Category = "Unity", Author = "Unknown" },
                    new AfricanProverb { Title = "Kifalme si ushamba.", Meaning = "Being a king does not mean knowing everything.", Language = "Swahili", Country = "East Africa", Category = "Humility", Author = "Unknown" },
                    new AfricanProverb { Title = "Kamwe kamwe ni mwendo.", Meaning = "Step by step is the way forward.", Language = "Swahili", Country = "East Africa", Category = "Perseverance", Author = "Unknown" },
                    new AfricanProverb { Title = "Pikin we e no hear word, e go loss.", Meaning = "A child who does not listen will get lost.", Language = "Pidgin", Country = "Nigeria", Category = "Discipline", Author = "Unknown" },
                    new AfricanProverb { Title = "Onye wetara oji wetara ndu.", Meaning = "He who brings kola brings life.", Language = "Igbo", Country = "Nigeria", Category = "Hospitality", Author = "Unknown" },
                    new AfricanProverb { Title = "Ire abamode mi o fi da.", Meaning = "The ways of the ancestors should not be forgotten.", Language = "Yoruba", Country = "Nigeria", Category = "Tradition", Author = "Unknown" },
                    new AfricanProverb { Title = "Ubanji tshipaka.", Meaning = "Friendship is a rope that can break.", Language = "Tshiluba", Country = "Congo", Category = "Friendship", Author = "Unknown" },
                    new AfricanProverb { Title = "Emere nkita na-agba.", Meaning = "A dog does not abandon its bone.", Language = "Igbo", Country = "Nigeria", Category = "Loyalty", Author = "Unknown" },
                    new AfricanProverb { Title = "Gule wamkulu sakwiya.", Meaning = "A wise leader does not show anger.", Language = "Chewa", Country = "Malawi", Category = "Leadership", Author = "Unknown" },
                    new AfricanProverb { Title = "Bokilo abebisi bana.", Meaning = "A careless father ruins his children.", Language = "Lingala", Country = "Congo", Category = "Parenting", Author = "Unknown" },
                    new AfricanProverb { Title = "A single bracelet does not jingle.", Meaning = "You need help from others to succeed.", Language = "Fulani", Country = "West Africa", Category = "Wisdom", Author = "Unknown" },
                    new AfricanProverb { Title = "Wisdom is like a baobab tree; no one individual can embrace it.", Meaning = "Knowledge is vast and requires collective effort to understand.", Language = "Akan", Country = "Ghana", Category = "Knowledge", Author = "Unknown" },
                    new AfricanProverb { Title = "The child who is not embraced by the village will burn it down to feel its warmth.", Meaning = "Neglecting children can lead to rebellion and chaos.", Language = "Igbo", Country = "Nigeria", Category = "Society", Author = "Unknown" },
                    new AfricanProverb { Title = "Ubuntu ngumuntu ngabantu.", Meaning = "A person is a person through others.", Language = "Zulu", Country = "South Africa", Category = "Wisdom", Author = "Unknown" },
                    new AfricanProverb { Title = "Maji hayapandi mlima.", Meaning = "Water does not climb a mountain.", Language = "Swahili", Country = "East Africa", Category = "Reality", Author = "Unknown" },
                    new AfricanProverb { Title = "When the roots of a tree begin to decay, it spreads death to its branches.", Meaning = "A failing foundation weakens everything.", Language = "Somali", Country = "Somalia", Category = "Leadership", Author = "Unknown" },
                    new AfricanProverb { Title = "He who learns, teaches.", Meaning = "Knowledge should be shared.", Language = "Ethiopian", Country = "Ethiopia", Category = "Knowledge", Author = "Unknown" },
                    new AfricanProverb { Title = "However long the night, the dawn will break.", Meaning = "No matter how difficult a situation, it will pass.", Language = "Hausa", Country = "Nigeria", Category = "Hope", Author = "Unknown" },
                    new AfricanProverb { Title = "Rain does not fall on one roof alone.", Meaning = "Troubles affect everyone.", Language = "Yoruba", Country = "Nigeria", Category = "Life", Author = "Unknown" },
                    new AfricanProverb { Title = "A cutting word is worse than a bowstring.", Meaning = "Words can hurt more than weapons.", Language = "Ethiopian", Country = "Ethiopia", Category = "Caution", Author = "Unknown" },
                    new AfricanProverb { Title = "Do not look where you fell, but where you slipped.", Meaning = "Learn from mistakes by finding their root causes.", Language = "Akan", Country = "Ghana", Category = "Wisdom", Author = "Unknown" },
                    new AfricanProverb { Title = "A chick that will grow into a cock is spotted the day it hatches.", Meaning = "Signs of greatness are seen early.", Language = "Igbo", Country = "Nigeria", Category = "Potential", Author = "Unknown" },
                    new AfricanProverb { Title = "A roaring lion kills no game.", Meaning = "Talking too much does not achieve anything.", Language = "Swahili", Country = "East Africa", Category = "Action", Author = "Unknown" },
                    new AfricanProverb { Title = "Milk and honey have different colors, but they share the same house peacefully.", Meaning = "Different people can coexist in harmony.", Language = "Hausa", Country = "Nigeria", Category = "Unity", Author = "Unknown" },
                    new AfricanProverb { Title = "An elephant does not limp when walking on thorns.", Meaning = "Strong people endure hardships.", Language = "Shona", Country = "Zimbabwe", Category = "Strength", Author = "Unknown" },
                    new AfricanProverb { Title = "A tree is known by its fruit.", Meaning = "People are judged by their actions.", Language = "Kikuyu", Country = "Kenya", Category = "Character", Author = "Unknown" },
                    new AfricanProverb { Title = "A wise man never knows all; only fools know everything.", Meaning = "Wisdom comes from acknowledging one's limits.", Language = "Swahili", Country = "East Africa", Category = "Wisdom", Author = "Unknown" },
                    new AfricanProverb { Title = "A leopard is chased away from the village, but he returns by the road.", Meaning = "Problems persist if not addressed properly.", Language = "Igbo", Country = "Nigeria", Category = "Persistence", Author = "Unknown" },
                    new AfricanProverb { Title = "If a child washes his hands, he can eat with kings.", Meaning = "Hard work and good behavior lead to success.", Language = "Yoruba", Country = "Nigeria", Category = "Success", Author = "Unknown" },
                    new AfricanProverb { Title = "A single bracelet does not jingle.", Meaning = "You need help from others to succeed.", Language = "Fulani", Country = "West Africa", Category = "Wisdom", Author = "Unknown" },
                    new AfricanProverb { Title = "Wisdom is like a baobab tree; no one individual can embrace it.", Meaning = "Knowledge is vast and requires collective effort to understand.", Language = "Akan", Country = "Ghana", Category = "Knowledge", Author = "Unknown" },
                    new AfricanProverb { Title = "The child who is not embraced by the village will burn it down to feel its warmth.", Meaning = "Neglecting children can lead to rebellion and chaos.", Language = "Igbo", Country = "Nigeria", Category = "Society", Author = "Unknown" },
                    new AfricanProverb { Title = "Ubuntu ngumuntu ngabantu.", Meaning = "A person is a person through others.", Language = "Zulu", Country = "South Africa", Category = "Wisdom", Author = "Unknown" },
                    new AfricanProverb { Title = "Maji hayapandi mlima.", Meaning = "Water does not climb a mountain.", Language = "Swahili", Country = "East Africa", Category = "Reality", Author = "Unknown" },
                    new AfricanProverb { Title = "When the roots of a tree begin to decay, it spreads death to its branches.", Meaning = "A failing foundation weakens everything.", Language = "Somali", Country = "Somalia", Category = "Leadership", Author = "Unknown" },
                    new AfricanProverb { Title = "He who learns, teaches.", Meaning = "Knowledge should be shared.", Language = "Ethiopian", Country = "Ethiopia", Category = "Knowledge", Author = "Unknown" },
                    new AfricanProverb { Title = "However long the night, the dawn will break.", Meaning = "No matter how difficult a situation, it will pass.", Language = "Hausa", Country = "Nigeria", Category = "Hope", Author = "Unknown" },
                    new AfricanProverb { Title = "Rain does not fall on one roof alone.", Meaning = "Troubles affect everyone.", Language = "Yoruba", Country = "Nigeria", Category = "Life", Author = "Unknown" },
                    new AfricanProverb { Title = "A cutting word is worse than a bowstring.", Meaning = "Words can hurt more than weapons.", Language = "Ethiopian", Country = "Ethiopia", Category = "Caution", Author = "Unknown" },
                    new AfricanProverb { Title = "Do not look where you fell, but where you slipped.", Meaning = "Learn from mistakes by finding their root causes.", Language = "Akan", Country = "Ghana", Category = "Wisdom", Author = "Unknown" },
                    new AfricanProverb { Title = "A chick that will grow into a cock is spotted the day it hatches.", Meaning = "Signs of greatness are seen early.", Language = "Igbo", Country = "Nigeria", Category = "Potential", Author = "Unknown" },
                    new AfricanProverb { Title = "A roaring lion kills no game.", Meaning = "Talking too much does not achieve anything.", Language = "Swahili", Country = "East Africa", Category = "Action", Author = "Unknown" },
                    new AfricanProverb { Title = "Milk and honey have different colors, but they share the same house peacefully.", Meaning = "Different people can coexist in harmony.", Language = "Hausa", Country = "Nigeria", Category = "Unity", Author = "Unknown" },
                    new AfricanProverb { Title = "An elephant does not limp when walking on thorns.", Meaning = "Strong people endure hardships.", Language = "Shona", Country = "Zimbabwe", Category = "Strength", Author = "Unknown" },
                    new AfricanProverb { Title = "A tree is known by its fruit.", Meaning = "People are judged by their actions.", Language = "Kikuyu", Country = "Kenya", Category = "Character", Author = "Unknown" },
                    new AfricanProverb { Title = "A wise man never knows all; only fools know everything.", Meaning = "Wisdom comes from acknowledging one's limits.", Language = "Swahili", Country = "East Africa", Category = "Wisdom", Author = "Unknown" },
                    new AfricanProverb { Title = "A leopard is chased away from the village, but he returns by the road.", Meaning = "Problems persist if not addressed properly.", Language = "Igbo", Country = "Nigeria", Category = "Persistence", Author = "Unknown" },
                    new AfricanProverb { Title = "If a child washes his hands, he can eat with kings.", Meaning = "Hard work and good behavior lead to success.", Language = "Yoruba", Country = "Nigeria", Category = "Success", Author = "Unknown" }
                };


                var newProverbs = proverbs.Where(p => !existingProverbs.Contains(p.Title)).ToList();
                if (newProverbs.Any())
                {
                    context.AfricanProverbs.AddRange(newProverbs);
                    context.SaveChanges();
                    logger.LogInformation("Successfully seeded African Proverbs.");
                }
                else
                {
                    logger.LogInformation("No new proverbs to seed.");
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error occurred while seeding African Proverbs.");
            }
        }
    }
}
