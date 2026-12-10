using Microsoft.EntityFrameworkCore;

public class TradeDbContext : DbContext
{
    public TradeDbContext(DbContextOptions<TradeDbContext> options) : base(options)
    {
    }

    public DbSet<Trade> Trades { get; set; }
    public DbSet<RepoTrade> RepoTrades { get; set; }
    public DbSet<BondTrade> BondTrade { get; set; }
    public DbSet<CdcpTrade> CdcpTrade { get; set; }
    public DbSet<TradeLeg> TradeLeg { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Trade>().UseTpcMappingStrategy();
        modelBuilder.Entity<RepoTrade>().ToTable("RepoTrades");
        modelBuilder.Entity<BondTrade>().ToTable("BondTrade");
        modelBuilder.Entity<CdcpTrade>().ToTable("CdcpTrade");
        modelBuilder.Entity<TradeLeg>().ToTable("TradeLeg");
    }
}