using System;
using Cpp2IlInjected;
using UnityEngine;

namespace CodeStage.AntiCheat.ObscuredTypes
{
	// Token: 0x0200001D RID: 29
	[Token(Token = "0x2000017")]
	[Serializable]
	public struct ObscuredUInt : IObscuredType, IFormattable, IEquatable<ObscuredUInt>, IComparable<ObscuredUInt>, IComparable<uint>, IComparable
	{
		// Token: 0x06000234 RID: 564 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x600021E")]
		[Address(RVA = "0xFCF5F0", Offset = "0xFCE9F0", VA = "0x10FCF5F0")]
		private ObscuredUInt(uint value)
		{
		}

		// Token: 0x06000235 RID: 565 RVA: 0x00003FA4 File Offset: 0x000021A4
		[Token(Token = "0x600021F")]
		[Address(RVA = "0x911330", Offset = "0x910730", VA = "0x10911330")]
		public static uint Encrypt(uint value, uint key)
		{
			return 0U;
		}

		// Token: 0x06000236 RID: 566 RVA: 0x00003FBC File Offset: 0x000021BC
		[Token(Token = "0x6000220")]
		[Address(RVA = "0x911330", Offset = "0x910730", VA = "0x10911330")]
		public static uint Decrypt(uint value, uint key)
		{
			return 0U;
		}

		// Token: 0x06000237 RID: 567 RVA: 0x00003FD4 File Offset: 0x000021D4
		[Token(Token = "0x6000221")]
		[Address(RVA = "0xFCF230", Offset = "0xFCE630", VA = "0x10FCF230")]
		public static ObscuredUInt FromEncrypted(uint encrypted, uint key)
		{
			return default(ObscuredUInt);
		}

		// Token: 0x06000238 RID: 568 RVA: 0x00003FEC File Offset: 0x000021EC
		[Token(Token = "0x6000222")]
		[Address(RVA = "0xFCF280", Offset = "0xFCE680", VA = "0x10FCF280")]
		public static uint GenerateKey()
		{
			return 0U;
		}

		// Token: 0x06000239 RID: 569 RVA: 0x00004004 File Offset: 0x00002204
		[Token(Token = "0x6000223")]
		[Address(RVA = "0x913870", Offset = "0x912C70", VA = "0x10913870")]
		public uint GetEncrypted(out uint key)
		{
			return 0U;
		}

		// Token: 0x0600023A RID: 570 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000224")]
		[Address(RVA = "0xFCF4E0", Offset = "0xFCE8E0", VA = "0x10FCF4E0")]
		public void SetEncrypted(uint encrypted, uint key)
		{
		}

		// Token: 0x0600023B RID: 571 RVA: 0x0000401C File Offset: 0x0000221C
		[Token(Token = "0x6000225")]
		[Address(RVA = "0xFCF2D0", Offset = "0xFCE6D0", VA = "0x10FCF2D0")]
		public uint GetDecrypted()
		{
			return 0U;
		}

		// Token: 0x0600023C RID: 572 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000226")]
		[Address(RVA = "0xFCF470", Offset = "0xFCE870", VA = "0x10FCF470", Slot = "4")]
		public void RandomizeCryptoKey()
		{
		}

		// Token: 0x0600023D RID: 573 RVA: 0x00004034 File Offset: 0x00002234
		[Token(Token = "0x6000227")]
		[Address(RVA = "0xFCF3C0", Offset = "0xFCE7C0", VA = "0x10FCF3C0")]
		private uint InternalDecrypt()
		{
			return 0U;
		}

		// Token: 0x0600023E RID: 574 RVA: 0x0000404C File Offset: 0x0000224C
		[Token(Token = "0x6000228")]
		[Address(RVA = "0xFCF730", Offset = "0xFCEB30", VA = "0x10FCF730")]
		public static implicit operator ObscuredUInt(uint value)
		{
			return default(ObscuredUInt);
		}

		// Token: 0x0600023F RID: 575 RVA: 0x00004064 File Offset: 0x00002264
		[Token(Token = "0x6000229")]
		[Address(RVA = "0xFCF710", Offset = "0xFCEB10", VA = "0x10FCF710")]
		public static implicit operator uint(ObscuredUInt value)
		{
			return 0U;
		}

		// Token: 0x06000240 RID: 576 RVA: 0x0000407C File Offset: 0x0000227C
		[Token(Token = "0x600022A")]
		[Address(RVA = "0xFCF6D0", Offset = "0xFCEAD0", VA = "0x10FCF6D0")]
		public static explicit operator ObscuredInt(ObscuredUInt value)
		{
			return default(ObscuredInt);
		}

		// Token: 0x06000241 RID: 577 RVA: 0x00004094 File Offset: 0x00002294
		[Token(Token = "0x600022B")]
		[Address(RVA = "0xFCF760", Offset = "0xFCEB60", VA = "0x10FCF760")]
		public static ObscuredUInt operator ++(ObscuredUInt input)
		{
			return default(ObscuredUInt);
		}

		// Token: 0x06000242 RID: 578 RVA: 0x000040AC File Offset: 0x000022AC
		[Token(Token = "0x600022C")]
		[Address(RVA = "0xFCF670", Offset = "0xFCEA70", VA = "0x10FCF670")]
		public static ObscuredUInt operator --(ObscuredUInt input)
		{
			return default(ObscuredUInt);
		}

