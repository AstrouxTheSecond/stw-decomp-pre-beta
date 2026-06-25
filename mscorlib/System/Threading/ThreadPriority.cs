using System;
using Cpp2IlInjected;

namespace System.Threading
{
	/// <summary>Specifies the scheduling priority of a <see cref="T:System.Threading.Thread" />.</summary>
	// Token: 0x02000332 RID: 818
	[Token(Token = "0x2000332")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public enum ThreadPriority
	{
		/// <summary>The <see cref="T:System.Threading.Thread" /> can be scheduled after threads with any other priority.</summary>
		// Token: 0x04000FE4 RID: 4068
		[Token(Token = "0x4000FE4")]
		Lowest,
		/// <summary>The <see cref="T:System.Threading.Thread" /> can be scheduled after threads with <see langword="Normal" /> priority and before those with <see langword="Lowest" /> priority.</summary>
		// Token: 0x04000FE5 RID: 4069
		[Token(Token = "0x4000FE5")]
		BelowNormal,
		/// <summary>The <see cref="T:System.Threading.Thread" /> can be scheduled after threads with <see langword="AboveNormal" /> priority and before those with <see langword="BelowNormal" /> priority. Threads have <see langword="Normal" /> priority by default.</summary>
		// Token: 0x04000FE6 RID: 4070
		[Token(Token = "0x4000FE6")]
		Normal,
		/// <summary>The <see cref="T:System.Threading.Thread" /> can be scheduled after threads with <see langword="Highest" /> priority and before those with <see langword="Normal" /> priority.</summary>
		// Token: 0x04000FE7 RID: 4071
		[Token(Token = "0x4000FE7")]
		AboveNormal,
		/// <summary>The <see cref="T:System.Threading.Thread" /> can be scheduled before threads with any other priority.</summary>
		// Token: 0x04000FE8 RID: 4072
		[Token(Token = "0x4000FE8")]
		Highest
	}
}
