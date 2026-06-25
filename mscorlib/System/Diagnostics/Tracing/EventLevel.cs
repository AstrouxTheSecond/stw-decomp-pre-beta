using System;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	/// <summary>Identifies the level of an event.</summary>
	// Token: 0x02000647 RID: 1607
	[Token(Token = "0x2000647")]
	public enum EventLevel
	{
		/// <summary>No level filtering is done on the event.</summary>
		// Token: 0x040019C8 RID: 6600
		[Token(Token = "0x40019C8")]
		LogAlways,
		/// <summary>This level corresponds to a critical error, which is a serious error that has caused a major failure.</summary>
		// Token: 0x040019C9 RID: 6601
		[Token(Token = "0x40019C9")]
		Critical,
		/// <summary>This level adds standard errors that signify a problem.</summary>
		// Token: 0x040019CA RID: 6602
		[Token(Token = "0x40019CA")]
		Error,
		/// <summary>This level adds warning events (for example, events that are published because a disk is nearing full capacity).</summary>
		// Token: 0x040019CB RID: 6603
		[Token(Token = "0x40019CB")]
		Warning,
		/// <summary>This level adds informational events or messages that are not errors. These events can help trace the progress or state of an application.</summary>
		// Token: 0x040019CC RID: 6604
		[Token(Token = "0x40019CC")]
		Informational,
		/// <summary>This level adds lengthy events or messages. It causes all events to be logged.</summary>
		// Token: 0x040019CD RID: 6605
		[Token(Token = "0x40019CD")]
		Verbose
	}
}
