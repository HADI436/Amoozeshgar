using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using Common.Domain;

namespace TicketModule.Data.Entities
{
     class Ticket : BaseEntity
     {
         [MaxLength(100)]
         public string OwnerName { get; set; }
         public Guid UserId { get; set; }
         [MaxLength(100)]
         public string Title { get; set; }
         public string Text { get; set; }
         [MaxLength(11)]
         public string PhoneNumber { get; set; }
         public TicketStatus TicketStatus { get; set; }
         public List<TicketMessage> Messages { get; set; }
     }
     class TicketMessage : BaseEntity
     {
        [MaxLength(100)]
        public string UserName { get; set; }
        public string Text { get; set; }
        public Guid UserId { get; set; }
        public Guid TicketId { get; set; }
        public Ticket Ticket { get; set; } 
    }
     public enum TicketStatus
     {
        Pending,
        Closed,
        Answered
     }
}
