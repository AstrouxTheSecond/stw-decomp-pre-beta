using System;
using Cpp2IlInjected;

namespace System.Diagnostics
{
	/// <summary>Specifies what messages to output for the <see cref="T:System.Diagnostics.Debug" />, <see cref="T:System.Diagnostics.Trace" /> and <see cref="T:System.Diagnostics.TraceSwitch" /> classes.</summary>
	// Token: 0x020000B5 RID: 181
	[Token(Token = "0x20000B5")]
	public enum TraceLevel
	{
		/// <summary>Output no tracing and debugging messages.</summary>
		// Token: 0x04000322 RID: 802
		[Token(Token = "0x4000322")]
		Off,
		/// <summary>Output error-handling messages.</summary>
		// Token: 0x04000323 RID: 803
		[Token(Token = "0x4000323")]
		Error,
		/// <summary>Output warnings and error-handling messages.</summary>
		// Token: 0x04000324 RID: 804
		[Token(Token = "0x4000324")]
		Warning,
		/// <summary>Output informational messages, warnings, and error-handling messages.</summary>
		// Token: 0x04000325 RID: 805
		[Token(Token = "0x4000325")]
		Info,
		/// <summary>Output all debugging and tracing messages.</summary>
		// Token: 0x04000326 RID: 806
		[Token(Token = "0x4000326")]
		Verbose
	}
}
