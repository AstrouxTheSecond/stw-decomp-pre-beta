using System;
using Cpp2IlInjected;

namespace CodeStage.AntiCheat.ObscuredTypes
{
	// Token: 0x0200000F RID: 15
	[Token(Token = "0x200000D")]
	[Serializable]
	public struct ObscuredChar : IObscuredType, IEquatable<ObscuredChar>, IComparable<ObscuredChar>, IComparable<char>, IComparable
	{
		// Token: 0x060000CC RID: 204 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60000CC")]
		[Address(RVA = "0x911810", Offset = "0x910C10", VA = "0x10911810")]
		private ObscuredChar(char value)
		{
		}

		// Token: 0x060000CD RID: 205 RVA: 0x00002984 File Offset: 0x00000B84
		[Token(Token = "0x60000CD")]
		[Address(RVA = "0x911330", Offset = "0x910730", VA = "0x10911330")]
		public static char Encrypt(char value, char key)
		{
			return '\0';
		}

		// Token: 0x060000CE RID: 206 RVA: 0x0000299C File Offset: 0x00000B9C
		[Token(Token = "0x60000CE")]
		[Address(RVA = "0x911330", Offset = "0x910730", VA = "0x10911330")]
		public static char Decrypt(char value, char key)
		{
			return '\0';
		}

