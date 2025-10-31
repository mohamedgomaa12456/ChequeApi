using System;

namespace ChequeApi.Models
{
    public partial class Cheque
    {
        public int Id { get; set; }

        public string? PayeeName { get; set; }

        public DateOnly ChequeDate { get; set; }

        public bool? FirstBenifite { get; set; } = false;

        public string? ChequePurpose { get; set; }

        public decimal AmountNumeric { get; set; }

        public string AmountText { get; set; } = null!;

        public DateTime? CreatedAt { get; set; }

        public string? BankType { get; set; }

        public bool? ClosingCheque { get; set; }

        // ✅ الأعمدة الجديدة
        public string? UserName { get; set; }
        public string? Notes { get; set; }
    }
}
