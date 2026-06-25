using System;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	/// <summary>Specifies the user-defined tag that is placed on fields of user-defined types that are passed as <see cref="T:System.Diagnostics.Tracing.EventSource" /> payloads through the <see cref="T:System.Diagnostics.Tracing.EventFieldAttribute" />.</summary>
	// Token: 0x020005D5 RID: 1493
	[Token(Token = "0x20005D5")]
	[Flags]
	public enum EventFieldTags
	{
		/// <summary>Specifies no tag and is equal to zero.</summary>
		// Token: 0x0400186B RID: 6251
		[Token(Token = "0x400186B")]
		None = 0
	}
}
