namespace MiniAppAPi.Entities
{
    
        public class Ticket
        {
            public int TicketId { get; set; }
            public int EventId { get; set; }
            public string Type { get; set; } = string.Empty;
            public decimal Price { get; set; }
            public int QuantityAvailable { get; set; }

            public Event Event { get; set; } = null!;
        }
    
}
