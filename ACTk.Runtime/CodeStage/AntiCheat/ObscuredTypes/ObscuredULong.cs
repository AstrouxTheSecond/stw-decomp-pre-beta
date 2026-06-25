using System;
using Cpp2IlInjected;
using UnityEngine;

namespace CodeStage.AntiCheat.ObscuredTypes
{
	// Token: 0x0200001E RID: 30
	[Token(Token = "0x2000018")]
	[Serializable]
	public struct ObscuredULong : IObscuredType, IFormattable, IEquatable<ObscuredULong>, IComparable<ObscuredULong>, IComparable<ulong>, IComparable
	{
		// Token: 0x06000255 RID: 597 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x600023F")]
		[Address(RVA = "0x914D20", Offset = "0x914120", VA = "0x10914D20")]
		private ObscuredULong(ulong value)
		{
		}

		// Token: 0x06000256 RID: 598 RVA: 0x000041CC File Offset: 0x000023CC
		[Token(Token = "0x6000240")]
		[Address(RVA = "0x9146D0", Offset = "0x913AD0", VA = "0x109146D0")]
		public static ulong Encrypt(ulong value, ulong key)
		{
			return 0UL;
		}

		// Token: 0x06000257 RID: 599 RVA: 0x000041E4 File Offset: 0x000023E4
		[Token(Token = "0x6000241")]
		[Address(RVA = "0x9146D0", Offset = "0x913AD0", VA = "0x109146D0")]
		public static ulong Decrypt(ulong value, ulong key)
		{
			return 0UL;
		}

		// Token: 0x06000258 RID: 600 RVA: 0x000041FC File Offset: 0x000023FC
		[Token(Token = "0x6000242")]
		[Address(RVA = "0xFCFA50", Offset = "0xFCEE50", VA = "0x10FCFA50")]
		public static ObscuredULong FromEncrypted(ulong encrypted, ulong key)
		{
			return default(ObscuredULong);
		}

		// Token: 0x06000259 RID: 601 RVA: 0x00004214 File Offset: 0x00002414
		[Token(Token = "0x6000243")]
		[Address(RVA = "0xFCFB00", Offset = "0xFCEF00", VA = "0x10FCFB00")]
		public static ulong GenerateKey()
		{
			return 0UL;
		}

		// Token: 0x0600025A RID: 602 RVA: 0x0000422C File Offset: 0x0000242C
		[Token(Token = "0x6000244")]
		[Address(RVA = "0x912EE0", Offset = "0x9122E0", VA = "0x10912EE0")]
		public ulong GetEncrypted(out ulong key)
		{
			return 0UL;
		}

		// Token: 0x0600025B RID: 603 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000245")]
		[Address(RVA = "0xFCFD80", Offset = "0xFCF180", VA = "0x10FCFD80")]
		public void SetEncrypted(ulong encrypted, ulong key)
		{
		}

		// Token: 0x0600025C RID: 604 RVA: 0x00004244 File Offset: 0x00002444
		[Token(Token = "0x6000246")]
		[Address(RVA = "0xFCFB60", Offset = "0xFCEF60", VA = "0x10FCFB60")]
		public ulong GetDecrypted()
		{
			return 0UL;
		}

		// Token: 0x0600025D RID: 605 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000247")]
		[Address(RVA = "0xFCFD40", Offset = "0xFCF140", VA = "0x10FCFD40", Slot = "4")]
		public void RandomizeCryptoKey()
		{
		}

		// Token: 0x0600025E RID: 606 RVA: 0x0000425C File Offset: 0x0000245C
		[Token(Token = "0x6000248")]
		[Address(RVA = "0xFCFC70", Offset = "0xFCF070", VA = "0x10FCFC70")]
		private ulong InternalDecrypt()
		{
			return 0UL;
		}

		// Token: 0x0600025F RID: 607 RVA: 0x00004274 File Offset: 0x00002474
		[Token(Token = "0x6000249")]
		[Address(RVA = "0x914DF0", Offset = "0x9141F0", VA = "0x10914DF0")]
		public static implicit operator ObscuredULong(ulong value)
		{
			return default(ObscuredULong);
		}

		// Token: 0x06000260 RID: 608 RVA: 0x0000428C File Offset: 0x0000248C
		[Token(Token = "0x600024A")]
		[Address(RVA = "0xFCFF30", Offset = "0xFCF330", VA = "0x10FCFF30")]
		public static implicit operator ulong(ObscuredULong value)
		{
			return 0UL;
		}

		// Token: 0x06000261 RID: 609 RVA: 0x000042A4 File Offset: 0x000024A4
		[Token(Token = "0x600024B")]
		[Address(RVA = "0xFCFF50", Offset = "0xFCF350", VA = "0x10FCFF50")]
		public static ObscuredULong operator ++(ObscuredULong input)
		{
			return default(ObscuredULong);
		}

		// Token: 0x06000262 RID: 610 RVA: 0x000042BC File Offset: 0x000024BC
		[Token(Token = "0x600024C")]
		[Address(RVA = "0xFCFEA0", Offset = "0xFCF2A0", VA = "0x10FCFEA0")]
		public static ObscuredULong operator --(ObscuredULong input)
		{
			return default(ObscuredULong);
		}

		// Token: 0x06000263 RID: 611 RVA: 0x000042D4 File Offset: 0x000024D4
		[Token(Token = "0x600024D")]
		[Address(RVA = "0xFCFBF0", Offset = "0xFCEFF0", VA = "0x10FCFBF0")]
		private static ObscuredULong Increment(ObscuredULong input, int increment)
		{
			return default(ObscuredULong);
		}

