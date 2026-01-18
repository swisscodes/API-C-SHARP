namespace GameStoreApi.Data;

using Microsoft.EntityFrameworkCore;
using GameStoreApi.Models;

public class GameStoreContext(DbContextOptions<GameStoreContext> options) : DbContext(options)
{
    public DbSet<Game> Games => Set<Game>();
    public DbSet<Genre> Genres => Set<Genre>();
}