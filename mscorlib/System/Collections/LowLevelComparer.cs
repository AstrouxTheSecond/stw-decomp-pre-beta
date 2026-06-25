using System;
using Cpp2IlInjected;

namespace System.Collections
{
	// Token: 0x02000545 RID: 1349
	[Token(Token = "0x2000545")]
	internal sealed class LowLevelComparer : IComparer
	{
		// Token: 0x0600274F RID: 10063 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600274F")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		private LowLevelComparer()
		{
		}

		// Token: 0x06002750 RID: 10064 RVA: 0x000156F0 File Offset: 0x000138F0
		[Token(Token = "0x6002750")]
		[Address(RVA = "0x735CB0", Offset = "0x7350B0", VA = "0x10735CB0", Slot = "4")]
		public int Compare(object a, object b)
		{
			return 0;
		}

		// Token: 0x06002751 RID: 10065 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6002751")]
		[Address(RVA = "0x735D80", Offset = "0x735180", VA = "0x10735D80")]
		static LowLevelComparer()
		{
		}

		// Token: 0x0400173D RID: 5949
		[Token(Token = "0x400173D")]
		internal static readonly LowLevelComparer Default;
	}
}
