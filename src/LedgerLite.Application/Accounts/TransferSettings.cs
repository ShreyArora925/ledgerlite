using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace LedgerLite.Application.Accounts
{
    public class TransferSettings
    {
        public const string SectionName = "Transfers";
        [Range(0.01, 1000000.00)]
        public decimal MaxAmount { get; set; }
    }
}
