using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace _02.BulkImport.Models;

/// <summary>
/// Entity representing an offer record from the CSV file.
/// Matches the CSV structure: offerId;monthlyFee;newContractsForMonth;sameContractsForMonth;CancelledContractsForMonth
/// </summary>
[Table("offers")]
public class OfferEntity
{
    [Key]
    [Column("offerId")]
    public int OfferId { get; set; }

    [Column("monthlyFee")]
    public decimal MonthlyFee { get; set; }

    [Column("newContractsForMonth")]
    public int NewContractsForMonth { get; set; }

    [Column("sameContractsForMonth")]
    public int SameContractsForMonth { get; set; }

    [Column("CancelledContractsForMonth")]
    public int CancelledContractsForMonth { get; set; }
}

