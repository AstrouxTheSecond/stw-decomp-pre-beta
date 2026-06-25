using System;
using Cpp2IlInjected;

namespace UnityEngine.UIElements
{
	// Token: 0x0200008A RID: 138
	[Token(Token = "0x200008A")]
	public struct StyleEnum<T> : IStyleValue<T>, IEquatable<StyleEnum<T>> where T : struct, IConvertible
	{
		// Token: 0x170000CB RID: 203
		// (get) Token: 0x060002A2 RID: 674 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x170000CB")]
		public T value
		{
			[Token(Token = "0x60002A2")]
			[Address(RVA = "0x3755F0", Offset = "0x3749F0", VA = "0x103755F0", Slot = "4")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000CC RID: 204
		// (set) Token: 0x060002A3 RID: 675 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000CC")]
		internal int specificity
		{
			[Token(Token = "0x60002A3")]
			[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
			set
			{
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x060002A4 RID: 676 RVA: 0x00002FD0 File Offset: 0x000011D0
		[Token(Token = "0x170000CD")]
		public StyleKeyword keyword
		{
			[Token(Token = "0x60002A4")]
			[Address(RVA = "0x306660", Offset = "0x305A60", VA = "0x10306660", Slot = "5")]
			get
			{
				return StyleKeyword.Undefined;
			}
		}

		// Token: 0x060002A5 RID: 677 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002A5")]
		[Address(RVA = "0x375830", Offset = "0x374C30", VA = "0x10375830")]
		internal StyleEnum(T v, StyleKeyword keyword)
		{
		}

		// Token: 0x060002A6 RID: 678 RVA: 0x00002FE8 File Offset: 0x000011E8
		[Token(Token = "0x60002A6")]
		[Address(RVA = "0xFA39A0", Offset = "0xFA2DA0", VA = "0x10FA39A0")]
		public static bool operator ==(StyleEnum<T> lhs, StyleEnum<T> rhs)
		{
			return default(bool);
		}

		// Token: 0x060002A7 RID: 679 RVA: 0x00003000 File Offset: 0x00001200
		[Token(Token = "0x60002A7")]
		[Address(RVA = "0xFA3780", Offset = "0xFA2B80", VA = "0x10FA3780", Slot = "6")]
		public bool Equals(StyleEnum<T> other)
		{
			return default(bool);
		}

		// Token: 0x060002A8 RID: 680 RVA: 0x00003018 File Offset: 0x00001218
		[Token(Token = "0x60002A8")]
		[Address(RVA = "0xFA3640", Offset = "0xFA2A40", VA = "0x10FA3640", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		// Token: 0x060002A9 RID: 681 RVA: 0x00003030 File Offset: 0x00001230
		[Token(Token = "0x60002A9")]
		[Address(RVA = "0xFA3810", Offset = "0xFA2C10", VA = "0x10FA3810", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x060002AA RID: 682 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x60002AA")]
		[Address(RVA = "0xFA38F0", Offset = "0xFA2CF0", VA = "0x10FA38F0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x0400013F RID: 319
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400013F")]
		private StyleKeyword m_Keyword;

		// Token: 0x04000140 RID: 320
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000140")]
		private T m_Value;

		// Token: 0x04000141 RID: 321
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000141")]
		private int m_Specificity;
	}
}
