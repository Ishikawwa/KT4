using Application.Behaviour;
using Application.Interfaces.Repositories;
using Persistence;
using Persistence.Repositories;
using WebApi;

namespace WebApplication4
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddDbContext<ApplicationContext>();
            builder.Services.AddScoped<IGenreRepository, GenreRepositories>();
            builder.Services.AddScoped<IBookRepository, BookRepositories>();
            builder.Services.AddScoped<IUserRepository, UserRepositories>();
            builder.Services.AddScoped<IAuthorRepository, AuthorRepositories>();
            builder.Services.AddScoped<IReviewRepository, ReviewRepositories>();
            builder.Services.AddScoped<IBookshelfRepository, BookshelfRepositories>();
            builder.Services.AddScoped<ISubscriptionRepository, SubscriptionRepositories>();
            //builder.Services.AddMediatR(configuration => configuration.RegisterServicesFromAssemblyContaining(typeof(CreateLibraryCommand)));
            builder.Services.AddMediatR(configuration => configuration.RegisterServicesFromAssembly(typeof(Application.Behaviour.Genre.CreateGenreCommand).Assembly));


            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
