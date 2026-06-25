using System;
using Cpp2IlInjected;
using UnityEngine;

namespace CodeStage.AntiCheat.ObscuredTypes
{
	// Token: 0x02000017 RID: 23
	[Token(Token = "0x2000012")]
	[Serializable]
	public struct ObscuredLong : IObscuredType, IFormattable, IEquatable<ObscuredLong>, IComparable<ObscuredLong>, IComparable<long>, IComparable
	{
		// Token: 0x06000188 RID: 392 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000172")]
		[Address(RVA = "0x914D20", Offset = "0x914120", VA = "0x10914D20")]
		private ObscuredLong(long value)
		{
		}

		// Token: 0x06000189 RID: 393 RVA: 0x000036A4 File Offset: 0x000018A4
		[Token(Token = "0x6000173")]
		[Address(RVA = "0x9146D0", Offset = "0x913AD0", VA = "0x109146D0")]
		public static long Encrypt(long value, long key)
		{
			return 0L;
		}

		// Token: 0x0600018A RID: 394 RVA: 0x000036BC File Offset: 0x000018BC
		[Token(Token = "0x6000174")]
		[Address(RVA = "0x9146D0", Offset = "0x913AD0", VA = "0x109146D0")]
		public static long Decrypt(long value, long key)
		{
			return 0L;
		}

		// Token: 0x0600018B RID: 395 RVA: 0x000036D4 File Offset: 0x000018D4
		[Token(Token = "0x6000175")]
		[Address(RVA = "0x914990", Offset = "0x913D90", VA = "0x10914990")]
		public static ObscuredLong FromEncrypted(long encrypted, long key)
		{
			return default(ObscuredLong);
		}

		// Token: 0x0600018C RID: 396 RVA: 0x000036EC File Offset: 0x000018EC
		[Token(Token = "0x6000176")]
		[Address(RVA = "0x912340", Offset = "0x911740", VA = "0x10912340")]
		public static long GenerateKey()
		{
			return 0L;
		}

		// Token: 0x0600018D RID: 397 RVA: 0x00003704 File Offset: 0x00001904
		[Token(Token = "0x6000177")]
		[Address(RVA = "0x912EE0", Offset = "0x9122E0", VA = "0x10912EE0")]
		public long GetEncrypted(out long key)
		{
			return 0L;
		}

		// Token: 0x0600018E RID: 398 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000178")]
		[Address(RVA = "0x914C00", Offset = "0x914000", VA = "0x10914C00")]
		public void SetEncrypted(long encrypted, long key)
		{
		}

		// Token: 0x0600018F RID: 399 RVA: 0x0000371C File Offset: 0x0000191C
		[Token(Token = "0x6000179")]
		[Address(RVA = "0x9149F0", Offset = "0x913DF0", VA = "0x109149F0")]
		public long GetDecrypted()
		{
			return 0L;
		}

		// Token: 0x06000190 RID: 400 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x600017A")]
		[Address(RVA = "0x914BC0", Offset = "0x913FC0", VA = "0x10914BC0", Slot = "4")]
		public void RandomizeCryptoKey()
		{
		}

		// Token: 0x06000191 RID: 401 RVA: 0x00003734 File Offset: 0x00001934
		[Token(Token = "0x600017B")]
		[Address(RVA = "0x914AF0", Offset = "0x913EF0", VA = "0x10914AF0")]
		private long InternalDecrypt()
		{
			return 0L;
		}

		// Token: 0x06000192 RID: 402 RVA: 0x0000374C File Offset: 0x0000194C
		[Token(Token = "0x600017C")]
		[Address(RVA = "0x914DF0", Offset = "0x9141F0", VA = "0x10914DF0")]
		public static implicit operator ObscuredLong(long value)
		{
			return default(ObscuredLong);
		}

		// Token: 0x06000193 RID: 403 RVA: 0x00003764 File Offset: 0x00001964
		[Token(Token = "0x600017D")]
		[Address(RVA = "0x914DD0", Offset = "0x9141D0", VA = "0x10914DD0")]
		public static implicit operator long(ObscuredLong value)
		{
			return 0L;
		}

		// Token: 0x06000194 RID: 404 RVA: 0x0000377C File Offset: 0x0000197C
		[Token(Token = "0x600017E")]
		[Address(RVA = "0x914E60", Offset = "0x914260", VA = "0x10914E60")]
		public static ObscuredLong operator ++(ObscuredLong input)
		{
			return default(ObscuredLong);
		}

		// Token: 0x06000195 RID: 405 RVA: 0x00003794 File Offset: 0x00001994
		[Token(Token = "0x600017F")]
		[Address(RVA = "0x914D80", Offset = "0x914180", VA = "0x10914D80")]
		public static ObscuredLong operator --(ObscuredLong input)
		{
			return default(ObscuredLong);
		}

