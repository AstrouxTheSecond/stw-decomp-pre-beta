using System;
using Cpp2IlInjected;

namespace CodeStage.AntiCheat.ObscuredTypes
{
	// Token: 0x0200001F RID: 31
	[Token(Token = "0x2000019")]
	[Serializable]
	public struct ObscuredUShort : IObscuredType, IFormattable, IEquatable<ObscuredUShort>, IComparable<ObscuredUShort>, IComparable<ushort>, IComparable
	{
		// Token: 0x06000275 RID: 629 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x600025F")]
		[Address(RVA = "0xFD05D0", Offset = "0xFCF9D0", VA = "0x10FD05D0")]
		private ObscuredUShort(ushort value)
		{
		}

		// Token: 0x06000276 RID: 630 RVA: 0x000043DC File Offset: 0x000025DC
		[Token(Token = "0x6000260")]
		[Address(RVA = "0x911330", Offset = "0x910730", VA = "0x10911330")]
		public static ushort Encrypt(ushort value, ushort key)
		{
			return 0;
		}

		// Token: 0x06000277 RID: 631 RVA: 0x000043F4 File Offset: 0x000025F4
		[Token(Token = "0x6000261")]
		[Address(RVA = "0x911330", Offset = "0x910730", VA = "0x10911330")]
		public static ushort Decrypt(ushort value, ushort key)
		{
			return 0;
		}

		// Token: 0x06000278 RID: 632 RVA: 0x0000440C File Offset: 0x0000260C
		[Token(Token = "0x6000262")]
		[Address(RVA = "0xFD01F0", Offset = "0xFCF5F0", VA = "0x10FD01F0")]
		public static ObscuredUShort FromEncrypted(ushort encrypted, ushort key)
		{
			return default(ObscuredUShort);
		}

		// Token: 0x06000279 RID: 633 RVA: 0x00004424 File Offset: 0x00002624
		[Token(Token = "0x6000263")]
		[Address(RVA = "0xFD0250", Offset = "0xFCF650", VA = "0x10FD0250")]
		public static ushort GenerateKey()
		{
			return 0;
		}

		// Token: 0x0600027A RID: 634 RVA: 0x0000443C File Offset: 0x0000263C
		[Token(Token = "0x6000264")]
		[Address(RVA = "0x911580", Offset = "0x910980", VA = "0x10911580")]
		public ushort GetEncrypted(out ushort key)
		{
			return 0;
		}

		// Token: 0x0600027B RID: 635 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000265")]
		[Address(RVA = "0xFD04C0", Offset = "0xFCF8C0", VA = "0x10FD04C0")]
		public void SetEncrypted(ushort encrypted, ushort key)
		{
		}

		// Token: 0x0600027C RID: 636 RVA: 0x00004454 File Offset: 0x00002654
		[Token(Token = "0x6000266")]
		[Address(RVA = "0xFD02A0", Offset = "0xFCF6A0", VA = "0x10FD02A0")]
		public ushort GetDecrypted()
		{
			return 0;
		}

		// Token: 0x0600027D RID: 637 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000267")]
		[Address(RVA = "0xFD0440", Offset = "0xFCF840", VA = "0x10FD0440", Slot = "4")]
		public void RandomizeCryptoKey()
		{
		}

		// Token: 0x0600027E RID: 638 RVA: 0x0000446C File Offset: 0x0000266C
		[Token(Token = "0x6000268")]
		[Address(RVA = "0xFD0390", Offset = "0xFCF790", VA = "0x10FD0390")]
		private ushort InternalDecrypt()
		{
			return 0;
		}

		// Token: 0x0600027F RID: 639 RVA: 0x00004484 File Offset: 0x00002684
		[Token(Token = "0x6000269")]
		[Address(RVA = "0xFD0700", Offset = "0xFCFB00", VA = "0x10FD0700")]
		public static implicit operator ObscuredUShort(ushort value)
		{
			return default(ObscuredUShort);
		}

		// Token: 0x06000280 RID: 640 RVA: 0x0000449C File Offset: 0x0000269C
		[Token(Token = "0x600026A")]
		[Address(RVA = "0xFD06E0", Offset = "0xFCFAE0", VA = "0x10FD06E0")]
		public static implicit operator ushort(ObscuredUShort value)
		{
			return 0;
		}

		// Token: 0x06000281 RID: 641 RVA: 0x000044B4 File Offset: 0x000026B4
		[Token(Token = "0x600026B")]
		[Address(RVA = "0xFD0730", Offset = "0xFCFB30", VA = "0x10FD0730")]
		public static ObscuredUShort operator ++(ObscuredUShort input)
		{
			return default(ObscuredUShort);
		}

		// Token: 0x06000282 RID: 642 RVA: 0x000044CC File Offset: 0x000026CC
		[Token(Token = "0x600026C")]
		[Address(RVA = "0xFD0670", Offset = "0xFCFA70", VA = "0x10FD0670")]
		public static ObscuredUShort operator --(ObscuredUShort input)
		{
			return default(ObscuredUShort);
		}

		// Token: 0x06000283 RID: 643 RVA: 0x000044E4 File Offset: 0x000026E4
		[Token(Token = "0x600026D")]
		[Address(RVA = "0xFD0330", Offset = "0xFCF730", VA = "0x10FD0330")]
		private static ObscuredUShort Increment(ObscuredUShort input, int increment)
		{
			return default(ObscuredUShort);
		}

