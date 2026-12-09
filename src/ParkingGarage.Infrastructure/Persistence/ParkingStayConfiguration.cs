using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ParkingGarage.Domain;

namespace ParkingGarage.Infrastructure.Persistence;

public sealed class ParkingStayConfiguration : IEntityTypeConfiguration<ParkingStay>
{
    public void Configure(EntityTypeBuilder<ParkingStay> builder)
    {
        builder.ToTable("parking_stays", table =>
            table.HasCheckConstraint("ck_parking_stays_left_after_entered", "left_at IS NULL OR left_at >= entered_at"));

        builder.HasKey(stay => stay.Id);

        builder.Property(stay => stay.Id)
            .HasColumnName("id")
            .ValueGeneratedNever();

        builder.Property(stay => stay.LicensePlate)
            .HasColumnName("license_plate")
            .HasMaxLength(LicensePlateFormat.MaxLength)
            .IsRequired();

        builder.Property(stay => stay.EnteredAt)
            .HasColumnName("entered_at")
            .IsRequired();

        builder.Property(stay => stay.LeftAt)
            .HasColumnName("left_at");

        builder.Property(stay => stay.Fee)
            .HasColumnName("fee")
            .HasPrecision(10, 2);

        builder.Ignore(stay => stay.IsInside);

        builder.HasIndex(stay => stay.EnteredAt)
            .HasDatabaseName("ix_parking_stays_entered_at");

        builder.HasIndex(stay => stay.LicensePlate)
            .IsUnique()
            .HasFilter("left_at IS NULL")
            .HasDatabaseName("ux_parking_stays_open_license_plate");
    }
}
