using GraphQLSample.Actions;
using GraphQLSample.Data;
using GraphQLSample.Models;
using Microsoft.EntityFrameworkCore;

namespace GraphQLSample
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddAuthorization();

            builder.Services.AddDbContext<Data.AppDbContext>(options =>
                options.UseInMemoryDatabase("AppDb"));

            builder.Services
                .AddGraphQLServer()
                .AddQueryType<ContactQuery>()
                .AddMutationType<ContactMutation>()
                .AddFiltering()
                .AddSorting();

            // Add some data for testing
            builder.Services.SeedData();

            var app = builder.Build();

            // Configure the HTTP request pipeline.

            app.UseAuthorization();

            app.MapGraphQL("/graphql");

            app.MapGet("/getdata", (AppDbContext context) =>
            {
                return context.Contacts.Where(c => c.IsActive);
            });

            app.Run();
        }
    }

    public static class Ext
    {
        public static void SeedData(this IServiceCollection services)
        {
            var context = services.BuildServiceProvider()
                .GetRequiredService<Data.AppDbContext>();

            var random = new Random();
            var contacts = new List<Contact>();
            for (int i = 1; i <= 10; i++)
            {
                var name = $"User {i}";
                var email = $"user{i}@example.com";
                var phone = random.Next(100, 999).ToString();
                var isActive = random.Next(0, 2) == 1;
                contacts.Add(new Contact
                {
                    Name = name,
                    Email = email,
                    Phone = phone,
                    IsActive = isActive
                });
            }
            context.Contacts.AddRange(contacts);
            context.SaveChanges();

            context.Contacts.AddRange();
            context.SaveChanges();
        }
    }
}
