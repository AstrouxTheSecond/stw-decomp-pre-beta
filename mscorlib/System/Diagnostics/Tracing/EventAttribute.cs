using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	/// <summary>Specifies additional event schema information for an event.</summary>
	// Token: 0x02000634 RID: 1588
	[Token(Token = "0x2000634")]
	public sealed class EventAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Diagnostics.Tracing.EventAttribute" /> class with the specified event identifier.</summary>
		/// <param name="eventId">The event identifier for the event.</param>
		// Token: 0x06002D68 RID: 11624 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002D68")]
		[Address(RVA = "0x4262B0", Offset = "0x4256B0", VA = "0x104262B0")]
		public EventAttribute(int eventId)
		{
		}

		/// <summary>Gets or sets the identifier for the event.</summary>
		/// <returns>The event identifier. This value should be between 0 and 65535.</returns>
		// Token: 0x170006E3 RID: 1763
		// (get) Token: 0x06002D69 RID: 11625 RVA: 0x00017AD8 File Offset: 0x00015CD8
		// (set) Token: 0x06002D6A RID: 11626 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170006E3")]
		public int EventId
		{
			[Token(Token = "0x6002D69")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			[CompilerGenerated]
			get
			{
				return 0;
			}
			[Token(Token = "0x6002D6A")]
			[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
			[CompilerGenerated]
			private set
			{
			}
		}

		/// <summary>Gets or sets the level for the event.</summary>
		/// <returns>One of the enumeration values that specifies the level for the event.</returns>
		// Token: 0x170006E4 RID: 1764
		// (get) Token: 0x06002D6B RID: 11627 RVA: 0x00017AF0 File Offset: 0x00015CF0
		// (set) Token: 0x06002D6C RID: 11628 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170006E4")]
		public EventLevel Level
		{
			[Token(Token = "0x6002D6B")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			[CompilerGenerated]
			get
			{
				return EventLevel.LogAlways;
			}
			[Token(Token = "0x6002D6C")]
			[Address(RVA = "0x1AC430", Offset = "0x1AB830", VA = "0x101AC430")]
			[CompilerGenerated]
			set
			{
			}
		}

		/// <summary>Gets or sets the keywords for the event.</summary>
		/// <returns>A bitwise combination of the enumeration values.</returns>
		// Token: 0x170006E5 RID: 1765
		// (get) Token: 0x06002D6D RID: 11629 RVA: 0x00017B08 File Offset: 0x00015D08
		[Token(Token = "0x170006E5")]
		public EventKeywords Keywords
		{
			[Token(Token = "0x6002D6D")]
			[Address(RVA = "0x368E60", Offset = "0x368260", VA = "0x10368E60")]
			[CompilerGenerated]
			get
			{
				return EventKeywords.None;
			}
		}

		/// <summary>Gets or sets the operation code for the event.</summary>
		/// <returns>One of the enumeration values that specifies the operation code.</returns>
		// Token: 0x170006E6 RID: 1766
		// (get) Token: 0x06002D6E RID: 11630 RVA: 0x00017B20 File Offset: 0x00015D20
		// (set) Token: 0x06002D6F RID: 11631 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170006E6")]
		public EventOpcode Opcode
		{
			[Token(Token = "0x6002D6E")]
			[Address(RVA = "0x1CA1B0", Offset = "0x1C95B0", VA = "0x101CA1B0")]
			get
			{
				return EventOpcode.Info;
			}
			[Token(Token = "0x6002D6F")]
			[Address(RVA = "0x4262F0", Offset = "0x4256F0", VA = "0x104262F0")]
			set
			{
			}
		}

		// Token: 0x170006E7 RID: 1767
		// (get) Token: 0x06002D70 RID: 11632 RVA: 0x00017B38 File Offset: 0x00015D38
		[Token(Token = "0x170006E7")]
		internal bool IsOpcodeSet
		{
			[Token(Token = "0x6002D70")]
			[Address(RVA = "0x4262E0", Offset = "0x4256E0", VA = "0x104262E0")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets or sets the task for the event.</summary>
		/// <returns>The task for the event.</returns>
		// Token: 0x170006E8 RID: 1768
		// (get) Token: 0x06002D71 RID: 11633 RVA: 0x00017B50 File Offset: 0x00015D50
		// (set) Token: 0x06002D72 RID: 11634 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170006E8")]
		public EventTask Task
		{
			[Token(Token = "0x6002D71")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
			[CompilerGenerated]
			get
			{
				return EventTask.None;
			}
			[Token(Token = "0x6002D72")]
			[Address(RVA = "0x211350", Offset = "0x210750", VA = "0x10211350")]
			[CompilerGenerated]
			set
			{
			}
		}

		/// <summary>Gets or sets the version of the event.</summary>
		/// <returns>The version of the event.</returns>
		// Token: 0x170006E9 RID: 1769
		// (get) Token: 0x06002D73 RID: 11635 RVA: 0x00017B68 File Offset: 0x00015D68
		[Token(Token = "0x170006E9")]
		public byte Version
		{
			[Token(Token = "0x6002D73")]
			[Address(RVA = "0x3922C0", Offset = "0x3916C0", VA = "0x103922C0")]
			[CompilerGenerated]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets or sets the message for the event.</summary>
		/// <returns>The message for the event.</returns>
		// Token: 0x170006EA RID: 1770
		// (get) Token: 0x06002D74 RID: 11636 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x06002D75 RID: 11637 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170006EA")]
		public string Message
		{
			[Token(Token = "0x6002D74")]
			[Address(RVA = "0x1A9270", Offset = "0x1A8670", VA = "0x101A9270")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x6002D75")]
			[Address(RVA = "0x1AC420", Offset = "0x1AB820", VA = "0x101AC420")]
			[CompilerGenerated]
			set
			{
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Diagnostics.Tracing.EventTags" /> value for this <see cref="T:System.Diagnostics.Tracing.EventAttribute" /> object. An event tag is a user-defined value that is passed through when the event is logged.</summary>
		/// <returns>The <see cref="T:System.Diagnostics.Tracing.EventTags" /> value for this <see cref="T:System.Diagnostics.Tracing.EventAttribute" /> object. An event tag is a user-defined value that is passed through when the event is logged.</returns>
		// Token: 0x170006EB RID: 1771
		// (get) Token: 0x06002D76 RID: 11638 RVA: 0x00017B80 File Offset: 0x00015D80
		[Token(Token = "0x170006EB")]
		public EventTags Tags
		{
			[Token(Token = "0x6002D76")]
			[Address(RVA = "0x1A90D0", Offset = "0x1A84D0", VA = "0x101A90D0")]
			[CompilerGenerated]
			get
			{
				return EventTags.None;
			}
		}

		/// <summary>Specifies the behavior of the start and stop events of an activity. An activity is the region of time in an app between the start and the stop.</summary>
		/// <returns>Returns <see cref="T:System.Diagnostics.Tracing.EventActivityOptions" />.</returns>
		// Token: 0x170006EC RID: 1772
		// (get) Token: 0x06002D77 RID: 11639 RVA: 0x00017B98 File Offset: 0x00015D98
		// (set) Token: 0x06002D78 RID: 11640 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170006EC")]
		public EventActivityOptions ActivityOptions
		{
			[Token(Token = "0x6002D77")]
			[Address(RVA = "0x1F0220", Offset = "0x1EF620", VA = "0x101F0220")]
			[CompilerGenerated]
			get
			{
				return EventActivityOptions.None;
			}
			[Token(Token = "0x6002D78")]
			[Address(RVA = "0x2C1E10", Offset = "0x2C1210", VA = "0x102C1E10")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x04001979 RID: 6521
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001979")]
		[CompilerGenerated]
		private int <EventId>k__BackingField;

		// Token: 0x0400197A RID: 6522
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400197A")]
		[CompilerGenerated]
		private EventLevel <Level>k__BackingField;

		// Token: 0x0400197B RID: 6523
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400197B")]
		[CompilerGenerated]
		private EventKeywords <Keywords>k__BackingField;

		// Token: 0x0400197C RID: 6524
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400197C")]
		[CompilerGenerated]
		private EventTask <Task>k__BackingField;

		// Token: 0x0400197D RID: 6525
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400197D")]
		[CompilerGenerated]
		private byte <Version>k__BackingField;

		// Token: 0x0400197E RID: 6526
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400197E")]
		[CompilerGenerated]
		private string <Message>k__BackingField;

		// Token: 0x0400197F RID: 6527
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400197F")]
		[CompilerGenerated]
		private EventTags <Tags>k__BackingField;

		// Token: 0x04001980 RID: 6528
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4001980")]
		[CompilerGenerated]
		private EventActivityOptions <ActivityOptions>k__BackingField;

		// Token: 0x04001981 RID: 6529
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4001981")]
		private EventOpcode m_opcode;

		// Token: 0x04001982 RID: 6530
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4001982")]
		private bool m_opcodeSet;
	}
}
