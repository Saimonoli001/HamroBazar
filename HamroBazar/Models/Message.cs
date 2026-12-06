using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace HamroBazar.Models;

[Index("ConversationId", "SentAt", Name = "IX_Messages_ConversationID_SentAt")]
public partial class Message
{
    [Key]
    [Column("MessageID")]
    public int MessageId { get; set; }

    [Column("ConversationID")]
    public int ConversationId { get; set; }

    [Column("SenderUserID")]
    public int SenderUserId { get; set; }

    [StringLength(2000)]
    public string MessageText { get; set; } = null!;

    public DateTime SentAt { get; set; }

    public bool IsRead { get; set; }

    [ForeignKey("ConversationId")]
    [InverseProperty("Messages")]
    public virtual Conversation Conversation { get; set; } = null!;

    [ForeignKey("SenderUserId")]
    [InverseProperty("Messages")]
    public virtual User SenderUser { get; set; } = null!;
}
