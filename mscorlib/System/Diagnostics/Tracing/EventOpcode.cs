using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	/// <summary>Defines the standard operation codes that the event source attaches to events.</summary>
	// Token: 0x02000649 RID: 1609
	[Token(Token = "0x2000649")]
	[FriendAccessAllowed]
	public enum EventOpcode
	{
		/// <summary>An informational event.</summary>
		// Token: 0x040019D1 RID: 6609
		[Token(Token = "0x40019D1")]
		Info,
		/// <summary>An event that is published when an application starts a new transaction or activity. This operation code can be embedded within another transaction or activity when multiple events that have the <see cref="F:System.Diagnostics.Tracing.EventOpcode.Start" /> code follow each other without an intervening event that has a <see cref="F:System.Diagnostics.Tracing.EventOpcode.Stop" /> code.</summary>
		// Token: 0x040019D2 RID: 6610
		[Token(Token = "0x40019D2")]
		Start,
		/// <summary>An event that is published when an activity or a transaction in an application ends. The event corresponds to the last unpaired event that has a <see cref="F:System.Diagnostics.Tracing.EventOpcode.Start" /> operation code.</summary>
		// Token: 0x040019D3 RID: 6611
		[Token(Token = "0x40019D3")]
		Stop,
		/// <summary>A trace collection start event.</summary>
		// Token: 0x040019D4 RID: 6612
		[Token(Token = "0x40019D4")]
		DataCollectionStart,
		/// <summary>A trace collection stop event.</summary>
		// Token: 0x040019D5 RID: 6613
		[Token(Token = "0x40019D5")]
		DataCollectionStop,
		/// <summary>An extension event.</summary>
		// Token: 0x040019D6 RID: 6614
		[Token(Token = "0x40019D6")]
		Extension,
		/// <summary>An event that is published after an activity in an application replies to an event.</summary>
		// Token: 0x040019D7 RID: 6615
		[Token(Token = "0x40019D7")]
		Reply,
		/// <summary>An event that is published after an activity in an application resumes from a suspended state. The event should follow an event that has the <see cref="F:System.Diagnostics.Tracing.EventOpcode.Suspend" /> operation code.</summary>
		// Token: 0x040019D8 RID: 6616
		[Token(Token = "0x40019D8")]
		Resume,
		/// <summary>An event that is published when an activity in an application is suspended.</summary>
		// Token: 0x040019D9 RID: 6617
		[Token(Token = "0x40019D9")]
		Suspend,
		/// <summary>An event that is published when one activity in an application transfers data or system resources to another activity.</summary>
		// Token: 0x040019DA RID: 6618
		[Token(Token = "0x40019DA")]
		Send,
		/// <summary>An event that is published when one activity in an application receives data.</summary>
		// Token: 0x040019DB RID: 6619
		[Token(Token = "0x40019DB")]
		Receive = 240
	}
}
