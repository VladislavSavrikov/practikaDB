using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace hockeyСlub.Models;

public partial class HockeyclubbbContext : DbContext
{
    public HockeyclubbbContext()
    {
    }

    public HockeyclubbbContext(DbContextOptions<HockeyclubbbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Arena> Arenas { get; set; }

    public virtual DbSet<Arenabooking> Arenabookings { get; set; }

    public virtual DbSet<Club> Clubs { get; set; }

    public virtual DbSet<Coachspecialization> Coachspecializations { get; set; }

    public virtual DbSet<Contract> Contracts { get; set; }

    public virtual DbSet<Inventoryitem> Inventoryitems { get; set; }

    public virtual DbSet<Match> Matches { get; set; }

    public virtual DbSet<Matchroster> Matchrosters { get; set; }

    public virtual DbSet<Matchrostersstatus> Matchrostersstatuses { get; set; }

    public virtual DbSet<Medicalrecord> Medicalrecords { get; set; }

    public virtual DbSet<Medicalrecordsstatus> Medicalrecordsstatuses { get; set; }

    public virtual DbSet<Merchproduct> Merchproducts { get; set; }

    public virtual DbSet<Merchsale> Merchsales { get; set; }

    public virtual DbSet<Merchsaleitem> Merchsaleitems { get; set; }

    public virtual DbSet<Merchsalepayment> Merchsalepayments { get; set; }

    public virtual DbSet<Otherfinancialtransaction> Otherfinancialtransactions { get; set; }

    public virtual DbSet<Partner> Partners { get; set; }

    public virtual DbSet<Person> Persons { get; set; }

    public virtual DbSet<Player> Players { get; set; }

    public virtual DbSet<Playerhistory> Playerhistories { get; set; }

    public virtual DbSet<Playerstatistic> Playerstatistics { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Rosterplayer> Rosterplayers { get; set; }

    public virtual DbSet<Salarypayment> Salarypayments { get; set; }

    public virtual DbSet<Sponsorcontract> Sponsorcontracts { get; set; }

    public virtual DbSet<Sponsorobligation> Sponsorobligations { get; set; }

    public virtual DbSet<Sponsorobligationsstatus> Sponsorobligationsstatuses { get; set; }

    public virtual DbSet<Sponsorpayment> Sponsorpayments { get; set; }

    public virtual DbSet<Staff> Staff { get; set; }

    public virtual DbSet<Team> Teams { get; set; }

    public virtual DbSet<Ticket> Tickets { get; set; }

    public virtual DbSet<Ticketsalepayment> Ticketsalepayments { get; set; }

    public virtual DbSet<Ticketsstatus> Ticketsstatuses { get; set; }

    public virtual DbSet<Training> Trainings { get; set; }

    public virtual DbSet<Transfer> Transfers { get; set; }

    public virtual DbSet<Transferpayment> Transferpayments { get; set; }

    public virtual DbSet<Transfersstatus> Transfersstatuses { get; set; }

    public virtual DbSet<Trip> Trips { get; set; }

    public virtual DbSet<Tripbooking> Tripbookings { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=localhost;Username=postgres;Password=123423;Database=hockeyclubbb");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Arena>(entity =>
        {
            entity.HasKey(e => e.ArenaId).HasName("arenas_pkey");

            entity.ToTable("arenas");

            entity.Property(e => e.ArenaId).HasColumnName("arena_id");
            entity.Property(e => e.Capacity).HasColumnName("capacity");
            entity.Property(e => e.ClubId).HasColumnName("club_id");
            entity.Property(e => e.IceCondition)
                .HasMaxLength(50)
                .HasColumnName("ice_condition");
            entity.Property(e => e.Location)
                .HasMaxLength(100)
                .HasColumnName("location");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");

            entity.HasOne(d => d.Club).WithMany(p => p.Arenas)
                .HasForeignKey(d => d.ClubId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("arenas_club_id_fkey");
        });

        modelBuilder.Entity<Arenabooking>(entity =>
        {
            entity.HasKey(e => e.BookingId).HasName("arenabookings_pkey");

            entity.ToTable("arenabookings");

            entity.Property(e => e.BookingId).HasColumnName("booking_id");
            entity.Property(e => e.ArenaId).HasColumnName("arena_id");
            entity.Property(e => e.BookerId).HasColumnName("booker_id");
            entity.Property(e => e.EndDatetime)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("end_datetime");
            entity.Property(e => e.EventType)
                .HasMaxLength(50)
                .HasColumnName("event_type");
            entity.Property(e => e.Notes).HasColumnName("notes");
            entity.Property(e => e.StartDatetime)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("start_datetime");

            entity.HasOne(d => d.Arena).WithMany(p => p.Arenabookings)
                .HasForeignKey(d => d.ArenaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("arenabookings_arena_id_fkey");

            entity.HasOne(d => d.Booker).WithMany(p => p.Arenabookings)
                .HasForeignKey(d => d.BookerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("arenabookings_booker_id_fkey");
        });

        modelBuilder.Entity<Club>(entity =>
        {
            entity.HasKey(e => e.ClubId).HasName("clubs_pkey");

            entity.ToTable("clubs");

            entity.Property(e => e.ClubId).HasColumnName("club_id");
            entity.Property(e => e.IsInternal).HasColumnName("is_internal");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Coachspecialization>(entity =>
        {
            entity.HasKey(e => e.SpecializationId).HasName("coachspecializations_pkey");

            entity.ToTable("coachspecializations");

            entity.Property(e => e.SpecializationId).HasColumnName("specialization_id");
            entity.Property(e => e.Specialization)
                .HasMaxLength(50)
                .HasColumnName("specialization");
            entity.Property(e => e.StaffId).HasColumnName("staff_id");

            entity.HasOne(d => d.Staff).WithMany(p => p.Coachspecializations)
                .HasForeignKey(d => d.StaffId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("coachspecializations_staff_id_fkey");
        });

        modelBuilder.Entity<Contract>(entity =>
        {
            entity.HasKey(e => e.ContractId).HasName("contracts_pkey");

            entity.ToTable("contracts");

            entity.Property(e => e.ContractId).HasColumnName("contract_id");
            entity.Property(e => e.AgentName)
                .HasMaxLength(100)
                .HasColumnName("agent_name");
            entity.Property(e => e.ContractType)
                .HasMaxLength(20)
                .HasColumnName("contract_type");
            entity.Property(e => e.EndDate).HasColumnName("end_date");
            entity.Property(e => e.Notes).HasColumnName("notes");
            entity.Property(e => e.PersonId).HasColumnName("person_id");
            entity.Property(e => e.Salary)
                .HasPrecision(10, 2)
                .HasColumnName("salary");
            entity.Property(e => e.StartDate).HasColumnName("start_date");

            entity.HasOne(d => d.Person).WithMany(p => p.Contracts)
                .HasForeignKey(d => d.PersonId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("contracts_person_id_fkey");
        });

        modelBuilder.Entity<Inventoryitem>(entity =>
        {
            entity.HasKey(e => e.ItemId).HasName("inventoryitems_pkey");

            entity.ToTable("inventoryitems");

            entity.Property(e => e.ItemId).HasColumnName("item_id");
            entity.Property(e => e.Category)
                .HasMaxLength(50)
                .HasColumnName("category");
            entity.Property(e => e.ItemCondition)
                .HasMaxLength(20)
                .HasColumnName("item_condition");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.Price)
                .HasPrecision(10, 2)
                .HasColumnName("price");
            entity.Property(e => e.PurchaseDate).HasColumnName("purchase_date");
            entity.Property(e => e.Quantity).HasColumnName("quantity");
            entity.Property(e => e.SupplierName)
                .HasMaxLength(100)
                .HasColumnName("supplier_name");
            entity.Property(e => e.TeamId).HasColumnName("team_id");

            entity.HasOne(d => d.Team).WithMany(p => p.Inventoryitems)
                .HasForeignKey(d => d.TeamId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("inventoryitems_team_id_fkey");
        });

        modelBuilder.Entity<Match>(entity =>
        {
            entity.HasKey(e => e.MatchId).HasName("matches_pkey");

            entity.ToTable("matches");

            entity.Property(e => e.MatchId).HasColumnName("match_id");
            entity.Property(e => e.AwayTeamId).HasColumnName("away_team_id");
            entity.Property(e => e.HomeTeamId).HasColumnName("home_team_id");
            entity.Property(e => e.IsInternal).HasColumnName("is_internal");
            entity.Property(e => e.MatchDate).HasColumnName("match_date");
            entity.Property(e => e.MatchTime).HasColumnName("match_time");
            entity.Property(e => e.MatchType)
                .HasMaxLength(20)
                .HasColumnName("match_type");
            entity.Property(e => e.Result)
                .HasMaxLength(20)
                .HasColumnName("result");
            entity.Property(e => e.Score)
                .HasMaxLength(10)
                .HasColumnName("score");

            entity.HasOne(d => d.AwayTeam).WithMany(p => p.MatchAwayTeams)
                .HasForeignKey(d => d.AwayTeamId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("matches_away_team_id_fkey");

            entity.HasOne(d => d.HomeTeam).WithMany(p => p.MatchHomeTeams)
                .HasForeignKey(d => d.HomeTeamId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("matches_home_team_id_fkey");
        });

        modelBuilder.Entity<Matchroster>(entity =>
        {
            entity.HasKey(e => e.RosterId).HasName("matchrosters_pkey");

            entity.ToTable("matchrosters");

            entity.Property(e => e.RosterId).HasColumnName("roster_id");
            entity.Property(e => e.MatchId).HasColumnName("match_id");
            entity.Property(e => e.StatusId).HasColumnName("status_id");
            entity.Property(e => e.SubmitDate).HasColumnName("submit_date");
            entity.Property(e => e.TeamId).HasColumnName("team_id");

            entity.HasOne(d => d.Match).WithMany(p => p.Matchrosters)
                .HasForeignKey(d => d.MatchId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("matchrosters_match_id_fkey");

            entity.HasOne(d => d.Status).WithMany(p => p.Matchrosters)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("matchrosters_status_id_fkey");

            entity.HasOne(d => d.Team).WithMany(p => p.Matchrosters)
                .HasForeignKey(d => d.TeamId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("matchrosters_team_id_fkey");
        });

        modelBuilder.Entity<Matchrostersstatus>(entity =>
        {
            entity.HasKey(e => e.StatusId).HasName("matchrostersstatus_pkey");

            entity.ToTable("matchrostersstatus");

            entity.Property(e => e.StatusId).HasColumnName("status_id");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Medicalrecord>(entity =>
        {
            entity.HasKey(e => e.RecordId).HasName("medicalrecords_pkey");

            entity.ToTable("medicalrecords");

            entity.Property(e => e.RecordId).HasColumnName("record_id");
            entity.Property(e => e.Diagnosis)
                .HasMaxLength(255)
                .HasColumnName("diagnosis");
            entity.Property(e => e.DoctorId).HasColumnName("doctor_id");
            entity.Property(e => e.ExamDate).HasColumnName("exam_date");
            entity.Property(e => e.ExpectedRecoveryDate).HasColumnName("expected_recovery_date");
            entity.Property(e => e.InjurySeverity)
                .HasMaxLength(20)
                .HasColumnName("injury_severity");
            entity.Property(e => e.PlayerId).HasColumnName("player_id");
            entity.Property(e => e.Recommendations).HasColumnName("recommendations");
            entity.Property(e => e.StatusId).HasColumnName("status_id");

            entity.HasOne(d => d.Doctor).WithMany(p => p.Medicalrecords)
                .HasForeignKey(d => d.DoctorId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("medicalrecords_doctor_id_fkey");

            entity.HasOne(d => d.Player).WithMany(p => p.Medicalrecords)
                .HasForeignKey(d => d.PlayerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("medicalrecords_player_id_fkey");

            entity.HasOne(d => d.Status).WithMany(p => p.Medicalrecords)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("medicalrecords_status_id_fkey");
        });

        modelBuilder.Entity<Medicalrecordsstatus>(entity =>
        {
            entity.HasKey(e => e.StatusId).HasName("medicalrecordsstatus_pkey");

            entity.ToTable("medicalrecordsstatus");

            entity.Property(e => e.StatusId).HasColumnName("status_id");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Merchproduct>(entity =>
        {
            entity.HasKey(e => e.ProductId).HasName("merchproducts_pkey");

            entity.ToTable("merchproducts");

            entity.Property(e => e.ProductId).HasColumnName("product_id");
            entity.Property(e => e.Category)
                .HasMaxLength(50)
                .HasColumnName("category");
            entity.Property(e => e.ClubId).HasColumnName("club_id");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.Price)
                .HasPrecision(10, 2)
                .HasColumnName("price");
            entity.Property(e => e.Size)
                .HasMaxLength(10)
                .HasColumnName("size");
            entity.Property(e => e.StockQuantity).HasColumnName("stock_quantity");

            entity.HasOne(d => d.Club).WithMany(p => p.Merchproducts)
                .HasForeignKey(d => d.ClubId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("merchproducts_club_id_fkey");
        });

        modelBuilder.Entity<Merchsale>(entity =>
        {
            entity.HasKey(e => e.SaleId).HasName("merchsales_pkey");

            entity.ToTable("merchsales");

            entity.Property(e => e.SaleId).HasColumnName("sale_id");
            entity.Property(e => e.CustomerInfo).HasColumnName("customer_info");
            entity.Property(e => e.SaleDate).HasColumnName("sale_date");
            entity.Property(e => e.TotalAmount)
                .HasPrecision(10, 2)
                .HasColumnName("total_amount");
        });

        modelBuilder.Entity<Merchsaleitem>(entity =>
        {
            entity.HasKey(e => new { e.SaleId, e.ProductId }).HasName("merchsaleitems_pkey");

            entity.ToTable("merchsaleitems");

            entity.Property(e => e.SaleId).HasColumnName("sale_id");
            entity.Property(e => e.ProductId).HasColumnName("product_id");
            entity.Property(e => e.PriceAtSale)
                .HasPrecision(10, 2)
                .HasColumnName("price_at_sale");
            entity.Property(e => e.Quantity).HasColumnName("quantity");

            entity.HasOne(d => d.Product).WithMany(p => p.Merchsaleitems)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("merchsaleitems_product_id_fkey");

            entity.HasOne(d => d.Sale).WithMany(p => p.Merchsaleitems)
                .HasForeignKey(d => d.SaleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("merchsaleitems_sale_id_fkey");
        });

        modelBuilder.Entity<Merchsalepayment>(entity =>
        {
            entity.HasKey(e => e.PaymentId).HasName("merchsalepayments_pkey");

            entity.ToTable("merchsalepayments");

            entity.Property(e => e.PaymentId).HasColumnName("payment_id");
            entity.Property(e => e.Amount)
                .HasPrecision(10, 2)
                .HasColumnName("amount");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.PaymentDate).HasColumnName("payment_date");
            entity.Property(e => e.SaleId).HasColumnName("sale_id");

            entity.HasOne(d => d.Sale).WithMany(p => p.Merchsalepayments)
                .HasForeignKey(d => d.SaleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("merchsalepayments_sale_id_fkey");
        });

        modelBuilder.Entity<Otherfinancialtransaction>(entity =>
        {
            entity.HasKey(e => e.TransactionId).HasName("otherfinancialtransactions_pkey");

            entity.ToTable("otherfinancialtransactions");

            entity.Property(e => e.TransactionId).HasColumnName("transaction_id");
            entity.Property(e => e.Amount)
                .HasPrecision(10, 2)
                .HasColumnName("amount");
            entity.Property(e => e.ClubId).HasColumnName("club_id");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.TransactionDate).HasColumnName("transaction_date");
            entity.Property(e => e.TransactionType)
                .HasMaxLength(20)
                .HasColumnName("transaction_type");

            entity.HasOne(d => d.Club).WithMany(p => p.Otherfinancialtransactions)
                .HasForeignKey(d => d.ClubId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("otherfinancialtransactions_club_id_fkey");
        });

        modelBuilder.Entity<Partner>(entity =>
        {
            entity.HasKey(e => e.PartnerId).HasName("partners_pkey");

            entity.ToTable("partners");

            entity.Property(e => e.PartnerId).HasColumnName("partner_id");
            entity.Property(e => e.Address).HasColumnName("address");
            entity.Property(e => e.ContactEmail)
                .HasMaxLength(100)
                .HasColumnName("contact_email");
            entity.Property(e => e.ContactName)
                .HasMaxLength(50)
                .HasColumnName("contact_name");
            entity.Property(e => e.ContactPhone)
                .HasMaxLength(20)
                .HasColumnName("contact_phone");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.PartnerType)
                .HasMaxLength(20)
                .HasColumnName("partner_type");
        });

        modelBuilder.Entity<Person>(entity =>
        {
            entity.HasKey(e => e.PersonId).HasName("persons_pkey");

            entity.ToTable("persons");

            entity.Property(e => e.PersonId).HasColumnName("person_id");
            entity.Property(e => e.BirthDate).HasColumnName("birth_date");
            entity.Property(e => e.Citizenship)
                .HasMaxLength(50)
                .HasColumnName("citizenship");
            entity.Property(e => e.FirstName)
                .HasMaxLength(50)
                .HasColumnName("first_name");
            entity.Property(e => e.LastName)
                .HasMaxLength(50)
                .HasColumnName("last_name");
            entity.Property(e => e.PersonType)
                .HasMaxLength(20)
                .HasColumnName("person_type");
        });

        modelBuilder.Entity<Player>(entity =>
        {
            entity.HasKey(e => e.PlayerId).HasName("players_pkey");

            entity.ToTable("players");

            entity.HasIndex(e => e.PersonId, "players_person_id_key").IsUnique();

            entity.Property(e => e.PlayerId).HasColumnName("player_id");
            entity.Property(e => e.CurrentStatus)
                .HasMaxLength(20)
                .HasColumnName("current_status");
            entity.Property(e => e.Height)
                .HasPrecision(5, 2)
                .HasColumnName("height");
            entity.Property(e => e.JerseyNumber).HasColumnName("jersey_number");
            entity.Property(e => e.PersonId).HasColumnName("person_id");
            entity.Property(e => e.Position)
                .HasMaxLength(20)
                .HasColumnName("position");
            entity.Property(e => e.TeamId).HasColumnName("team_id");
            entity.Property(e => e.TransferValue)
                .HasPrecision(10, 2)
                .HasColumnName("transfer_value");
            entity.Property(e => e.Weight)
                .HasPrecision(5, 2)
                .HasColumnName("weight");

            entity.HasOne(d => d.Person).WithOne(p => p.Player)
                .HasForeignKey<Player>(d => d.PersonId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("players_person_id_fkey");

            entity.HasOne(d => d.Team).WithMany(p => p.Players)
                .HasForeignKey(d => d.TeamId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("players_team_id_fkey");
        });

        modelBuilder.Entity<Playerhistory>(entity =>
        {
            entity.HasKey(e => e.HistoryId).HasName("playerhistories_pkey");

            entity.ToTable("playerhistories");

            entity.Property(e => e.HistoryId).HasColumnName("history_id");
            entity.Property(e => e.EndDate).HasColumnName("end_date");
            entity.Property(e => e.PlayerId).HasColumnName("player_id");
            entity.Property(e => e.PreviousClubId).HasColumnName("previous_club_id");
            entity.Property(e => e.StartDate).HasColumnName("start_date");

            entity.HasOne(d => d.Player).WithMany(p => p.Playerhistories)
                .HasForeignKey(d => d.PlayerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("playerhistories_player_id_fkey");

            entity.HasOne(d => d.PreviousClub).WithMany(p => p.Playerhistories)
                .HasForeignKey(d => d.PreviousClubId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("playerhistories_previous_club_id_fkey");
        });

        modelBuilder.Entity<Playerstatistic>(entity =>
        {
            entity.HasKey(e => e.StatId).HasName("playerstatistics_pkey");

            entity.ToTable("playerstatistics");

            entity.Property(e => e.StatId).HasColumnName("stat_id");
            entity.Property(e => e.Assists).HasColumnName("assists");
            entity.Property(e => e.Blocks).HasColumnName("blocks");
            entity.Property(e => e.Goals).HasColumnName("goals");
            entity.Property(e => e.Hits).HasColumnName("hits");
            entity.Property(e => e.MatchId).HasColumnName("match_id");
            entity.Property(e => e.PenaltyMinutes).HasColumnName("penalty_minutes");
            entity.Property(e => e.PlayerId).HasColumnName("player_id");
            entity.Property(e => e.PlusMinus).HasColumnName("plus_minus");
            entity.Property(e => e.Shots).HasColumnName("shots");
            entity.Property(e => e.TimeOnIce).HasColumnName("time_on_ice");

            entity.HasOne(d => d.Match).WithMany(p => p.Playerstatistics)
                .HasForeignKey(d => d.MatchId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("playerstatistics_match_id_fkey");

            entity.HasOne(d => d.Player).WithMany(p => p.Playerstatistics)
                .HasForeignKey(d => d.PlayerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("playerstatistics_player_id_fkey");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.RoleId).HasName("roles_pkey");

            entity.ToTable("roles");

            entity.Property(e => e.RoleId).HasColumnName("role_id");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Rosterplayer>(entity =>
        {
            entity.HasKey(e => new { e.RosterId, e.PlayerId }).HasName("rosterplayers_pkey");

            entity.ToTable("rosterplayers");

            entity.Property(e => e.RosterId).HasColumnName("roster_id");
            entity.Property(e => e.PlayerId).HasColumnName("player_id");
            entity.Property(e => e.IsCaptain).HasColumnName("is_captain");

            entity.HasOne(d => d.Player).WithMany(p => p.Rosterplayers)
                .HasForeignKey(d => d.PlayerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("rosterplayers_player_id_fkey");

            entity.HasOne(d => d.Roster).WithMany(p => p.Rosterplayers)
                .HasForeignKey(d => d.RosterId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("rosterplayers_roster_id_fkey");
        });

        modelBuilder.Entity<Salarypayment>(entity =>
        {
            entity.HasKey(e => e.PaymentId).HasName("salarypayments_pkey");

            entity.ToTable("salarypayments");

            entity.Property(e => e.PaymentId).HasColumnName("payment_id");
            entity.Property(e => e.Amount)
                .HasPrecision(10, 2)
                .HasColumnName("amount");
            entity.Property(e => e.ContractId).HasColumnName("contract_id");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.PaymentDate).HasColumnName("payment_date");

            entity.HasOne(d => d.Contract).WithMany(p => p.Salarypayments)
                .HasForeignKey(d => d.ContractId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("salarypayments_contract_id_fkey");
        });

        modelBuilder.Entity<Sponsorcontract>(entity =>
        {
            entity.HasKey(e => e.SponsorContractId).HasName("sponsorcontracts_pkey");

            entity.ToTable("sponsorcontracts");

            entity.Property(e => e.SponsorContractId).HasColumnName("sponsor_contract_id");
            entity.Property(e => e.Amount)
                .HasPrecision(10, 2)
                .HasColumnName("amount");
            entity.Property(e => e.ClubId).HasColumnName("club_id");
            entity.Property(e => e.EndDate).HasColumnName("end_date");
            entity.Property(e => e.PartnerId).HasColumnName("partner_id");
            entity.Property(e => e.StartDate).HasColumnName("start_date");
            entity.Property(e => e.Terms).HasColumnName("terms");

            entity.HasOne(d => d.Club).WithMany(p => p.Sponsorcontracts)
                .HasForeignKey(d => d.ClubId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("sponsorcontracts_club_id_fkey");

            entity.HasOne(d => d.Partner).WithMany(p => p.Sponsorcontracts)
                .HasForeignKey(d => d.PartnerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("sponsorcontracts_partner_id_fkey");
        });

        modelBuilder.Entity<Sponsorobligation>(entity =>
        {
            entity.HasKey(e => e.ObligationId).HasName("sponsorobligations_pkey");

            entity.ToTable("sponsorobligations");

            entity.Property(e => e.ObligationId).HasColumnName("obligation_id");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.DueDate).HasColumnName("due_date");
            entity.Property(e => e.FulfillmentDate).HasColumnName("fulfillment_date");
            entity.Property(e => e.Proof).HasColumnName("proof");
            entity.Property(e => e.SponsorContractId).HasColumnName("sponsor_contract_id");
            entity.Property(e => e.StatusId).HasColumnName("status_id");

            entity.HasOne(d => d.SponsorContract).WithMany(p => p.Sponsorobligations)
                .HasForeignKey(d => d.SponsorContractId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("sponsorobligations_sponsor_contract_id_fkey");

            entity.HasOne(d => d.Status).WithMany(p => p.Sponsorobligations)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("sponsorobligations_status_id_fkey");
        });

        modelBuilder.Entity<Sponsorobligationsstatus>(entity =>
        {
            entity.HasKey(e => e.StatusId).HasName("sponsorobligationsstatus_pkey");

            entity.ToTable("sponsorobligationsstatus");

            entity.Property(e => e.StatusId).HasColumnName("status_id");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Sponsorpayment>(entity =>
        {
            entity.HasKey(e => e.PaymentId).HasName("sponsorpayments_pkey");

            entity.ToTable("sponsorpayments");

            entity.Property(e => e.PaymentId).HasColumnName("payment_id");
            entity.Property(e => e.Amount)
                .HasPrecision(10, 2)
                .HasColumnName("amount");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.PaymentDate).HasColumnName("payment_date");
            entity.Property(e => e.SponsorContractId).HasColumnName("sponsor_contract_id");

            entity.HasOne(d => d.SponsorContract).WithMany(p => p.Sponsorpayments)
                .HasForeignKey(d => d.SponsorContractId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("sponsorpayments_sponsor_contract_id_fkey");
        });

        modelBuilder.Entity<Staff>(entity =>
        {
            entity.HasKey(e => e.StaffId).HasName("staff_pkey");

            entity.ToTable("staff");

            entity.HasIndex(e => e.PersonId, "staff_person_id_key").IsUnique();

            entity.HasIndex(e => e.UserId, "staff_user_id_key").IsUnique();

            entity.Property(e => e.StaffId).HasColumnName("staff_id");
            entity.Property(e => e.Department)
                .HasMaxLength(50)
                .HasColumnName("department");
            entity.Property(e => e.HireDate).HasColumnName("hire_date");
            entity.Property(e => e.IsCoach).HasColumnName("is_coach");
            entity.Property(e => e.PersonId).HasColumnName("person_id");
            entity.Property(e => e.Position)
                .HasMaxLength(50)
                .HasColumnName("position");
            entity.Property(e => e.TeamId).HasColumnName("team_id");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.Person).WithOne(p => p.Staff)
                .HasForeignKey<Staff>(d => d.PersonId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("staff_person_id_fkey");

            entity.HasOne(d => d.Team).WithMany(p => p.Staff)
                .HasForeignKey(d => d.TeamId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("staff_team_id_fkey");

            entity.HasOne(d => d.User).WithOne(p => p.Staff)
                .HasForeignKey<Staff>(d => d.UserId)
                .HasConstraintName("staff_user_id_fkey");
        });

        modelBuilder.Entity<Team>(entity =>
        {
            entity.HasKey(e => e.TeamId).HasName("teams_pkey");

            entity.ToTable("teams");

            entity.Property(e => e.TeamId).HasColumnName("team_id");
            entity.Property(e => e.ClubId).HasColumnName("club_id");
            entity.Property(e => e.IsMain).HasColumnName("is_main");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");

            entity.HasOne(d => d.Club).WithMany(p => p.Teams)
                .HasForeignKey(d => d.ClubId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("teams_club_id_fkey");
        });

        modelBuilder.Entity<Ticket>(entity =>
        {
            entity.HasKey(e => e.TicketId).HasName("tickets_pkey");

            entity.ToTable("tickets");

            entity.Property(e => e.TicketId).HasColumnName("ticket_id");
            entity.Property(e => e.MatchId).HasColumnName("match_id");
            entity.Property(e => e.Price)
                .HasPrecision(10, 2)
                .HasColumnName("price");
            entity.Property(e => e.Row).HasColumnName("row");
            entity.Property(e => e.Seat).HasColumnName("seat");
            entity.Property(e => e.Sector)
                .HasMaxLength(10)
                .HasColumnName("sector");
            entity.Property(e => e.StatusId).HasColumnName("status_id");

            entity.HasOne(d => d.Match).WithMany(p => p.Tickets)
                .HasForeignKey(d => d.MatchId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("tickets_match_id_fkey");

            entity.HasOne(d => d.Status).WithMany(p => p.Tickets)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("tickets_status_id_fkey");
        });

        modelBuilder.Entity<Ticketsalepayment>(entity =>
        {
            entity.HasKey(e => e.PaymentId).HasName("ticketsalepayments_pkey");

            entity.ToTable("ticketsalepayments");

            entity.Property(e => e.PaymentId).HasColumnName("payment_id");
            entity.Property(e => e.Amount)
                .HasPrecision(10, 2)
                .HasColumnName("amount");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.PaymentDate).HasColumnName("payment_date");
            entity.Property(e => e.TicketId).HasColumnName("ticket_id");

            entity.HasOne(d => d.Ticket).WithMany(p => p.Ticketsalepayments)
                .HasForeignKey(d => d.TicketId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("ticketsalepayments_ticket_id_fkey");
        });

        modelBuilder.Entity<Ticketsstatus>(entity =>
        {
            entity.HasKey(e => e.StatusId).HasName("ticketsstatus_pkey");

            entity.ToTable("ticketsstatus");

            entity.Property(e => e.StatusId).HasColumnName("status_id");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Training>(entity =>
        {
            entity.HasKey(e => e.TrainingId).HasName("trainings_pkey");

            entity.ToTable("trainings");

            entity.Property(e => e.TrainingId).HasColumnName("training_id");
            entity.Property(e => e.Location)
                .HasMaxLength(100)
                .HasColumnName("location");
            entity.Property(e => e.ResponsibleId).HasColumnName("responsible_id");
            entity.Property(e => e.TeamId).HasColumnName("team_id");
            entity.Property(e => e.TrainingDate).HasColumnName("training_date");
            entity.Property(e => e.TrainingTime).HasColumnName("training_time");
            entity.Property(e => e.TrainingType)
                .HasMaxLength(50)
                .HasColumnName("training_type");

            entity.HasOne(d => d.Responsible).WithMany(p => p.Training)
                .HasForeignKey(d => d.ResponsibleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("trainings_responsible_id_fkey");

            entity.HasOne(d => d.Team).WithMany(p => p.Training)
                .HasForeignKey(d => d.TeamId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("trainings_team_id_fkey");

            entity.HasMany(d => d.Players).WithMany(p => p.Training)
                .UsingEntity<Dictionary<string, object>>(
                    "Trainingparticipant",
                    r => r.HasOne<Player>().WithMany()
                        .HasForeignKey("PlayerId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("trainingparticipants_player_id_fkey"),
                    l => l.HasOne<Training>().WithMany()
                        .HasForeignKey("TrainingId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("trainingparticipants_training_id_fkey"),
                    j =>
                    {
                        j.HasKey("TrainingId", "PlayerId").HasName("trainingparticipants_pkey");
                        j.ToTable("trainingparticipants");
                        j.IndexerProperty<int>("TrainingId").HasColumnName("training_id");
                        j.IndexerProperty<int>("PlayerId").HasColumnName("player_id");
                    });
        });

        modelBuilder.Entity<Transfer>(entity =>
        {
            entity.HasKey(e => e.TransferId).HasName("transfers_pkey");

            entity.ToTable("transfers");

            entity.Property(e => e.TransferId).HasColumnName("transfer_id");
            entity.Property(e => e.FromClubId).HasColumnName("from_club_id");
            entity.Property(e => e.PlayerId).HasColumnName("player_id");
            entity.Property(e => e.StatusId).HasColumnName("status_id");
            entity.Property(e => e.ToClubId).HasColumnName("to_club_id");
            entity.Property(e => e.TransferDate).HasColumnName("transfer_date");
            entity.Property(e => e.TransferValue)
                .HasPrecision(10, 2)
                .HasColumnName("transfer_value");

            entity.HasOne(d => d.FromClub).WithMany(p => p.TransferFromClubs)
                .HasForeignKey(d => d.FromClubId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("transfers_from_club_id_fkey");

            entity.HasOne(d => d.Player).WithMany(p => p.Transfers)
                .HasForeignKey(d => d.PlayerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("transfers_player_id_fkey");

            entity.HasOne(d => d.Status).WithMany(p => p.Transfers)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("transfers_status_id_fkey");

            entity.HasOne(d => d.ToClub).WithMany(p => p.TransferToClubs)
                .HasForeignKey(d => d.ToClubId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("transfers_to_club_id_fkey");
        });

        modelBuilder.Entity<Transferpayment>(entity =>
        {
            entity.HasKey(e => e.PaymentId).HasName("transferpayments_pkey");

            entity.ToTable("transferpayments");

            entity.Property(e => e.PaymentId).HasColumnName("payment_id");
            entity.Property(e => e.Amount)
                .HasPrecision(10, 2)
                .HasColumnName("amount");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.PaymentDate).HasColumnName("payment_date");
            entity.Property(e => e.TransferId).HasColumnName("transfer_id");

            entity.HasOne(d => d.Transfer).WithMany(p => p.Transferpayments)
                .HasForeignKey(d => d.TransferId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("transferpayments_transfer_id_fkey");
        });

        modelBuilder.Entity<Transfersstatus>(entity =>
        {
            entity.HasKey(e => e.StatusId).HasName("transfersstatus_pkey");

            entity.ToTable("transfersstatus");

            entity.Property(e => e.StatusId).HasColumnName("status_id");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Trip>(entity =>
        {
            entity.HasKey(e => e.TripId).HasName("trips_pkey");

            entity.ToTable("trips");

            entity.Property(e => e.TripId).HasColumnName("trip_id");
            entity.Property(e => e.Destination)
                .HasMaxLength(100)
                .HasColumnName("destination");
            entity.Property(e => e.EndDate).HasColumnName("end_date");
            entity.Property(e => e.Notes).HasColumnName("notes");
            entity.Property(e => e.StartDate).HasColumnName("start_date");
            entity.Property(e => e.TeamId).HasColumnName("team_id");
            entity.Property(e => e.TripType)
                .HasMaxLength(20)
                .HasColumnName("trip_type");

            entity.HasOne(d => d.Team).WithMany(p => p.Trips)
                .HasForeignKey(d => d.TeamId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("trips_team_id_fkey");
        });

        modelBuilder.Entity<Tripbooking>(entity =>
        {
            entity.HasKey(e => e.BookingId).HasName("tripbookings_pkey");

            entity.ToTable("tripbookings");

            entity.Property(e => e.BookingId).HasColumnName("booking_id");
            entity.Property(e => e.BookingDate).HasColumnName("booking_date");
            entity.Property(e => e.BookingType)
                .HasMaxLength(20)
                .HasColumnName("booking_type");
            entity.Property(e => e.Cost)
                .HasPrecision(10, 2)
                .HasColumnName("cost");
            entity.Property(e => e.Details).HasColumnName("details");
            entity.Property(e => e.TripId).HasColumnName("trip_id");

            entity.HasOne(d => d.Trip).WithMany(p => p.Tripbookings)
                .HasForeignKey(d => d.TripId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("tripbookings_trip_id_fkey");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("users_pkey");

            entity.ToTable("users");

            entity.HasIndex(e => e.Email, "users_email_key").IsUnique();

            entity.HasIndex(e => e.Username, "users_username_key").IsUnique();

            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .HasColumnName("email");
            entity.Property(e => e.PasswordHash)
                .HasMaxLength(255)
                .HasColumnName("password_hash");
            entity.Property(e => e.RoleId).HasColumnName("role_id");
            entity.Property(e => e.Username)
                .HasMaxLength(50)
                .HasColumnName("username");

            entity.HasOne(d => d.Role).WithMany(p => p.Users)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("users_role_id_fkey");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
