using System;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Represents the SHIFT, ALT, and CTRL modifier keys on a keyboard.</summary>
	// Token: 0x020000C4 RID: 196
	[Token(Token = "0x20000C4")]
	[Flags]
	[Serializable]
	public enum ConsoleModifiers
	{
		/// <summary>The left or right ALT modifier key.</summary>
		// Token: 0x040002C8 RID: 712
		[Token(Token = "0x40002C8")]
		Alt = 1,
		/// <summary>The left or right SHIFT modifier key.</summary>
		// Token: 0x040002C9 RID: 713
		[Token(Token = "0x40002C9")]
		Shift = 2,
		/// <summary>The left or right CTRL modifier key.</summary>
		// Token: 0x040002CA RID: 714
		[Token(Token = "0x40002CA")]
		Control = 4
	}
}
