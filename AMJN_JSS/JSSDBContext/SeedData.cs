using AMJN_JSS.Models.Entities;
using AMJN_JSS.Contracts.Serices;

namespace AMJN_JSS.JSSDBContext
{
    public static class SeedData
    {
            public static void Seed(JSSContext context, IIdentityService identityService)
            {
                context.Database.EnsureCreated();

                if (context.Jamaats.Any()) return;  

                var jamaats = new List<Jamaat>
            {
                new Jamaat { Name = "Ilaro Jamaat", Location = "Ogun" },
                new Jamaat { Name = "Agege Jamaat", Location = "Lagos" },
                new Jamaat { Name = "Apata Jamaat", Location = "Ibadan" },
                new Jamaat { Name = "Jankata Jamaat", Location = "Ibadan" }
            };
                context.Jamaats.AddRange(jamaats);
                context.SaveChanges();

                var presidents = new List<User>();
                foreach (var j in jamaats)
                {
                    presidents.Add(new User
                    {
                        FullName = $"{j.Name} President",
                        Email = $"president@{j.Name.Replace(" ", "").ToLower()}.com",
                        PasswordHash = identityService.GetPasswordHash("Admin123"), 
                        Role = "JamaatPresident",
                        JamaatId = j.Id
                    });
                }
                context.Users.AddRange(presidents);
                context.SaveChanges();
            }
        }
    }