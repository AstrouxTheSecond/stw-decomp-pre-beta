using System;
using Cpp2IlInjected;
using UnityEngine;

namespace CodeStage.AntiCheat.ObscuredTypes
{
	// Token: 0x02000016 RID: 22
	[Token(Token = "0x2000011")]
	[Serializable]
	public struct ObscuredInt : IObscuredType, IFormattable, IEquatable<ObscuredInt>, IComparable<ObscuredInt>, IComparable<int>, IComparable
	{
		// Token: 0x06000165 RID: 357 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x600014F")]
		[Address(RVA = "0x914370", Offset = "0x913770", VA = "0x10914370")]
		private ObscuredInt(int value)
		{
		}

		// Token: 0x06000166 RID: 358 RVA: 0x0000344C File Offset: 0x0000164C
		[Token(Token = "0x6000150")]
		[Address(RVA = "0x911330", Offset = "0x910730", VA = "0x10911330")]
		public static int Encrypt(int value, int key)
		{
			return 0;
		}

		// Token: 0x06000167 RID: 359 RVA: 0x00003464 File Offset: 0x00001664
		[Token(Token = "0x6000151")]
		[Address(RVA = "0x911330", Offset = "0x910730", VA = "0x10911330")]
		public static int Decrypt(int value, int key)
		{
			return 0;
		}

		// Token: 0x06000168 RID: 360 RVA: 0x0000347C File Offset: 0x0000167C
		[Token(Token = "0x6000152")]
		[Address(RVA = "0x914040", Offset = "0x913440", VA = "0x10914040")]
		public static ObscuredInt FromEncrypted(int encrypted, int key)
		{
			return default(ObscuredInt);
		}

		// Token: 0x06000169 RID: 361 RVA: 0x00003494 File Offset: 0x00001694
		[Token(Token = "0x6000153")]
		[Address(RVA = "0x913850", Offset = "0x912C50", VA = "0x10913850")]
		public static int GenerateKey()
		{
			return 0;
		}

		// Token: 0x0600016A RID: 362 RVA: 0x000034AC File Offset: 0x000016AC
		[Token(Token = "0x6000154")]
		[Address(RVA = "0x913870", Offset = "0x912C70", VA = "0x10913870")]
		public int GetEncrypted(out int key)
		{
			return 0;
		}

		// Token: 0x0600016B RID: 363 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000155")]
		[Address(RVA = "0x914260", Offset = "0x913660", VA = "0x10914260")]
		public void SetEncrypted(int encrypted, int key)
		{
		}

		// Token: 0x0600016C RID: 364 RVA: 0x000034C4 File Offset: 0x000016C4
		[Token(Token = "0x6000156")]
		[Address(RVA = "0x914090", Offset = "0x913490", VA = "0x10914090")]
		public int GetDecrypted()
		{
			return 0;
		}

		// Token: 0x0600016D RID: 365 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000157")]
		[Address(RVA = "0x914230", Offset = "0x913630", VA = "0x10914230", Slot = "4")]
		public void RandomizeCryptoKey()
		{
		}

		// Token: 0x0600016E RID: 366 RVA: 0x000034DC File Offset: 0x000016DC
		[Token(Token = "0x6000158")]
		[Address(RVA = "0x914180", Offset = "0x913580", VA = "0x10914180")]
		private int InternalDecrypt()
		{
			return 0;
		}

		// Token: 0x0600016F RID: 367 RVA: 0x000034F4 File Offset: 0x000016F4
		[Token(Token = "0x6000159")]
		[Address(RVA = "0x9144C0", Offset = "0x9138C0", VA = "0x109144C0")]
		public static implicit operator ObscuredInt(int value)
		{
			return default(ObscuredInt);
		}

		// Token: 0x06000170 RID: 368 RVA: 0x0000350C File Offset: 0x0000170C
		[Token(Token = "0x600015A")]
		[Address(RVA = "0x9145B0", Offset = "0x9139B0", VA = "0x109145B0")]
		public static implicit operator int(ObscuredInt value)
		{
			return 0;
		}

		// Token: 0x06000171 RID: 369 RVA: 0x00003524 File Offset: 0x00001724
		[Token(Token = "0x600015B")]
		[Address(RVA = "0x914510", Offset = "0x913910", VA = "0x10914510")]
		public static implicit operator ObscuredFloat(ObscuredInt value)
		{
			return default(ObscuredFloat);
		}

		// Token: 0x06000172 RID: 370 RVA: 0x0000353C File Offset: 0x0000173C
		[Token(Token = "0x600015C")]
		[Address(RVA = "0x914450", Offset = "0x913850", VA = "0x10914450")]
		public static implicit operator ObscuredDouble(ObscuredInt value)
		{
			return default(ObscuredDouble);
		}

		// Token: 0x06000173 RID: 371 RVA: 0x00003554 File Offset: 0x00001754
		[Token(Token = "0x600015D")]
		[Address(RVA = "0x914410", Offset = "0x913810", VA = "0x10914410")]
		public static explicit operator ObscuredUInt(ObscuredInt value)
		{
			return default(ObscuredUInt);
		}

		// Token: 0x06000174 RID: 372 RVA: 0x0000356C File Offset: 0x0000176C
		[Token(Token = "0x600015E")]
		[Address(RVA = "0x9145D0", Offset = "0x9139D0", VA = "0x109145D0")]
		public static ObscuredInt operator ++(ObscuredInt input)
		{
			return default(ObscuredInt);
		}

