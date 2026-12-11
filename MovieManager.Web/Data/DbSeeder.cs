using MovieManager.Web.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace MovieManager.Web.Data
{
    /// <summary>
    /// Puts a small, realistic dataset in the database the first time the app
    /// runs, so every screen has something to show. Runs only when the tables
    /// are empty, so it never duplicates rows on restart.
    /// </summary>
    public static class DbSeeder
    {
        /// <summary>
        /// Creates one ready-to-use login so the app is usable immediately
        /// after a fresh database, without forcing a manual sign-up first.
        /// Anyone can still register their own account from the Login page.
        /// </summary>
        public static async Task SeedDefaultUserAsync(UserManager<IdentityUser> userManager)
        {
            const string email = "admin@moviemanager.local";
            const string password = "Admin@123";

            if (await userManager.FindByEmailAsync(email) is not null)
            {
                return; // Already created on a previous run.
            }

            var user = new IdentityUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true
            };

            await userManager.CreateAsync(user, password);
        }

        public static void Seed(AppDbContext context)
        {
            // Apply any migrations that have not been applied yet.
            context.Database.Migrate();

            if (context.Movies.Any() || context.Actors.Any())
            {
                return; // Already seeded.
            }

            var inception = new Movie
            {
                Title = "Inception",
                Rating = 8.8,
                Budget = 160_000_000,
                Gross = 836_800_000,
                ReleaseDate = new DateTime(2010, 7, 16),
                Genre = "Sci-Fi",
                Runtime = 148,
                Summary = "A thief who steals corporate secrets through dream-sharing technology is given the inverse task of planting an idea."
            };

            var darkKnight = new Movie
            {
                Title = "The Dark Knight",
                Rating = 9.0,
                Budget = 185_000_000,
                Gross = 1_006_000_000,
                ReleaseDate = new DateTime(2008, 7, 18),
                Genre = "Action",
                Runtime = 152,
                Summary = "Batman faces the Joker, a criminal mastermind who plunges Gotham into anarchy."
            };

            var interstellar = new Movie
            {
                Title = "Interstellar",
                Rating = 8.7,
                Budget = 165_000_000,
                Gross = 701_700_000,
                ReleaseDate = new DateTime(2014, 11, 7),
                Genre = "Sci-Fi",
                Runtime = 169,
                Summary = "Explorers travel through a wormhole in an attempt to ensure humanity's survival."
            };

            var tenet = new Movie
            {
                Title = "Tenet",
                Rating = 7.3,
                Budget = 200_000_000,
                Gross = 365_300_000,
                ReleaseDate = new DateTime(2020, 8, 26),
                Genre = "Thriller",
                Runtime = 150,
                Summary = "Armed with only one word, a protagonist journeys through a twilight world of international espionage."
            };

            context.Movies.AddRange(inception, darkKnight, interstellar, tenet);

            var dicaprio = new Actor
            {
                Name = "Leonardo DiCaprio",
                DateOfBirth = new DateTime(1974, 11, 11),
                BirthCity = "Los Angeles",
                BirthCountry = "USA",
                HeightInches = 72,
                Gender = "Male",
                NetWorth = 300_000_000,
                Biography = "American actor and film producer known for his work in biographical and period films."
            };

            var bale = new Actor
            {
                Name = "Christian Bale",
                DateOfBirth = new DateTime(1974, 1, 30),
                BirthCity = "Haverfordwest",
                BirthCountry = "Wales",
                HeightInches = 74,
                Gender = "Male",
                NetWorth = 120_000_000,
                Biography = "English actor known for his intense method acting and physical transformations."
            };

            var hathaway = new Actor
            {
                Name = "Anne Hathaway",
                DateOfBirth = new DateTime(1982, 11, 12),
                BirthCity = "New York City",
                BirthCountry = "USA",
                HeightInches = 68,
                Gender = "Female",
                NetWorth = 80_000_000,
                Biography = "American actress and Academy Award winner."
            };

            var mcconaughey = new Actor
            {
                Name = "Matthew McConaughey",
                DateOfBirth = new DateTime(1969, 11, 4),
                BirthCity = "Uvalde",
                BirthCountry = "USA",
                HeightInches = 72,
                Gender = "Male",
                NetWorth = 160_000_000,
                Biography = "American actor known for dramatic and romantic-comedy roles."
            };

            context.Actors.AddRange(dicaprio, bale, hathaway, mcconaughey);

            // Save so the parents get their identity keys before we link roles.
            context.SaveChanges();

            context.Characters.AddRange(
                new Character { Movie = inception,    Actor = dicaprio,     CharacterName = "Dom Cobb",       Pay = 50_000_000, Screentime = 120 },
                new Character { Movie = darkKnight,   Actor = bale,         CharacterName = "Bruce Wayne",    Pay = 10_000_000, Screentime = 95  },
                new Character { Movie = interstellar, Actor = mcconaughey,  CharacterName = "Joseph Cooper",  Pay = 20_000_000, Screentime = 140 },
                new Character { Movie = interstellar, Actor = hathaway,     CharacterName = "Amelia Brand",   Pay = 9_000_000,  Screentime = 80  },
                new Character { Movie = tenet,        Actor = dicaprio,     CharacterName = "The Protagonist", Pay = 12_000_000, Screentime = 110 }
            );

            context.SaveChanges();
        }
    }
}
