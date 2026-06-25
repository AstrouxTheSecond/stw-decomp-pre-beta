using System;
using Cpp2IlInjected;

namespace CodeStage.AntiCheat.ObscuredTypes
{
	// Token: 0x0200000E RID: 14
	[Token(Token = "0x200000C")]
	[Serializable]
	public struct ObscuredByte : IObscuredType, IFormattable, IEquatable<ObscuredByte>, IComparable<ObscuredByte>, IComparable<byte>, IComparable
	{
		// Token: 0x060000A8 RID: 168 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60000A8")]
		[Address(RVA = "0x911100", Offset = "0x910500", VA = "0x10911100")]
		private ObscuredByte(byte value)
		{
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x0000275C File Offset: 0x0000095C
		[Token(Token = "0x60000A9")]
		[Address(RVA = "0x910BD0", Offset = "0x90FFD0", VA = "0x10910BD0")]
		public static byte Encrypt(byte value, byte key)
		{
			return 0;
		}

		// Token: 0x060000AA RID: 170 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60000AA")]
		[Address(RVA = "0x910B90", Offset = "0x90FF90", VA = "0x10910B90")]
		public static void Encrypt(byte[] value, byte key)
		{
		}

		// Token: 0x060000AB RID: 171 RVA: 0x00002774 File Offset: 0x00000974
		[Token(Token = "0x60000AB")]
		[Address(RVA = "0x910BD0", Offset = "0x90FFD0", VA = "0x10910BD0")]
		public static byte Decrypt(byte value, byte key)
		{
			return 0;
		}

		// Token: 0x060000AC RID: 172 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60000AC")]
		[Address(RVA = "0x910B90", Offset = "0x90FF90", VA = "0x10910B90")]
		public static void Decrypt(byte[] value, byte key)
		{
		}

		// Token: 0x060000AD RID: 173 RVA: 0x0000278C File Offset: 0x0000098C
		[Token(Token = "0x60000AD")]
		[Address(RVA = "0x910DD0", Offset = "0x9101D0", VA = "0x10910DD0")]
		public static ObscuredByte FromEncrypted(byte encrypted, byte key)
		{
			return default(ObscuredByte);
		}

		// Token: 0x060000AE RID: 174 RVA: 0x000027A4 File Offset: 0x000009A4
		[Token(Token = "0x60000AE")]
		[Address(RVA = "0x9107F0", Offset = "0x90FBF0", VA = "0x109107F0")]
		public static byte GenerateKey()
		{
			return 0;
		}

		// Token: 0x060000AF RID: 175 RVA: 0x000027BC File Offset: 0x000009BC
		[Token(Token = "0x60000AF")]
		[Address(RVA = "0x910E30", Offset = "0x910230", VA = "0x10910E30")]
		public byte GetEncrypted(out byte key)
		{
			return 0;
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60000B0")]
		[Address(RVA = "0x910FF0", Offset = "0x9103F0", VA = "0x10910FF0")]
		public void SetEncrypted(byte encrypted, byte key)
		{
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x000027D4 File Offset: 0x000009D4
		[Token(Token = "0x60000B1")]
		[Address(RVA = "0x910E20", Offset = "0x910220", VA = "0x10910E20")]
		public byte GetDecrypted()
		{
			return 0;
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60000B2")]
		[Address(RVA = "0x910FC0", Offset = "0x9103C0", VA = "0x10910FC0", Slot = "4")]
		public void RandomizeCryptoKey()
		{
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x000027EC File Offset: 0x000009EC
		[Token(Token = "0x60000B3")]
		[Address(RVA = "0x910F20", Offset = "0x910320", VA = "0x10910F20")]
		private byte InternalDecrypt()
		{
			return 0;
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x00002804 File Offset: 0x00000A04
		[Token(Token = "0x60000B4")]
		[Address(RVA = "0x9111D0", Offset = "0x9105D0", VA = "0x109111D0")]
		public static implicit operator ObscuredByte(byte value)
		{
			return default(ObscuredByte);
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x0000281C File Offset: 0x00000A1C
		[Token(Token = "0x60000B5")]
		[Address(RVA = "0x9111B0", Offset = "0x9105B0", VA = "0x109111B0")]
		public static implicit operator byte(ObscuredByte value)
		{
			return 0;
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x00002834 File Offset: 0x00000A34
		[Token(Token = "0x60000B6")]
		[Address(RVA = "0x911230", Offset = "0x910630", VA = "0x10911230")]
		public static ObscuredByte operator ++(ObscuredByte input)
		{
			return default(ObscuredByte);
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x0000284C File Offset: 0x00000A4C
		[Token(Token = "0x60000B7")]
		[Address(RVA = "0x911150", Offset = "0x910550", VA = "0x10911150")]
		public static ObscuredByte operator --(ObscuredByte input)
		{
			return default(ObscuredByte);
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x00002864 File Offset: 0x00000A64
		[Token(Token = "0x60000B8")]
		[Address(RVA = "0x910ED0", Offset = "0x9102D0", VA = "0x10910ED0")]
		private static ObscuredByte Increment(ObscuredByte input, int increment)
		{
			return default(ObscuredByte);
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x0000287C File Offset: 0x00000A7C
		[Token(Token = "0x60000B9")]
		[Address(RVA = "0x910EA0", Offset = "0x9102A0", VA = "0x10910EA0", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x060000BA RID: 186 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000BA")]
		[Address(RVA = "0x911070", Offset = "0x910470", VA = "0x10911070", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x060000BB RID: 187 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000BB")]
		[Address(RVA = "0x9110D0", Offset = "0x9104D0", VA = "0x109110D0")]
		public string ToString(string format)
		{
			return null;
		}

		// Token: 0x060000BC RID: 188 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000BC")]
		[Address(RVA = "0x9110A0", Offset = "0x9104A0", VA = "0x109110A0")]
		public string ToString(IFormatProvider provider)
		{
			return null;
		}

		// Token: 0x060000BD RID: 189 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000BD")]
		[Address(RVA = "0x911040", Offset = "0x910440", VA = "0x10911040", Slot = "5")]
		public string ToString(string format, IFormatProvider provider)
		{
			return null;
		}

		// Token: 0x060000BE RID: 190 RVA: 0x00002894 File Offset: 0x00000A94
		[Token(Token = "0x60000BE")]
		[Address(RVA = "0x910CD0", Offset = "0x9100D0", VA = "0x10910CD0", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		// Token: 0x060000BF RID: 191 RVA: 0x000028AC File Offset: 0x00000AAC
		[Token(Token = "0x60000BF")]
		[Address(RVA = "0x910C80", Offset = "0x910080", VA = "0x10910C80", Slot = "6")]
		public bool Equals(ObscuredByte obj)
		{
			return default(bool);
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x000028C4 File Offset: 0x00000AC4
		[Token(Token = "0x60000C0")]
		[Address(RVA = "0x910AF0", Offset = "0x90FEF0", VA = "0x10910AF0", Slot = "7")]
		public int CompareTo(ObscuredByte other)
		{
			return 0;
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x000028DC File Offset: 0x00000ADC
		[Token(Token = "0x60000C1")]
		[Address(RVA = "0x910B60", Offset = "0x90FF60", VA = "0x10910B60", Slot = "8")]
		public int CompareTo(byte other)
		{
			return 0;
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x000028F4 File Offset: 0x00000AF4
		[Token(Token = "0x60000C2")]
		[Address(RVA = "0x910B30", Offset = "0x90FF30", VA = "0x10910B30", Slot = "9")]
		public int CompareTo(object obj)
		{
			return 0;
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60000C3")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		[Obsolete]
		public static void SetNewCryptoKey(byte newKey)
		{
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60000C4")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		[Obsolete]
		public void ApplyNewCryptoKey()
		{
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x0000290C File Offset: 0x00000B0C
		[Token(Token = "0x60000C5")]
		[Address(RVA = "0x910BE0", Offset = "0x90FFE0", VA = "0x10910BE0")]
		[Obsolete]
		public static byte EncryptDecrypt(byte value)
		{
			return 0;
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x00002924 File Offset: 0x00000B24
		[Token(Token = "0x60000C6")]
		[Address(RVA = "0x910C30", Offset = "0x910030", VA = "0x10910C30")]
		[Obsolete]
		public static byte EncryptDecrypt(byte[] value)
		{
			return 0;
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x0000293C File Offset: 0x00000B3C
		[Token(Token = "0x60000C7")]
		[Address(RVA = "0x910BD0", Offset = "0x90FFD0", VA = "0x10910BD0")]
		[Obsolete]
		public static byte EncryptDecrypt(byte value, byte key)
		{
			return 0;
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60000C8")]
		[Address(RVA = "0x910B90", Offset = "0x90FF90", VA = "0x10910B90")]
		[Obsolete]
		public static void EncryptDecrypt(byte[] value, byte key)
		{
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x00002954 File Offset: 0x00000B54
		[Token(Token = "0x60000C9")]
		[Address(RVA = "0x910D80", Offset = "0x910180", VA = "0x10910D80")]
		[Obsolete]
		public static ObscuredByte FromEncrypted(byte encrypted)
		{
			return default(ObscuredByte);
		}

		// Token: 0x060000CA RID: 202 RVA: 0x0000296C File Offset: 0x00000B6C
		[Token(Token = "0x60000CA")]
		[Address(RVA = "0x910E50", Offset = "0x910250", VA = "0x10910E50")]
		[Obsolete]
		public byte GetEncrypted()
		{
			return 0;
		}

		// Token: 0x060000CB RID: 203 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60000CB")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		[Obsolete]
		public void SetEncrypted(byte encrypted)
		{
		}

		// Token: 0x0400004B RID: 75
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000036")]
		private byte currentCryptoKey;

		// Token: 0x0400004C RID: 76
		[FieldOffset(Offset = "0x1")]
		[Token(Token = "0x4000037")]
		private byte hiddenValue;

		// Token: 0x0400004D RID: 77
		[FieldOffset(Offset = "0x2")]
		[Token(Token = "0x4000038")]
		private bool inited;

		// Token: 0x0400004E RID: 78
		[FieldOffset(Offset = "0x3")]
		[Token(Token = "0x4000039")]
		private byte fakeValue;

		// Token: 0x0400004F RID: 79
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x400003A")]
		private bool fakeValueActive;
	}
}
