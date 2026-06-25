using System;
using System.Numerics;
using Cpp2IlInjected;

namespace System.Data
{
	// Token: 0x02000012 RID: 18
	[Token(Token = "0x2000012")]
	internal sealed class AutoIncrementBigInteger : AutoIncrementValue
	{
		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060000E5 RID: 229 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060000E6 RID: 230 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x17000040")]
		internal override object Current
		{
			[Token(Token = "0x60000E5")]
			[Address(RVA = "0x7B6990", Offset = "0x7B5D90", VA = "0x107B6990", Slot = "4")]
			get
			{
				return null;
			}
			[Token(Token = "0x60000E6")]
			[Address(RVA = "0x7B6A90", Offset = "0x7B5E90", VA = "0x107B6A90", Slot = "5")]
			set
			{
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060000E7 RID: 231 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000041")]
		internal override Type DataType
		{
			[Token(Token = "0x60000E7")]
			[Address(RVA = "0x7B69E0", Offset = "0x7B5DE0", VA = "0x107B69E0", Slot = "10")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060000E8 RID: 232 RVA: 0x00002564 File Offset: 0x00000764
		// (set) Token: 0x060000E9 RID: 233 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x17000042")]
		internal override long Seed
		{
			[Token(Token = "0x60000E8")]
			[Address(RVA = "0x4263A0", Offset = "0x4257A0", VA = "0x104263A0", Slot = "6")]
			get
			{
				return 0L;
			}
			[Token(Token = "0x60000E9")]
			[Address(RVA = "0x7B6AF0", Offset = "0x7B5EF0", VA = "0x107B6AF0", Slot = "7")]
			set
			{
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060000EA RID: 234 RVA: 0x0000257C File Offset: 0x0000077C
		// (set) Token: 0x060000EB RID: 235 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x17000043")]
		internal override long Step
		{
			[Token(Token = "0x60000EA")]
			[Address(RVA = "0x7B6A30", Offset = "0x7B5E30", VA = "0x107B6A30", Slot = "8")]
			get
			{
				return 0L;
			}
			[Token(Token = "0x60000EB")]
			[Address(RVA = "0x7B6BE0", Offset = "0x7B5FE0", VA = "0x107B6BE0", Slot = "9")]
			set
			{
			}
		}

		// Token: 0x060000EC RID: 236 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60000EC")]
		[Address(RVA = "0x7B67D0", Offset = "0x7B5BD0", VA = "0x107B67D0", Slot = "13")]
		internal override void MoveAfter()
		{
		}

		// Token: 0x060000ED RID: 237 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60000ED")]
		[Address(RVA = "0x7B6900", Offset = "0x7B5D00", VA = "0x107B6900", Slot = "11")]
		internal override void SetCurrent(object value, IFormatProvider formatProvider)
		{
		}

		// Token: 0x060000EE RID: 238 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60000EE")]
		[Address(RVA = "0x7B6850", Offset = "0x7B5C50", VA = "0x107B6850", Slot = "12")]
		internal override void SetCurrentAndIncrement(object value)
		{
		}

		// Token: 0x060000EF RID: 239 RVA: 0x00002594 File Offset: 0x00000794
		[Token(Token = "0x60000EF")]
		[Address(RVA = "0x7B66B0", Offset = "0x7B5AB0", VA = "0x107B66B0")]
		private bool BoundaryCheck(BigInteger value)
		{
			return default(bool);
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60000F0")]
		[Address(RVA = "0x7B6920", Offset = "0x7B5D20", VA = "0x107B6920")]
		public AutoIncrementBigInteger()
		{
		}

		// Token: 0x04000049 RID: 73
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000049")]
		private BigInteger _current;

		// Token: 0x0400004A RID: 74
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400004A")]
		private long _seed;

		// Token: 0x0400004B RID: 75
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400004B")]
		private BigInteger _step;
	}
}
