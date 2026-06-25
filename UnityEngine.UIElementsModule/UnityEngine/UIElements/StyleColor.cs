using System;
using Cpp2IlInjected;

namespace UnityEngine.UIElements
{
	// Token: 0x02000089 RID: 137
	[Token(Token = "0x2000089")]
	public struct StyleColor : IStyleValue<Color>, IEquatable<StyleColor>
	{
		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x06000298 RID: 664 RVA: 0x00002F28 File Offset: 0x00001128
		[Token(Token = "0x170000C9")]
		public Color value
		{
			[Token(Token = "0x6000298")]
			[Address(RVA = "0x3750C0", Offset = "0x3744C0", VA = "0x103750C0", Slot = "4")]
			get
			{
				return default(Color);
			}
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x06000299 RID: 665 RVA: 0x00002F40 File Offset: 0x00001140
		[Token(Token = "0x170000CA")]
		public StyleKeyword keyword
		{
			[Token(Token = "0x6000299")]
			[Address(RVA = "0x306660", Offset = "0x305A60", VA = "0x10306660", Slot = "5")]
			get
			{
				return StyleKeyword.Undefined;
			}
		}

		// Token: 0x0600029A RID: 666 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600029A")]
		[Address(RVA = "0x375080", Offset = "0x374480", VA = "0x10375080")]
		public StyleColor(Color v)
		{
		}

		// Token: 0x0600029B RID: 667 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600029B")]
		[Address(RVA = "0x3750A0", Offset = "0x3744A0", VA = "0x103750A0")]
		internal StyleColor(Color v, StyleKeyword keyword)
		{
		}

		// Token: 0x0600029C RID: 668 RVA: 0x00002F58 File Offset: 0x00001158
		[Token(Token = "0x600029C")]
		[Address(RVA = "0x375110", Offset = "0x374510", VA = "0x10375110")]
		public static bool operator ==(StyleColor lhs, StyleColor rhs)
		{
			return default(bool);
		}

		// Token: 0x0600029D RID: 669 RVA: 0x00002F70 File Offset: 0x00001170
		[Token(Token = "0x600029D")]
		[Address(RVA = "0x375150", Offset = "0x374550", VA = "0x10375150")]
		public static implicit operator StyleColor(Color v)
		{
			return default(StyleColor);
		}

		// Token: 0x0600029E RID: 670 RVA: 0x00002F88 File Offset: 0x00001188
		[Token(Token = "0x600029E")]
		[Address(RVA = "0x374F70", Offset = "0x374370", VA = "0x10374F70", Slot = "6")]
		public bool Equals(StyleColor other)
		{
			return default(bool);
		}

		// Token: 0x0600029F RID: 671 RVA: 0x00002FA0 File Offset: 0x000011A0
		[Token(Token = "0x600029F")]
		[Address(RVA = "0x374EA0", Offset = "0x3742A0", VA = "0x10374EA0", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		// Token: 0x060002A0 RID: 672 RVA: 0x00002FB8 File Offset: 0x000011B8
		[Token(Token = "0x60002A0")]
		[Address(RVA = "0x374FD0", Offset = "0x3743D0", VA = "0x10374FD0", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x060002A1 RID: 673 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x60002A1")]
		[Address(RVA = "0x375020", Offset = "0x374420", VA = "0x10375020", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x0400013C RID: 316
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400013C")]
		private StyleKeyword m_Keyword;

		// Token: 0x0400013D RID: 317
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x400013D")]
		private Color m_Value;

		// Token: 0x0400013E RID: 318
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400013E")]
		private int m_Specificity;
	}
}