		// Token: 0x06000264 RID: 612 RVA: 0x000042EC File Offset: 0x000024EC
		[Token(Token = "0x600024E")]
		[Address(RVA = "0xFCFBC0", Offset = "0xFCEFC0", VA = "0x10FCFBC0", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x06000265 RID: 613 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600024F")]
		[Address(RVA = "0xFCFE40", Offset = "0xFCF240", VA = "0x10FCFE40", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x06000266 RID: 614 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000250")]
		[Address(RVA = "0xFCFDE0", Offset = "0xFCF1E0", VA = "0x10FCFDE0")]
		public string ToString(string format)
		{
			return null;
		}

		// Token: 0x06000267 RID: 615 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000251")]
		[Address(RVA = "0xFCFE70", Offset = "0xFCF270", VA = "0x10FCFE70")]
		public string ToString(IFormatProvider provider)
		{
			return null;
		}

		// Token: 0x06000268 RID: 616 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000252")]
		[Address(RVA = "0xFCFE10", Offset = "0xFCF210", VA = "0x10FCFE10", Slot = "5")]
		public string ToString(string format, IFormatProvider provider)
		{
			return null;
		}

		// Token: 0x06000269 RID: 617 RVA: 0x00004304 File Offset: 0x00002504
		[Token(Token = "0x6000253")]
		[Address(RVA = "0xFCF900", Offset = "0xFCED00", VA = "0x10FCF900", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		// Token: 0x0600026A RID: 618 RVA: 0x0000431C File Offset: 0x0000251C
		[Token(Token = "0x6000254")]
		[Address(RVA = "0x9148E0", Offset = "0x913CE0", VA = "0x109148E0", Slot = "6")]
		public bool Equals(ObscuredULong obj)
		{
			return default(bool);
		}

		// Token: 0x0600026B RID: 619 RVA: 0x00004334 File Offset: 0x00002534
		[Token(Token = "0x6000255")]
		[Address(RVA = "0xFCF820", Offset = "0xFCEC20", VA = "0x10FCF820", Slot = "7")]
		public int CompareTo(ObscuredULong other)
		{
			return 0;
		}

		// Token: 0x0600026C RID: 620 RVA: 0x0000434C File Offset: 0x0000254C
		[Token(Token = "0x6000256")]
		[Address(RVA = "0xFCF7C0", Offset = "0xFCEBC0", VA = "0x10FCF7C0", Slot = "8")]
		public int CompareTo(ulong other)
		{
			return 0;
		}

		// Token: 0x0600026D RID: 621 RVA: 0x00004364 File Offset: 0x00002564
		[Token(Token = "0x6000257")]
		[Address(RVA = "0xFCF7F0", Offset = "0xFCEBF0", VA = "0x10FCF7F0", Slot = "9")]
		public int CompareTo(object obj)
		{
			return 0;
		}

		// Token: 0x0600026E RID: 622 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000258")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		[Obsolete]
		public static void SetNewCryptoKey(ulong newKey)
		{
		}

		// Token: 0x0600026F RID: 623 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000259")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		[Obsolete]
		public void ApplyNewCryptoKey()
		{
		}

		// Token: 0x06000270 RID: 624 RVA: 0x0000437C File Offset: 0x0000257C
		[Token(Token = "0x600025A")]
		[Address(RVA = "0xFCF8B0", Offset = "0xFCECB0", VA = "0x10FCF8B0")]
		[Obsolete]
		public static ulong Encrypt(ulong value)
		{
			return 0UL;
		}

		// Token: 0x06000271 RID: 625 RVA: 0x00004394 File Offset: 0x00002594
		[Token(Token = "0x600025B")]
		[Address(RVA = "0xFCF860", Offset = "0xFCEC60", VA = "0x10FCF860")]
		[Obsolete]
		public static ulong Decrypt(ulong value)
		{
			return 0UL;
		}

		// Token: 0x06000272 RID: 626 RVA: 0x000043AC File Offset: 0x000025AC
		[Token(Token = "0x600025C")]
		[Address(RVA = "0xFCFAB0", Offset = "0xFCEEB0", VA = "0x10FCFAB0")]
		[Obsolete]
		public static ObscuredULong FromEncrypted(ulong encrypted)
		{
			return default(ObscuredULong);
		}

		// Token: 0x06000273 RID: 627 RVA: 0x000043C4 File Offset: 0x000025C4
		[Token(Token = "0x600025D")]
		[Address(RVA = "0xFCFB70", Offset = "0xFCEF70", VA = "0x10FCFB70")]
		[Obsolete]
		public ulong GetEncrypted()
		{
			return 0UL;
		}

		// Token: 0x06000274 RID: 628 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x600025E")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		[Obsolete]
		public void SetEncrypted(ulong encrypted)
		{
		}

		// Token: 0x0400009A RID: 154
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000077")]
		[SerializeField]
		private ulong currentCryptoKey;

		// Token: 0x0400009B RID: 155
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000078")]
		[SerializeField]
		private ulong hiddenValue;

		// Token: 0x0400009C RID: 156
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000079")]
		[SerializeField]
		private bool inited;

		// Token: 0x0400009D RID: 157
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400007A")]
		[SerializeField]
		private ulong fakeValue;

		// Token: 0x0400009E RID: 158
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400007B")]
		[SerializeField]
		private bool fakeValueActive;
	}
}
