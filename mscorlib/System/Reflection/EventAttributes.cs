using System;
using Cpp2IlInjected;

namespace System.Reflection
{
	/// <summary>Specifies the attributes of an event.</summary>
	// Token: 0x02000210 RID: 528
	[Token(Token = "0x2000210")]
	[Flags]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x6E50", Offset = "0x6250")]
	[Serializable]
	public enum EventAttributes
	{
		/// <summary>Specifies that the event has no attributes.</summary>
		// Token: 0x04000A20 RID: 2592
		[Token(Token = "0x4000A20")]
		None = 0,
		/// <summary>Specifies that the event is special in a way described by the name.</summary>
		// Token: 0x04000A21 RID: 2593
		[Token(Token = "0x4000A21")]
		SpecialName = 512,
		/// <summary>Specifies a reserved flag for common language runtime use only.</summary>
		// Token: 0x04000A22 RID: 2594
		[Token(Token = "0x4000A22")]
		ReservedMask = 1024,
		/// <summary>Specifies that the common language runtime should check name encoding.</summary>
		// Token: 0x04000A23 RID: 2595
		[Token(Token = "0x4000A23")]
		RTSpecialName = 1024
	}
}