		// Token: 0x06000243 RID: 579 RVA: 0x000040C4 File Offset: 0x000022C4
		[Token(Token = "0x600022D")]
		[Address(RVA = "0xFCF360", Offset = "0xFCE760", VA = "0x10FCF360")]
		private static ObscuredUInt Increment(ObscuredUInt input, int increment)
		{
			return default(ObscuredUInt);
		}

		// Token: 0x06000244 RID: 580 RVA: 0x000040DC File Offset: 0x000022DC
		[Token(Token = "0x600022E")]
		[Address(RVA = "0xFCF330", Offset = "0xFCE730", VA = "0x10FCF330", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x06000245 RID: 581 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600022F")]
		[Address(RVA = "0xFCF590", Offset = "0xFCE990", VA = "0x10FCF590", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x06000246 RID: 582 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000230")]
		[Address(RVA = "0xFCF5C0", Offset = "0xFCE9C0", VA = "0x10FCF5C0")]
		public string ToString(string format)
		{
			return null;
		}

		// Token: 0x06000247 RID: 583 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000231")]
		[Address(RVA = "0xFCF560", Offset = "0xFCE960", VA = "0x10FCF560")]
		public string ToString(IFormatProvider provider)
		{
			return null;
		}

		// Token: 0x06000248 RID: 584 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000232")]
		[Address(RVA = "0xFCF530", Offset = "0xFCE930", VA = "0x10FCF530", Slot = "5")]
		public string ToString(string format, IFormatProvider provider)
		{
			return null;
		}

		// Token: 0x06000249 RID: 585 RVA: 0x000040F4 File Offset: 0x000022F4
		[Token(Token = "0x6000233")]
		[Address(RVA = "0xFCF120", Offset = "0xFCE520", VA = "0x10FCF120", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		// Token: 0x0600024A RID: 586 RVA: 0x0000410C File Offset: 0x0000230C
		[Token(Token = "0x6000234")]
		[Address(RVA = "0x913EF0", Offset = "0x9132F0", VA = "0x10913EF0", Slot = "6")]
		public bool Equals(ObscuredUInt obj)
		{
			return default(bool);
		}

		// Token: 0x0600024B RID: 587 RVA: 0x00004124 File Offset: 0x00002324
		[Token(Token = "0x6000235")]
		[Address(RVA = "0xFCEFF0", Offset = "0xFCE3F0", VA = "0x10FCEFF0", Slot = "7")]
		public int CompareTo(ObscuredUInt other)
		{
			return 0;
		}

		// Token: 0x0600024C RID: 588 RVA: 0x0000413C File Offset: 0x0000233C
		[Token(Token = "0x6000236")]
		[Address(RVA = "0xFCF020", Offset = "0xFCE420", VA = "0x10FCF020", Slot = "8")]
		public int CompareTo(uint other)
		{
			return 0;
		}

		// Token: 0x0600024D RID: 589 RVA: 0x00004154 File Offset: 0x00002354
		[Token(Token = "0x6000237")]
		[Address(RVA = "0xFCF050", Offset = "0xFCE450", VA = "0x10FCF050", Slot = "9")]
		public int CompareTo(object obj)
		{
			return 0;
		}

		// Token: 0x0600024E RID: 590 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000238")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		[Obsolete]
		public static void SetNewCryptoKey(uint newKey)
		{
		}

		// Token: 0x0600024F RID: 591 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000239")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		[Obsolete]
		public void ApplyNewCryptoKey()
		{
		}

		// Token: 0x06000250 RID: 592 RVA: 0x0000416C File Offset: 0x0000236C
		[Token(Token = "0x600023A")]
		[Address(RVA = "0xFCF0D0", Offset = "0xFCE4D0", VA = "0x10FCF0D0")]
		[Obsolete]
		public static int Encrypt(uint value)
		{
			return 0;
		}

		// Token: 0x06000251 RID: 593 RVA: 0x00004184 File Offset: 0x00002384
		[Token(Token = "0x600023B")]
		[Address(RVA = "0xFCF080", Offset = "0xFCE480", VA = "0x10FCF080")]
		[Obsolete]
		public static int Decrypt(uint value)
		{
			return 0;
		}

		// Token: 0x06000252 RID: 594 RVA: 0x0000419C File Offset: 0x0000239C
		[Token(Token = "0x600023C")]
		[Address(RVA = "0xFCF1E0", Offset = "0xFCE5E0", VA = "0x10FCF1E0")]
		[Obsolete]
		public static ObscuredUInt FromEncrypted(uint encrypted)
		{
			return default(ObscuredUInt);
		}

		// Token: 0x06000253 RID: 595 RVA: 0x000041B4 File Offset: 0x000023B4
		[Token(Token = "0x600023D")]
		[Address(RVA = "0xFCF2E0", Offset = "0xFCE6E0", VA = "0x10FCF2E0")]
		[Obsolete]
		public uint GetEncrypted()
		{
			return 0U;
		}

		// Token: 0x06000254 RID: 596 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x600023E")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		[Obsolete]
		public void SetEncrypted(uint encrypted)
		{
		}

		// Token: 0x04000095 RID: 149
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000072")]
		[SerializeField]
		private uint currentCryptoKey;

		// Token: 0x04000096 RID: 150
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000073")]
		[SerializeField]
		private uint hiddenValue;

		// Token: 0x04000097 RID: 151
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000074")]
		[SerializeField]
		private bool inited;

		// Token: 0x04000098 RID: 152
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000075")]
		[SerializeField]
		private uint fakeValue;

		// Token: 0x04000099 RID: 153
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000076")]
		[SerializeField]
		private bool fakeValueActive;
	}
}
