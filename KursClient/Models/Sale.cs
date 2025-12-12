using KyrsAIP.Models;
using System;
using System.Collections.Generic;

namespace KursClient.Models
{

    public partial class Sale
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public int SupplierId { get; set; }
        public int CustomerId { get; set; }
        public int Quantity { get; set; }
        public DateTime SaleDate { get; set; } = DateTime.Now;
        public decimal TotalAmount { get; set; }
        public virtual Product Product { get; set; }
        public virtual Supplier Supplier { get; set; }
        public virtual Customer Customer { get; set; }

    }
}
