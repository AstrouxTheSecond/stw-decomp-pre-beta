using System;
using Cpp2IlInjected;

namespace System.ComponentModel
{
	/// <summary>Specifies the browsable state of a property or method from within an editor.</summary>
	// Token: 0x020000DB RID: 219
	[Token(Token = "0x20000DB")]
	public enum EditorBrowsableState
	{
		/// <summary>The property or method is always browsable from within an editor.</summary>
		// Token: 0x0400036A RID: 874
		[Token(Token = "0x400036A")]
		Always,
		/// <summary>The property or method is never browsable from within an editor.</summary>
		// Token: 0x0400036B RID: 875
		[Token(Token = "0x400036B")]
		Never,
		/// <summary>The property or method is a feature that only advanced users should see. An editor can either show or hide such properties.</summary>
		// Token: 0x0400036C RID: 876
		[Token(Token = "0x400036C")]
		Advanced
	}
}
