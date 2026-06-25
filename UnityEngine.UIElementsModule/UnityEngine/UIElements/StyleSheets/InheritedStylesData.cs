using System;
using Cpp2IlInjected;

namespace UnityEngine.UIElements.StyleSheets
{
	// Token: 0x02000094 RID: 148
	[Token(Token = "0x2000094")]
	internal class InheritedStylesData : IEquatable<InheritedStylesData>
	{
		// Token: 0x060002D9 RID: 729 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002D9")]
		[Address(RVA = "0x36EE50", Offset = "0x36E250", VA = "0x1036EE50")]
		public InheritedStylesData()
		{
		}

		// Token: 0x060002DA RID: 730 RVA: 0x00003300 File Offset: 0x00001500
		[Token(Token = "0x60002DA")]
		[Address(RVA = "0x36E9A0", Offset = "0x36DDA0", VA = "0x1036E9A0", Slot = "4")]
		public bool Equals(InheritedStylesData other)
		{
			return default(bool);
		}

		// Token: 0x060002DB RID: 731 RVA: 0x00003318 File Offset: 0x00001518
		[Token(Token = "0x60002DB")]
		[Address(RVA = "0x36E700", Offset = "0x36DB00", VA = "0x1036E700", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		// Token: 0x060002DC RID: 732 RVA: 0x00003330 File Offset: 0x00001530
		[Token(Token = "0x60002DC")]
		[Address(RVA = "0x36EBD0", Offset = "0x36DFD0", VA = "0x1036EBD0", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x060002DD RID: 733 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60002DD")]
		[Address(RVA = "0x36ED70", Offset = "0x36E170", VA = "0x1036ED70")]
		static InheritedStylesData()
		{
		}

		// Token: 0x04000159 RID: 345
		[Token(Token = "0x4000159")]
		public static readonly InheritedStylesData none;

		// Token: 0x0400015A RID: 346
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400015A")]
		public StyleColor color;

		// Token: 0x0400015B RID: 347
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400015B")]
		public StyleFont font;

		// Token: 0x0400015C RID: 348
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x400015C")]
		public StyleLength fontSize;

		// Token: 0x0400015D RID: 349
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x400015D")]
		public StyleInt unityFontStyle;

		// Token: 0x0400015E RID: 350
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x400015E")]
		public StyleInt unityTextAlign;

		// Token: 0x0400015F RID: 351
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x400015F")]
		public StyleInt visibility;

		// Token: 0x04000160 RID: 352
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x4000160")]
		public StyleInt whiteSpace;
	}
}
