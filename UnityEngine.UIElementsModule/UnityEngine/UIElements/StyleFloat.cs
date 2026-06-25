using System;
using Cpp2IlInjected;

namespace UnityEngine.UIElements
{
	// Token: 0x0200008B RID: 139
	[Token(Token = "0x200008B")]
	public struct StyleFloat : IStyleValue<float>, IEquatable<StyleFloat>
	{
		// Token: 0x170000CE RID: 206
		// (get) Token: 0x060002AB RID: 683 RVA: 0x00003048 File Offset: 0x00001248
		[Token(Token = "0x170000CE")]
		public float value
		{
			[Token(Token = "0x60002AB")]
			[Address(RVA = "0x375380", Offset = "0x374780", VA = "0x10375380", Slot = "4")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x060002AC RID: 684 RVA: 0x00003060 File Offset: 0x00001260
		[Token(Token = "0x170000CF")]
		public StyleKeyword keyword
		{
			[Token(Token = "0x60002AC")]
			[Address(RVA = "0x306660", Offset = "0x305A60", VA = "0x10306660", Slot = "5")]
			get
			{
				return StyleKeyword.Undefined;
			}
		}

		// Token: 0x060002AD RID: 685 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002AD")]
		[Address(RVA = "0x375340", Offset = "0x374740", VA = "0x10375340")]
		public StyleFloat(float v)
		{
		}

		// Token: 0x060002AE RID: 686 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002AE")]
		[Address(RVA = "0x375360", Offset = "0x374760", VA = "0x10375360")]
		internal StyleFloat(float v, StyleKeyword keyword)
		{
		}

		// Token: 0x060002AF RID: 687 RVA: 0x00003078 File Offset: 0x00001278
		[Token(Token = "0x60002AF")]
		[Address(RVA = "0x3753B0", Offset = "0x3747B0", VA = "0x103753B0")]
		public static bool operator ==(StyleFloat lhs, StyleFloat rhs)
		{
			return default(bool);
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x00003090 File Offset: 0x00001290
		[Token(Token = "0x60002B0")]
		[Address(RVA = "0x3753E0", Offset = "0x3747E0", VA = "0x103753E0")]
		public static implicit operator StyleFloat(float v)
		{
			return default(StyleFloat);
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x000030A8 File Offset: 0x000012A8
		[Token(Token = "0x60002B1")]
		[Address(RVA = "0x375190", Offset = "0x374590", VA = "0x10375190", Slot = "6")]
		public bool Equals(StyleFloat other)
		{
			return default(bool);
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x000030C0 File Offset: 0x000012C0
		[Token(Token = "0x60002B2")]
		[Address(RVA = "0x3751E0", Offset = "0x3745E0", VA = "0x103751E0", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x000030D8 File Offset: 0x000012D8
		[Token(Token = "0x60002B3")]
		[Address(RVA = "0x375290", Offset = "0x374690", VA = "0x10375290", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x60002B4")]
		[Address(RVA = "0x3752E0", Offset = "0x3746E0", VA = "0x103752E0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x04000142 RID: 322
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000142")]
		private StyleKeyword m_Keyword;

		// Token: 0x04000143 RID: 323
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000143")]
		private float m_Value;

		// Token: 0x04000144 RID: 324
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000144")]
		private int m_Specificity;
	}
}