		// Token: 0x06000284 RID: 644 RVA: 0x000044FC File Offset: 0x000026FC
		[Token(Token = "0x600026E")]
		[Address(RVA = "0xFD0300", Offset = "0xFCF700", VA = "0x10FD0300", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x06000285 RID: 645 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600026F")]
		[Address(RVA = "0xFD05A0", Offset = "0xFCF9A0", VA = "0x10FD05A0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x06000286 RID: 646 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000270")]
		[Address(RVA = "0xFD0540", Offset = "0xFCF940", VA = "0x10FD0540")]
		public string ToString(string format)
		{
			return null;
		}

		// Token: 0x06000287 RID: 647 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000271")]
		[Address(RVA = "0xFD0570", Offset = "0xFCF970", VA = "0x10FD0570")]
		public string ToString(IFormatProvider provider)
		{
			return null;
		}

		// Token: 0x06000288 RID: 648 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000272")]
		[Address(RVA = "0xFD0510", Offset = "0xFCF910", VA = "0x10FD0510", Slot = "5")]
		public string ToString(string format, IFormatProvider provider)
		{
			return null;
		}

		// Token: 0x06000289 RID: 649 RVA: 0x00004514 File Offset: 0x00002714
		[Token(Token = "0x6000273")]
		[Address(RVA = "0xFD00D0", Offset = "0xFCF4D0", VA = "0x10FD00D0", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		// Token: 0x0600028A RID: 650 RVA: 0x0000452C File Offset: 0x0000272C
		[Token(Token = "0x6000274")]
		[Address(RVA = "0x911390", Offset = "0x910790", VA = "0x10911390", Slot = "6")]
		public bool Equals(ObscuredUShort obj)
		{
			return default(bool);
		}

		// Token: 0x0600028B RID: 651 RVA: 0x00004544 File Offset: 0x00002744
		[Token(Token = "0x6000275")]
		[Address(RVA = "0xFD0010", Offset = "0xFCF410", VA = "0x10FD0010", Slot = "7")]
		public int CompareTo(ObscuredUShort other)
		{
			return 0;
		}

		// Token: 0x0600028C RID: 652 RVA: 0x0000455C File Offset: 0x0000275C
		[Token(Token = "0x6000276")]
		[Address(RVA = "0xFD0050", Offset = "0xFCF450", VA = "0x10FD0050", Slot = "8")]
		public int CompareTo(ushort other)
		{
			return 0;
		}

		// Token: 0x0600028D RID: 653 RVA: 0x00004574 File Offset: 0x00002774
		[Token(Token = "0x6000277")]
		[Address(RVA = "0xFCFFE0", Offset = "0xFCF3E0", VA = "0x10FCFFE0", Slot = "9")]
		public int CompareTo(object obj)
		{
			return 0;
		}

		// Token: 0x0600028E RID: 654 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000278")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		[Obsolete]
		public static void SetNewCryptoKey(ushort newKey)
		{
		}

		// Token: 0x0600028F RID: 655 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000279")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		[Obsolete]
		public void ApplyNewCryptoKey()
		{
		}

		// Token: 0x06000290 RID: 656 RVA: 0x0000458C File Offset: 0x0000278C
		[Token(Token = "0x600027A")]
		[Address(RVA = "0xFD0080", Offset = "0xFCF480", VA = "0x10FD0080")]
		[Obsolete]
		public static ushort EncryptDecrypt(ushort value)
		{
			return 0;
		}

		// Token: 0x06000291 RID: 657 RVA: 0x000045A4 File Offset: 0x000027A4
		[Token(Token = "0x600027B")]
		[Address(RVA = "0x911330", Offset = "0x910730", VA = "0x10911330")]
		[Obsolete]
		public static ushort EncryptDecrypt(ushort value, ushort key)
		{
			return 0;
		}

		// Token: 0x06000292 RID: 658 RVA: 0x000045BC File Offset: 0x000027BC
		[Token(Token = "0x600027C")]
		[Address(RVA = "0xFD01A0", Offset = "0xFCF5A0", VA = "0x10FD01A0")]
		[Obsolete]
		public static ObscuredUShort FromEncrypted(ushort encrypted)
		{
			return default(ObscuredUShort);
		}

		// Token: 0x06000293 RID: 659 RVA: 0x000045D4 File Offset: 0x000027D4
		[Token(Token = "0x600027D")]
		[Address(RVA = "0xFD02B0", Offset = "0xFCF6B0", VA = "0x10FD02B0")]
		[Obsolete]
		public ushort GetEncrypted()
		{
			return 0;
		}

		// Token: 0x06000294 RID: 660 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x600027E")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		[Obsolete]
		public void SetEncrypted(ushort encrypted)
		{
		}

		// Token: 0x0400009F RID: 159
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400007C")]
		private ushort currentCryptoKey;

		// Token: 0x040000A0 RID: 160
		[FieldOffset(Offset = "0x2")]
		[Token(Token = "0x400007D")]
		private ushort hiddenValue;

		// Token: 0x040000A1 RID: 161
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x400007E")]
		private bool inited;

		// Token: 0x040000A2 RID: 162
		[FieldOffset(Offset = "0x6")]
		[Token(Token = "0x400007F")]
		private ushort fakeValue;

		// Token: 0x040000A3 RID: 163
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000080")]
		private bool fakeValueActive;
	}
}
