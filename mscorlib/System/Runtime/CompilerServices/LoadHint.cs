using System;
using Cpp2IlInjected;

namespace System.Runtime.CompilerServices
{
	/// <summary>Specifies the preferred default binding for a dependent assembly.</summary>
	// Token: 0x020004FC RID: 1276
	[Token(Token = "0x20004FC")]
	[Serializable]
	public enum LoadHint
	{
		/// <summary>No preference specified.</summary>
		// Token: 0x04001680 RID: 5760
		[Token(Token = "0x4001680")]
		Default,
		/// <summary>The dependency is always loaded.</summary>
		// Token: 0x04001681 RID: 5761
		[Token(Token = "0x4001681")]
		Always,
		/// <summary>The dependency is sometimes loaded.</summary>
		// Token: 0x04001682 RID: 5762
		[Token(Token = "0x4001682")]
		Sometimes
	}
}
