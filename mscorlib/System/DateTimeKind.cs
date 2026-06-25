using System;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Specifies whether a <see cref="T:System.DateTime" /> object represents a local time, a Coordinated Universal Time (UTC), or is not specified as either local time or UTC.</summary>
	// Token: 0x020000CB RID: 203
	[Token(Token = "0x20000CB")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public enum DateTimeKind
	{
		/// <summary>The time represented is not specified as either local time or Coordinated Universal Time (UTC).</summary>
		// Token: 0x04000303 RID: 771
		[Token(Token = "0x4000303")]
		Unspecified,
		/// <summary>The time represented is UTC.</summary>
		// Token: 0x04000304 RID: 772
		[Token(Token = "0x4000304")]
		Utc,
		/// <summary>The time represented is local time.</summary>
		// Token: 0x04000305 RID: 773
		[Token(Token = "0x4000305")]
		Local
	}
}