		// Token: 0x060000CF RID: 207 RVA: 0x000029B4 File Offset: 0x00000BB4
		[Token(Token = "0x60000CF")]
		[Address(RVA = "0x9114B0", Offset = "0x9108B0", VA = "0x109114B0")]
		public static ObscuredChar FromEncrypted(char encrypted, char key)
		{
			return default(ObscuredChar);
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x000029CC File Offset: 0x00000BCC
		[Token(Token = "0x60000D0")]
		[Address(RVA = "0x911560", Offset = "0x910960", VA = "0x10911560")]
		public static char GenerateKey()
		{
			return '\0';
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x000029E4 File Offset: 0x00000BE4
		[Token(Token = "0x60000D1")]
		[Address(RVA = "0x911580", Offset = "0x910980", VA = "0x10911580")]
		public char GetEncrypted(out char key)
		{
			return '\0';
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60000D2")]
		[Address(RVA = "0x911760", Offset = "0x910B60", VA = "0x10911760")]
		public void SetEncrypted(char encrypted, char key)
		{
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x000029FC File Offset: 0x00000BFC
		[Token(Token = "0x60000D3")]
		[Address(RVA = "0x911570", Offset = "0x910970", VA = "0x10911570")]
		public char GetDecrypted()
		{
			return '\0';
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60000D4")]
		[Address(RVA = "0x911730", Offset = "0x910B30", VA = "0x10911730", Slot = "4")]
		public void RandomizeCryptoKey()
		{
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x00002A14 File Offset: 0x00000C14
		[Token(Token = "0x60000D5")]
		[Address(RVA = "0x911680", Offset = "0x910A80", VA = "0x10911680")]
		private char InternalDecrypt()
		{
			return '\0';
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x00002A2C File Offset: 0x00000C2C
		[Token(Token = "0x60000D6")]
		[Address(RVA = "0x9118D0", Offset = "0x910CD0", VA = "0x109118D0")]
		public static implicit operator ObscuredChar(char value)
		{
			return default(ObscuredChar);
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x00002A44 File Offset: 0x00000C44
		[Token(Token = "0x60000D7")]
		[Address(RVA = "0x911930", Offset = "0x910D30", VA = "0x10911930")]
		public static implicit operator char(ObscuredChar value)
		{
			return '\0';
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x00002A5C File Offset: 0x00000C5C
		[Token(Token = "0x60000D8")]
		[Address(RVA = "0x911950", Offset = "0x910D50", VA = "0x10911950")]
		public static ObscuredChar operator ++(ObscuredChar input)
		{
			return default(ObscuredChar);
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x00002A74 File Offset: 0x00000C74
		[Token(Token = "0x60000D9")]
		[Address(RVA = "0x911860", Offset = "0x910C60", VA = "0x10911860")]
		public static ObscuredChar operator --(ObscuredChar input)
		{
			return default(ObscuredChar);
		}

		// Token: 0x060000DA RID: 218 RVA: 0x00002A8C File Offset: 0x00000C8C
		[Token(Token = "0x60000DA")]
		[Address(RVA = "0x911620", Offset = "0x910A20", VA = "0x10911620")]
		private static ObscuredChar Increment(ObscuredChar input, int increment)
		{
			return default(ObscuredChar);
		}

		// Token: 0x060000DB RID: 219 RVA: 0x00002AA4 File Offset: 0x00000CA4
		[Token(Token = "0x60000DB")]
		[Address(RVA = "0x9115F0", Offset = "0x9109F0", VA = "0x109115F0", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x060000DC RID: 220 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000DC")]
		[Address(RVA = "0x9117E0", Offset = "0x910BE0", VA = "0x109117E0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x060000DD RID: 221 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000DD")]
		[Address(RVA = "0x9117B0", Offset = "0x910BB0", VA = "0x109117B0")]
		public string ToString(IFormatProvider provider)
		{
			return null;
		}

		// Token: 0x060000DE RID: 222 RVA: 0x00002ABC File Offset: 0x00000CBC
		[Token(Token = "0x60000DE")]
		[Address(RVA = "0x9113E0", Offset = "0x9107E0", VA = "0x109113E0", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		// Token: 0x060000DF RID: 223 RVA: 0x00002AD4 File Offset: 0x00000CD4
		[Token(Token = "0x60000DF")]
		[Address(RVA = "0x911390", Offset = "0x910790", VA = "0x10911390", Slot = "5")]
		public bool Equals(ObscuredChar obj)
		{
			return default(bool);
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x00002AEC File Offset: 0x00000CEC
		[Token(Token = "0x60000E0")]
		[Address(RVA = "0x9112C0", Offset = "0x9106C0", VA = "0x109112C0", Slot = "6")]
		public int CompareTo(ObscuredChar other)
		{
			return 0;
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x00002B04 File Offset: 0x00000D04
		[Token(Token = "0x60000E1")]
		[Address(RVA = "0x911290", Offset = "0x910690", VA = "0x10911290", Slot = "7")]
		public int CompareTo(char other)
		{
			return 0;
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x00002B1C File Offset: 0x00000D1C
		[Token(Token = "0x60000E2")]
		[Address(RVA = "0x911300", Offset = "0x910700", VA = "0x10911300", Slot = "8")]
		public int CompareTo(object obj)
		{
			return 0;
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60000E3")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		[Obsolete]
		public static void SetNewCryptoKey(char newKey)
		{
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60000E4")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		[Obsolete]
		public void ApplyNewCryptoKey()
		{
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x00002B34 File Offset: 0x00000D34
		[Token(Token = "0x60000E5")]
		[Address(RVA = "0x911340", Offset = "0x910740", VA = "0x10911340")]
		[Obsolete]
		public static char EncryptDecrypt(char value)
		{
			return '\0';
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00002B4C File Offset: 0x00000D4C
		[Token(Token = "0x60000E6")]
		[Address(RVA = "0x911330", Offset = "0x910730", VA = "0x10911330")]
		[Obsolete]
		public static char EncryptDecrypt(char value, char key)
		{
			return '\0';
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x00002B64 File Offset: 0x00000D64
		[Token(Token = "0x60000E7")]
		[Address(RVA = "0x911510", Offset = "0x910910", VA = "0x10911510")]
		[Obsolete]
		public static ObscuredChar FromEncrypted(char encrypted)
		{
			return default(ObscuredChar);
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x00002B7C File Offset: 0x00000D7C
		[Token(Token = "0x60000E8")]
		[Address(RVA = "0x9115A0", Offset = "0x9109A0", VA = "0x109115A0")]
		[Obsolete]
		public char GetEncrypted()
		{
			return '\0';
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60000E9")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		[Obsolete]
		public void SetEncrypted(char encrypted)
		{
		}

		// Token: 0x04000050 RID: 80
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400003B")]
		private char currentCryptoKey;

		// Token: 0x04000051 RID: 81
		[FieldOffset(Offset = "0x2")]
		[Token(Token = "0x400003C")]
		private char hiddenValue;

		// Token: 0x04000052 RID: 82
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x400003D")]
		private bool inited;

		// Token: 0x04000053 RID: 83
		[FieldOffset(Offset = "0x6")]
		[Token(Token = "0x400003E")]
		private char fakeValue;

		// Token: 0x04000054 RID: 84
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400003F")]
		private bool fakeValueActive;
	}
}