		// Token: 0x06000175 RID: 373 RVA: 0x00003584 File Offset: 0x00001784
		[Token(Token = "0x600015F")]
		[Address(RVA = "0x9143B0", Offset = "0x9137B0", VA = "0x109143B0")]
		public static ObscuredInt operator --(ObscuredInt input)
		{
			return default(ObscuredInt);
		}

		// Token: 0x06000176 RID: 374 RVA: 0x0000359C File Offset: 0x0000179C
		[Token(Token = "0x6000160")]
		[Address(RVA = "0x914120", Offset = "0x913520", VA = "0x10914120")]
		private static ObscuredInt Increment(ObscuredInt input, int increment)
		{
			return default(ObscuredInt);
		}

		// Token: 0x06000177 RID: 375 RVA: 0x000035B4 File Offset: 0x000017B4
		[Token(Token = "0x6000161")]
		[Address(RVA = "0x9140F0", Offset = "0x9134F0", VA = "0x109140F0", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x06000178 RID: 376 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000162")]
		[Address(RVA = "0x9142E0", Offset = "0x9136E0", VA = "0x109142E0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x06000179 RID: 377 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000163")]
		[Address(RVA = "0x9142B0", Offset = "0x9136B0", VA = "0x109142B0")]
		public string ToString(string format)
		{
			return null;
		}

		// Token: 0x0600017A RID: 378 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000164")]
		[Address(RVA = "0x914340", Offset = "0x913740", VA = "0x10914340")]
		public string ToString(IFormatProvider provider)
		{
			return null;
		}

		// Token: 0x0600017B RID: 379 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000165")]
		[Address(RVA = "0x914310", Offset = "0x913710", VA = "0x10914310", Slot = "5")]
		public string ToString(string format, IFormatProvider provider)
		{
			return null;
		}

		// Token: 0x0600017C RID: 380 RVA: 0x000035CC File Offset: 0x000017CC
		[Token(Token = "0x6000166")]
		[Address(RVA = "0x913F30", Offset = "0x913330", VA = "0x10913F30", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		// Token: 0x0600017D RID: 381 RVA: 0x000035E4 File Offset: 0x000017E4
		[Token(Token = "0x6000167")]
		[Address(RVA = "0x913EF0", Offset = "0x9132F0", VA = "0x10913EF0", Slot = "6")]
		public bool Equals(ObscuredInt obj)
		{
			return default(bool);
		}

		// Token: 0x0600017E RID: 382 RVA: 0x000035FC File Offset: 0x000017FC
		[Token(Token = "0x6000168")]
		[Address(RVA = "0x913DC0", Offset = "0x9131C0", VA = "0x10913DC0", Slot = "7")]
		public int CompareTo(ObscuredInt other)
		{
			return 0;
		}

		// Token: 0x0600017F RID: 383 RVA: 0x00003614 File Offset: 0x00001814
		[Token(Token = "0x6000169")]
		[Address(RVA = "0x913DF0", Offset = "0x9131F0", VA = "0x10913DF0", Slot = "8")]
		public int CompareTo(int other)
		{
			return 0;
		}

		// Token: 0x06000180 RID: 384 RVA: 0x0000362C File Offset: 0x0000182C
		[Token(Token = "0x600016A")]
		[Address(RVA = "0x913E20", Offset = "0x913220", VA = "0x10913E20", Slot = "9")]
		public int CompareTo(object obj)
		{
			return 0;
		}

		// Token: 0x06000181 RID: 385 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x600016B")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		[Obsolete]
		public static void SetNewCryptoKey(int newKey)
		{
		}

		// Token: 0x06000182 RID: 386 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x600016C")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		[Obsolete]
		public void ApplyNewCryptoKey()
		{
		}

		// Token: 0x06000183 RID: 387 RVA: 0x00003644 File Offset: 0x00001844
		[Token(Token = "0x600016D")]
		[Address(RVA = "0x913EA0", Offset = "0x9132A0", VA = "0x10913EA0")]
		[Obsolete]
		public static int Encrypt(int value)
		{
			return 0;
		}

		// Token: 0x06000184 RID: 388 RVA: 0x0000365C File Offset: 0x0000185C
		[Token(Token = "0x600016E")]
		[Address(RVA = "0x913E50", Offset = "0x913250", VA = "0x10913E50")]
		[Obsolete]
		public static int Decrypt(int value)
		{
			return 0;
		}

		// Token: 0x06000185 RID: 389 RVA: 0x00003674 File Offset: 0x00001874
		[Token(Token = "0x600016F")]
		[Address(RVA = "0x913FF0", Offset = "0x9133F0", VA = "0x10913FF0")]
		[Obsolete]
		public static ObscuredInt FromEncrypted(int encrypted)
		{
			return default(ObscuredInt);
		}

		// Token: 0x06000186 RID: 390 RVA: 0x0000368C File Offset: 0x0000188C
		[Token(Token = "0x6000170")]
		[Address(RVA = "0x9140A0", Offset = "0x9134A0", VA = "0x109140A0")]
		[Obsolete]
		public int GetEncrypted()
		{
			return 0;
		}

		// Token: 0x06000187 RID: 391 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000171")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		[Obsolete]
		public void SetEncrypted(int encrypted)
		{
		}

		// Token: 0x04000070 RID: 112
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000051")]
		[SerializeField]
		private int currentCryptoKey;

		// Token: 0x04000071 RID: 113
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000052")]
		[SerializeField]
		private int hiddenValue;

		// Token: 0x04000072 RID: 114
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000053")]
		[SerializeField]
		private bool inited;

		// Token: 0x04000073 RID: 115
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000054")]
		[SerializeField]
		private int fakeValue;

		// Token: 0x04000074 RID: 116
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000055")]
		[SerializeField]
		private bool fakeValueActive;
	}
}
