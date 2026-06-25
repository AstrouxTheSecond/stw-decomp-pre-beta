using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x0200016C RID: 364
	[Token(Token = "0x200016C")]
	internal class LocatedActiveAxis : ActiveAxis
	{
		// Token: 0x17000418 RID: 1048
		// (get) Token: 0x06000F5C RID: 3932 RVA: 0x00007530 File Offset: 0x00005730
		[Token(Token = "0x17000418")]
		internal int Column
		{
			[Token(Token = "0x6000F5C")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000F5D RID: 3933 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000F5D")]
		[Address(RVA = "0x1CA430", Offset = "0x1C9830", VA = "0x101CA430")]
		internal LocatedActiveAxis(Asttree astfield, KeySequence ks, int column)
		{
		}

		// Token: 0x06000F5E RID: 3934 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000F5E")]
		[Address(RVA = "0x1CA410", Offset = "0x1C9810", VA = "0x101CA410")]
		internal void Reactivate(KeySequence ks)
		{
		}

		// Token: 0x040007E5 RID: 2021
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40007E5")]
		private int column;

		// Token: 0x040007E6 RID: 2022
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40007E6")]
		internal bool isMatched;

		// Token: 0x040007E7 RID: 2023
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40007E7")]
		internal KeySequence Ks;
	}
}