		// Token: 0x06000196 RID: 406 RVA: 0x000037AC File Offset: 0x000019AC
		[Token(Token = "0x6000180")]
		[Address(RVA = "0x914A80", Offset = "0x913E80", VA = "0x10914A80")]
		private static ObscuredLong Increment(ObscuredLong input, int increment)
		{
			return default(ObscuredLong);
		}

		// Token: 0x06000197 RID: 407 RVA: 0x000037C4 File Offset: 0x000019C4
		[Token(Token = "0x6000181")]
		[Address(RVA = "0x914A50", Offset = "0x913E50", VA = "0x10914A50", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x06000198 RID: 408 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000182")]
		[Address(RVA = "0x914CF0", Offset = "0x9140F0", VA = "0x10914CF0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x06000199 RID: 409 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000183")]
		[Address(RVA = "0x914C90", Offset = "0x914090", VA = "0x10914C90")]
		public string ToString(string format)
		{
			return null;
		}

		// Token: 0x0600019A RID: 410 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000184")]
		[Address(RVA = "0x914CC0", Offset = "0x9140C0", VA = "0x10914CC0")]
		public string ToString(IFormatProvider provider)
		{
			return null;
		}

		// Token: 0x0600019B RID: 411 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000185")]
		[Address(RVA = "0x914C60", Offset = "0x914060", VA = "0x10914C60", Slot = "5")]
		public string ToString(string format, IFormatProvider provider)
		{
			return null;
		}

		// Token: 0x0600019C RID: 412 RVA: 0x000037DC File Offset: 0x000019DC
		[Token(Token = "0x6000186")]
		[Address(RVA = "0x914790", Offset = "0x913B90", VA = "0x10914790", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		// Token: 0x0600019D RID: 413 RVA: 0x000037F4 File Offset: 0x000019F4
		[Token(Token = "0x6000187")]
		[Address(RVA = "0x9148E0", Offset = "0x913CE0", VA = "0x109148E0", Slot = "6")]
		public bool Equals(ObscuredLong obj)
		{
			return default(bool);
		}

		// Token: 0x0600019E RID: 414 RVA: 0x0000380C File Offset: 0x00001A0C
		[Token(Token = "0x6000188")]
		[Address(RVA = "0x914660", Offset = "0x913A60", VA = "0x10914660", Slot = "7")]
		public int CompareTo(ObscuredLong other)
		{
			return 0;
		}

		// Token: 0x0600019F RID: 415 RVA: 0x00003824 File Offset: 0x00001A24
		[Token(Token = "0x6000189")]
		[Address(RVA = "0x914630", Offset = "0x913A30", VA = "0x10914630", Slot = "8")]
		public int CompareTo(long other)
		{
			return 0;
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x0000383C File Offset: 0x00001A3C
		[Token(Token = "0x600018A")]
		[Address(RVA = "0x9146A0", Offset = "0x913AA0", VA = "0x109146A0", Slot = "9")]
		public int CompareTo(object obj)
		{
			return 0;
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x600018B")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		[Obsolete]
		public static void SetNewCryptoKey(long newKey)
		{
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x600018C")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		[Obsolete]
		public void ApplyNewCryptoKey()
		{
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x00003854 File Offset: 0x00001A54
		[Token(Token = "0x600018D")]
		[Address(RVA = "0x914740", Offset = "0x913B40", VA = "0x10914740")]
		[Obsolete]
		public static long Encrypt(long value)
		{
			return 0L;
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x0000386C File Offset: 0x00001A6C
		[Token(Token = "0x600018E")]
		[Address(RVA = "0x9146F0", Offset = "0x913AF0", VA = "0x109146F0")]
		[Obsolete]
		public static long Decrypt(long value)
		{
			return 0L;
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x00003884 File Offset: 0x00001A84
		[Token(Token = "0x600018F")]
		[Address(RVA = "0x914940", Offset = "0x913D40", VA = "0x10914940")]
		[Obsolete]
		public static ObscuredLong FromEncrypted(long encrypted)
		{
			return default(ObscuredLong);
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x0000389C File Offset: 0x00001A9C
		[Token(Token = "0x6000190")]
		[Address(RVA = "0x914A00", Offset = "0x913E00", VA = "0x10914A00")]
		[Obsolete]
		public long GetEncrypted()
		{
			return 0L;
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000191")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		[Obsolete]
		public void SetEncrypted(long encrypted)
		{
		}

		// Token: 0x04000075 RID: 117
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000056")]
		[SerializeField]
		private long currentCryptoKey;

		// Token: 0x04000076 RID: 118
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000057")]
		[SerializeField]
		private long hiddenValue;

		// Token: 0x04000077 RID: 119
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000058")]
		[SerializeField]
		private bool inited;

		// Token: 0x04000078 RID: 120
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000059")]
		[SerializeField]
		private long fakeValue;

		// Token: 0x04000079 RID: 121
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400005A")]
		[SerializeField]
		private bool fakeValueActive;
	}
}
