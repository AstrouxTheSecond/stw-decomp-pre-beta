using System;
using Cpp2IlInjected;

namespace UnityEngine.UIElements
{
	// Token: 0x02000088 RID: 136
	[Token(Token = "0x2000088")]
	public struct Length : IEquatable<Length>
	{
		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x0600028F RID: 655 RVA: 0x00002E98 File Offset: 0x00001098
		[Token(Token = "0x170000C7")]
		public float value
		{
			[Token(Token = "0x600028F")]
			[Address(RVA = "0x1A63D0", Offset = "0x1A57D0", VA = "0x101A63D0")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x06000290 RID: 656 RVA: 0x00002EB0 File Offset: 0x000010B0
		[Token(Token = "0x170000C8")]
		public LengthUnit unit
		{
			[Token(Token = "0x6000290")]
			[Address(RVA = "0x31E5B0", Offset = "0x31D9B0", VA = "0x1031E5B0")]
			get
			{
				return LengthUnit.Pixel;
			}
		}

		// Token: 0x06000291 RID: 657 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000291")]
		[Address(RVA = "0x36F330", Offset = "0x36E730", VA = "0x1036F330")]
		public Length(float value)
		{
		}

		// Token: 0x06000292 RID: 658 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000292")]
		[Address(RVA = "0x36F350", Offset = "0x36E750", VA = "0x1036F350")]
		public Length(float value, LengthUnit unit)
		{
		}

		// Token: 0x06000293 RID: 659 RVA: 0x00002EC8 File Offset: 0x000010C8
		[Token(Token = "0x6000293")]
		[Address(RVA = "0x36F370", Offset = "0x36E770", VA = "0x1036F370")]
		public static bool operator ==(Length lhs, Length rhs)
		{
			return default(bool);
		}

		// Token: 0x06000294 RID: 660 RVA: 0x00002EE0 File Offset: 0x000010E0
		[Token(Token = "0x6000294")]
		[Address(RVA = "0x36F120", Offset = "0x36E520", VA = "0x1036F120", Slot = "4")]
		public bool Equals(Length other)
		{
			return default(bool);
		}

		// Token: 0x06000295 RID: 661 RVA: 0x00002EF8 File Offset: 0x000010F8
		[Token(Token = "0x6000295")]
		[Address(RVA = "0x36F160", Offset = "0x36E560", VA = "0x1036F160", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		// Token: 0x06000296 RID: 662 RVA: 0x00002F10 File Offset: 0x00001110
		[Token(Token = "0x6000296")]
		[Address(RVA = "0x36F200", Offset = "0x36E600", VA = "0x1036F200", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x06000297 RID: 663 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x6000297")]
		[Address(RVA = "0x36F230", Offset = "0x36E630", VA = "0x1036F230", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x0400013A RID: 314
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400013A")]
		private float m_Value;

		// Token: 0x0400013B RID: 315
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x400013B")]
		private LengthUnit m_Unit;
	}
}
