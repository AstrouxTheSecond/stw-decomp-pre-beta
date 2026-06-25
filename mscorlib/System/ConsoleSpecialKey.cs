using System;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Specifies combinations of modifier and console keys that can interrupt the current process.</summary>
	// Token: 0x020000C5 RID: 197
	[Token(Token = "0x20000C5")]
	[Serializable]
	public enum ConsoleSpecialKey
	{
		/// <summary>The <see cref="F:System.ConsoleModifiers.Control" /> modifier key plus the <see cref="F:System.ConsoleKey.C" /> console key.</summary>
		// Token: 0x040002CC RID: 716
		[Token(Token = "0x40002CC")]
		ControlC,
		/// <summary>The <see cref="F:System.ConsoleModifiers.Control" /> modifier key plus the BREAK console key.</summary>
		// Token: 0x040002CD RID: 717
		[Token(Token = "0x40002CD")]
		ControlBreak
	}
}
