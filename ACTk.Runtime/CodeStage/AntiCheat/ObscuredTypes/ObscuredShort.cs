using System;
using Cpp2IlInjected;
using UnityEngine;

namespace CodeStage.AntiCheat.ObscuredTypes
{
	// Token: 0x0200001B RID: 27
	[Token(Token = "0x2000015")]
	[Serializable]
	public struct ObscuredShort : IObscuredType, IFormattable, IEquatable<ObscuredShort>, IComparable<ObscuredShort>, IComparable<short>, IComparable
	{
		// Token: 0x060001E1 RID: 481 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60001CB")]
		[Address(RVA = "0x9167F0", Offset = "0x915BF0", VA = "0x109167F0")]
		private ObscuredShort(short value)
		{
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x00003C2C File Offset: 0x00001E2C
		[Token(Token = "0x60001CC")]
		[Address(RVA = "0x911330", Offset = "0x910730", VA = "0x10911330")]
		public static short Encrypt(short value, short key)
		{
			return 0;
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x00003C44 File Offset: 0x00001E44
		[Token(Token = "0x60001CD")]
		[Address(RVA = "0x911330", Offset = "0x910730", VA = "0x10911330")]
		public static short Decrypt(short value, short key)
		{
			return 0;
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x00003C5C File Offset: 0x00001E5C
		[Token(Token = "0x60001CE")]
		[Address(RVA = "0x916450", Offset = "0x915850", VA = "0x10916450")]
		public static ObscuredShort FromEncrypted(short encrypted, short key)
		{
			return default(ObscuredShort);
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x00003C74 File Offset: 0x00001E74
		[Token(Token = "0x60001CF")]
		[Address(RVA = "0x916500", Offset = "0x915900", VA = "0x10916500")]
		public static short GenerateKey()
		{
			return 0;
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x00003C8C File Offset: 0x00001E8C
		[Token(Token = "0x60001D0")]
		[Address(RVA = "0x911580", Offset = "0x910980", VA = "0x10911580")]
		public short GetEncrypted(out short key)
		{
			return 0;
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60001D1")]
		[Address(RVA = "0x9166E0", Offset = "0x915AE0", VA = "0x109166E0")]
		public void SetEncrypted(short encrypted, short key)
		{
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x00003CA4 File Offset: 0x00001EA4
		[Token(Token = "0x60001D2")]
		[Address(RVA = "0x916510", Offset = "0x915910", VA = "0x10916510")]
		public short GetDecrypted()
		{
			return 0;
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60001D3")]
		[Address(RVA = "0x9166B0", Offset = "0x915AB0", VA = "0x109166B0", Slot = "4")]
		public void RandomizeCryptoKey()
		{
		}

		// Token: 0x060001EA RID: 490 RVA: 0x00003CBC File Offset: 0x00001EBC
		[Token(Token = "0x60001D4")]
		[Address(RVA = "0x916600", Offset = "0x915A00", VA = "0x10916600")]
		private short InternalDecrypt()
		{
			return 0;
		}

		// Token: 0x060001EB RID: 491 RVA: 0x00003CD4 File Offset: 0x00001ED4
		[Token(Token = "0x60001D5")]
		[Address(RVA = "0x9168B0", Offset = "0x915CB0", VA = "0x109168B0")]
		public static implicit operator ObscuredShort(short value)
		{
			return default(ObscuredShort);
		}

		// Token: 0x060001EC RID: 492 RVA: 0x00003CEC File Offset: 0x00001EEC
		[Token(Token = "0x60001D6")]
		[Address(RVA = "0x916910", Offset = "0x915D10", VA = "0x10916910")]
		public static implicit operator short(ObscuredShort value)
		{
			return 0;
		}

		// Token: 0x060001ED RID: 493 RVA: 0x00003D04 File Offset: 0x00001F04
		[Token(Token = "0x60001D7")]
		[Address(RVA = "0x916930", Offset = "0x915D30", VA = "0x10916930")]
		public static ObscuredShort operator ++(ObscuredShort input)
		{
			return default(ObscuredShort);
		}

		// Token: 0x060001EE RID: 494 RVA: 0x00003D1C File Offset: 0x00001F1C
		[Token(Token = "0x60001D8")]
		[Address(RVA = "0x916840", Offset = "0x915C40", VA = "0x10916840")]
		public static ObscuredShort operator --(ObscuredShort input)
		{
			return default(ObscuredShort);
		}

		// Token: 0x060001EF RID: 495 RVA: 0x00003D34 File Offset: 0x00001F34
		[Token(Token = "0x60001D9")]
		[Address(RVA = "0x9165A0", Offset = "0x9159A0", VA = "0x109165A0")]
		private static ObscuredShort Increment(ObscuredShort input, int increment)
		{
			return default(ObscuredShort);
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x00003D4C File Offset: 0x00001F4C
		[Token(Token = "0x60001DA")]
		[Address(RVA = "0x916570", Offset = "0x915970", VA = "0x10916570", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001DB")]
		[Address(RVA = "0x916760", Offset = "0x915B60", VA = "0x10916760", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x060001F2 RID: 498 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001DC")]
		[Address(RVA = "0x916790", Offset = "0x915B90", VA = "0x10916790")]
		public string ToString(string format)
		{
			return null;
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001DD")]
		[Address(RVA = "0x9167C0", Offset = "0x915BC0", VA = "0x109167C0")]
		public string ToString(IFormatProvider provider)
		{
			return null;
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001DE")]
		[Address(RVA = "0x916730", Offset = "0x915B30", VA = "0x10916730", Slot = "5")]
		public string ToString(string format, IFormatProvider provider)
		{
			return null;
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x00003D64 File Offset: 0x00001F64
		[Token(Token = "0x60001DF")]
		[Address(RVA = "0x916380", Offset = "0x915780", VA = "0x10916380", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x00003D7C File Offset: 0x00001F7C
		[Token(Token = "0x60001E0")]
		[Address(RVA = "0x911390", Offset = "0x910790", VA = "0x10911390", Slot = "6")]
		public bool Equals(ObscuredShort obj)
		{
			return default(bool);
		}

		// Token: 0x060001F7 RID: 503 RVA: 0x00003D94 File Offset: 0x00001F94
		[Token(Token = "0x60001E1")]
		[Address(RVA = "0x9162F0", Offset = "0x9156F0", VA = "0x109162F0", Slot = "7")]
		public int CompareTo(ObscuredShort other)
		{
			return 0;
		}

		// Token: 0x060001F8 RID: 504 RVA: 0x00003DAC File Offset: 0x00001FAC
		[Token(Token = "0x60001E2")]
		[Address(RVA = "0x9162C0", Offset = "0x9156C0", VA = "0x109162C0", Slot = "8")]
		public int CompareTo(short other)
		{
			return 0;
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x00003DC4 File Offset: 0x00001FC4
		[Token(Token = "0x60001E3")]
		[Address(RVA = "0x916290", Offset = "0x915690", VA = "0x10916290", Slot = "9")]
		public int CompareTo(object obj)
		{
			return 0;
		}

		// Token: 0x060001FA RID: 506 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60001E4")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		[Obsolete]
		public static void SetNewCryptoKey(short newKey)
		{
		}

		// Token: 0x060001FB RID: 507 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60001E5")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		[Obsolete]
		public void ApplyNewCryptoKey()
		{
		}

		// Token: 0x060001FC RID: 508 RVA: 0x00003DDC File Offset: 0x00001FDC
		[Token(Token = "0x60001E6")]
		[Address(RVA = "0x916330", Offset = "0x915730", VA = "0x10916330")]
		[Obsolete]
		public static short EncryptDecrypt(short value)
		{
			return 0;
		}

		// Token: 0x060001FD RID: 509 RVA: 0x00003DF4 File Offset: 0x00001FF4
		[Token(Token = "0x60001E7")]
		[Address(RVA = "0x911330", Offset = "0x910730", VA = "0x10911330")]
		[Obsolete]
		public static short EncryptDecrypt(short value, short key)
		{
			return 0;
		}

		// Token: 0x060001FE RID: 510 RVA: 0x00003E0C File Offset: 0x0000200C
		[Token(Token = "0x60001E8")]
		[Address(RVA = "0x9164B0", Offset = "0x9158B0", VA = "0x109164B0")]
		[Obsolete]
		public static ObscuredShort FromEncrypted(short encrypted)
		{
			return default(ObscuredShort);
		}

		// Token: 0x060001FF RID: 511 RVA: 0x00003E24 File Offset: 0x00002024
		[Token(Token = "0x60001E9")]
		[Address(RVA = "0x916520", Offset = "0x915920", VA = "0x10916520")]
		[Obsolete]
		public short GetEncrypted()
		{
			return 0;
		}

		// Token: 0x06000200 RID: 512 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60001EA")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		[Obsolete]
		public void SetEncrypted(short encrypted)
		{
		}

		// Token: 0x04000089 RID: 137
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000066")]
		[SerializeField]
		private short currentCryptoKey;

		// Token: 0x0400008A RID: 138
		[FieldOffset(Offset = "0x2")]
		[Token(Token = "0x4000067")]
		[SerializeField]
		private short hiddenValue;

		// Token: 0x0400008B RID: 139
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000068")]
		[SerializeField]
		private bool inited;

		// Token: 0x0400008C RID: 140
		[FieldOffset(Offset = "0x6")]
		[Token(Token = "0x4000069")]
		[SerializeField]
		private short fakeValue;

		// Token: 0x0400008D RID: 141
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400006A")]
		[SerializeField]
		private bool fakeValueActive;
	}
}
