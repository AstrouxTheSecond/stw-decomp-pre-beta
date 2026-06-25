using System;
using System.Numerics;
using Cpp2IlInjected;

namespace System.Data
{
	// Token: 0x02000011 RID: 17
	[Token(Token = "0x2000011")]
	internal sealed class AutoIncrementInt64 : AutoIncrementValue
	{
		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060000D9 RID: 217 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060000DA RID: 218 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x1700003C")]
		internal override object Current
		{
			[Token(Token = "0x60000D9")]
			[Address(RVA = "0x7B7020", Offset = "0x7B6420", VA = "0x107B7020", Slot = "4")]
			get
			{
				return null;
			}
			[Token(Token = "0x60000DA")]
			[Address(RVA = "0x7B70C0", Offset = "0x7B64C0", VA = "0x107B70C0", Slot = "5")]
			set
			{
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060000DB RID: 219 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700003D")]
		internal override Type DataType
		{
			[Token(Token = "0x60000DB")]
			[Address(RVA = "0x7B7070", Offset = "0x7B6470", VA = "0x107B7070", Slot = "10")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060000DC RID: 220 RVA: 0x0000251C File Offset: 0x0000071C
		// (set) Token: 0x060000DD RID: 221 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x1700003E")]
		internal override long Seed
		{
			[Token(Token = "0x60000DC")]
			[Address(RVA = "0x4263A0", Offset = "0x4257A0", VA = "0x104263A0", Slot = "6")]
			get
			{
				return 0L;
			}
			[Token(Token = "0x60000DD")]
			[Address(RVA = "0x7B7120", Offset = "0x7B6520", VA = "0x107B7120", Slot = "7")]
			set
			{
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060000DE RID: 222 RVA: 0x00002534 File Offset: 0x00000734
		// (set) Token: 0x060000DF RID: 223 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x1700003F")]
		internal override long Step
		{
			[Token(Token = "0x60000DE")]
			[Address(RVA = "0x42A210", Offset = "0x429610", VA = "0x1042A210", Slot = "8")]
			get
			{
				return 0L;
			}
			[Token(Token = "0x60000DF")]
			[Address(RVA = "0x7B71B0", Offset = "0x7B65B0", VA = "0x107B71B0", Slot = "9")]
			set
			{
			}
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60000E0")]
		[Address(RVA = "0x7B6E60", Offset = "0x7B6260", VA = "0x107B6E60", Slot = "13")]
		internal override void MoveAfter()
		{
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60000E1")]
		[Address(RVA = "0x7B6F90", Offset = "0x7B6390", VA = "0x107B6F90", Slot = "11")]
		internal override void SetCurrent(object value, IFormatProvider formatProvider)
		{
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60000E2")]
		[Address(RVA = "0x7B6E80", Offset = "0x7B6280", VA = "0x107B6E80", Slot = "12")]
		internal override void SetCurrentAndIncrement(object value)
		{
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x0000254C File Offset: 0x0000074C
		[Token(Token = "0x60000E3")]
		[Address(RVA = "0x7B6D80", Offset = "0x7B6180", VA = "0x107B6D80")]
		private bool BoundaryCheck(BigInteger value)
		{
			return default(bool);
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60000E4")]
		[Address(RVA = "0x7B6FF0", Offset = "0x7B63F0", VA = "0x107B6FF0")]
		public AutoIncrementInt64()
		{
		}

		// Token: 0x04000046 RID: 70
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000046")]
		private long _current;

		// Token: 0x04000047 RID: 71
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000047")]
		private long _seed;

		// Token: 0x04000048 RID: 72
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000048")]
		private long _step;
	}
}
