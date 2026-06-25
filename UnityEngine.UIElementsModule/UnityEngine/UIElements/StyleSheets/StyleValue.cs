using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;

namespace UnityEngine.UIElements.StyleSheets
{
	// Token: 0x02000099 RID: 153
	[Token(Token = "0x2000099")]
	[Attribute(Name = "DebuggerDisplayAttribute", RVA = "0x2A980", Offset = "0x29D80")]
	[StructLayout(2)]
	internal struct StyleValue
	{
		// Token: 0x060002E4 RID: 740 RVA: 0x00003390 File Offset: 0x00001590
		[Token(Token = "0x60002E4")]
		[Address(RVA = "0x377AD0", Offset = "0x376ED0", VA = "0x10377AD0")]
		public static StyleValue Create(StylePropertyID id)
		{
			return default(StyleValue);
		}

		// Token: 0x060002E5 RID: 741 RVA: 0x000033A8 File Offset: 0x000015A8
		[Token(Token = "0x60002E5")]
		[Address(RVA = "0x377A60", Offset = "0x376E60", VA = "0x10377A60")]
		public static StyleValue Create(StylePropertyID id, StyleKeyword keyword)
		{
			return default(StyleValue);
		}

		// Token: 0x060002E6 RID: 742 RVA: 0x000033C0 File Offset: 0x000015C0
		[Token(Token = "0x60002E6")]
		[Address(RVA = "0x377AA0", Offset = "0x376EA0", VA = "0x10377AA0")]
		public static StyleValue Create(StylePropertyID id, float number)
		{
			return default(StyleValue);
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x000033D8 File Offset: 0x000015D8
		[Token(Token = "0x60002E7")]
		[Address(RVA = "0x377B40", Offset = "0x376F40", VA = "0x10377B40")]
		public static StyleValue Create(StylePropertyID id, int number)
		{
			return default(StyleValue);
		}

		// Token: 0x060002E8 RID: 744 RVA: 0x000033F0 File Offset: 0x000015F0
		[Token(Token = "0x60002E8")]
		[Address(RVA = "0x377B00", Offset = "0x376F00", VA = "0x10377B00")]
		public static StyleValue Create(StylePropertyID id, Color color)
		{
			return default(StyleValue);
		}

		// Token: 0x04000169 RID: 361
		[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000169")]
		public StylePropertyID id;

		// Token: 0x0400016A RID: 362
		[Cpp2IlInjected.FieldOffset(Offset = "0x4")]
		[Token(Token = "0x400016A")]
		public StyleKeyword keyword;

		// Token: 0x0400016B RID: 363
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400016B")]
		public float number;

		// Token: 0x0400016C RID: 364
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400016C")]
		public Length length;

		// Token: 0x0400016D RID: 365
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400016D")]
		public Color color;

		// Token: 0x0400016E RID: 366
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400016E")]
		public GCHandle resource;
	}
}
