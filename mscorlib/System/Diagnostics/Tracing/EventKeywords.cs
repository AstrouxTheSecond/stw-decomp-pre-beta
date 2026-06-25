using System;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	/// <summary>Defines the standard keywords that apply to events.</summary>
	// Token: 0x0200064B RID: 1611
	[Token(Token = "0x200064B")]
	[Flags]
	public enum EventKeywords : long
	{
		/// <summary>No filtering on keywords is performed when the event is published.</summary>
		// Token: 0x040019E3 RID: 6627
		[Token(Token = "0x40019E3")]
		None = 0L,
		/// <summary>All the bits are set to 1, representing every possible group of events.</summary>
		// Token: 0x040019E4 RID: 6628
		[Token(Token = "0x40019E4")]
		All = -1L,
		/// <summary>Attached to all Microsoft telemetry events.</summary>
		// Token: 0x040019E5 RID: 6629
		[Token(Token = "0x40019E5")]
		MicrosoftTelemetry = 562949953421312L,
		/// <summary>Attached to all Windows Diagnostics Infrastructure (WDI) context events.</summary>
		// Token: 0x040019E6 RID: 6630
		[Token(Token = "0x40019E6")]
		WdiContext = 562949953421312L,
		/// <summary>Attached to all Windows Diagnostics Infrastructure (WDI) diagnostic events.</summary>
		// Token: 0x040019E7 RID: 6631
		[Token(Token = "0x40019E7")]
		WdiDiagnostic = 1125899906842624L,
		/// <summary>Attached to all Service Quality Mechanism (SQM) events.</summary>
		// Token: 0x040019E8 RID: 6632
		[Token(Token = "0x40019E8")]
		Sqm = 2251799813685248L,
		/// <summary>Attached to all failed security audit events. Use this keyword only  for events in the security log.</summary>
		// Token: 0x040019E9 RID: 6633
		[Token(Token = "0x40019E9")]
		AuditFailure = 4503599627370496L,
		/// <summary>Attached to all successful security audit events. Use this keyword only for events in the security log.</summary>
		// Token: 0x040019EA RID: 6634
		[Token(Token = "0x40019EA")]
		AuditSuccess = 9007199254740992L,
		/// <summary>Attached to transfer events where the related activity ID (correlation ID) is a computed value and is not guaranteed to be unique (that is, it is not a real GUID).</summary>
		// Token: 0x040019EB RID: 6635
		[Token(Token = "0x40019EB")]
		CorrelationHint = 4503599627370496L,
		/// <summary>Attached to events that are raised by using the <see langword="RaiseEvent" /> function.</summary>
		// Token: 0x040019EC RID: 6636
		[Token(Token = "0x40019EC")]
		EventLogClassic = 36028797018963968L
	}
}
