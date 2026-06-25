using System;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	/// <summary>Specifies the tracking of activity start and stop events. You should only use the lower 24 bits. For more information, see <see cref="T:System.Diagnostics.Tracing.EventSourceOptions" /> and <see cref="M:System.Diagnostics.Tracing.EventSource.Write(System.String,System.Diagnostics.Tracing.EventSourceOptions)" />.</summary>
	// Token: 0x0200061A RID: 1562
	[Token(Token = "0x200061A")]
	[Flags]
	public enum EventTags
	{
		/// <summary>Specifies no tag and is equal to zero.</summary>
		// Token: 0x040018F6 RID: 6390
		[Token(Token = "0x40018F6")]
		None = 0
	}
}
