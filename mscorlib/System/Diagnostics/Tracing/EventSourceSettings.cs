using System;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	/// <summary>Specifies configuration options for an event source.</summary>
	// Token: 0x0200062E RID: 1582
	[Token(Token = "0x200062E")]
	[Flags]
	public enum EventSourceSettings
	{
		/// <summary>None of the special configuration options are enabled.</summary>
		// Token: 0x04001956 RID: 6486
		[Token(Token = "0x4001956")]
		Default = 0,
		/// <summary>The event source throws an exception when an error occurs.</summary>
		// Token: 0x04001957 RID: 6487
		[Token(Token = "0x4001957")]
		ThrowOnEventWriteErrors = 1,
		/// <summary>The ETW listener should use a manifest-based format when raising events. Setting this option is a directive to the ETW listener should use manifest-based format when raising events. This is the default option when defining a type derived from <see cref="T:System.Diagnostics.Tracing.EventSource" /> using one of the protected <see cref="T:System.Diagnostics.Tracing.EventSource" /> constructors.</summary>
		// Token: 0x04001958 RID: 6488
		[Token(Token = "0x4001958")]
		EtwManifestEventFormat = 4,
		/// <summary>The ETW listener should use self-describing event format. This is the default option when creating a new instance of the <see cref="T:System.Diagnostics.Tracing.EventSource" /> using one of the public <see cref="T:System.Diagnostics.Tracing.EventSource" /> constructors.</summary>
		// Token: 0x04001959 RID: 6489
		[Token(Token = "0x4001959")]
		EtwSelfDescribingEventFormat = 8
	}
}
