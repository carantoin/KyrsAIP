using KyrsAIP.Models;
using Microsoft.AspNetCore.Authentication.OAuth;
using Microsoft.EntityFrameworkCore;

namespace KyrsAIP.Models
{
    public static class SeedData
    {
        public static void SeedDatabase(MmaContext context)
        {
            context.Database.Migrate();
            if (context.Persons.Count() != 0)
            {
                return;
            }
            Person user = new Person { Email = "admin@mail.ru", Password = "1234" };
            user.Password = AuthOptions.GetHash(user.Password);
            object value = context.Persons.Add(user);
            context.SaveChanges();
        }
    }
}
