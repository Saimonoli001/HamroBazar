using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace HamroBazar.Models;

[Index("BuyerId", "FarmerId", Name = "UQ_Conversations_Buyer_Farmer", IsUnique = true)]
public partial class Conversation
{
    [Key]
    [Column("ConversationID")]
    public int ConversationId { get; set; }

    [Column("BuyerID")]
    public int BuyerId { get; set; }

    [Column("FarmerID")]
    public int FarmerId { get; set; }

    public DateTime CreatedAt { get; set; }

    [ForeignKey("BuyerId")]
    [InverseProperty("Conversations")]
    public virtual BuyerProfile Buyer { get; set; } = null!;

    [ForeignKey("FarmerId")]
    [InverseProperty("Conversations")]
    public virtual FarmerProfile Farmer { get; set; } = null!;

    [InverseProperty("Conversation")]
    public virtual ICollection<Message> Messages { get; set; } = new List<Message>();
}
