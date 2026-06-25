using System;
using System.Runtime.InteropServices;
using CodeStage.AntiCheat.Common;
using Cpp2IlInjected;
using UnityEngine;

namespace CodeStage.AntiCheat.ObscuredTypes
{
	// Token: 0x02000010 RID: 16
	[Token(Token = "0x200000E")]
	[Serializable]
	public struct ObscuredDecimal : IObscuredType, IFormattable, IEquatable<ObscuredDecimal>, IComparable<ObscuredDecimal>, IComparable<decimal>, IComparable
	{
		// Token: 0x060000EA RID: 234 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60000EA")]
		[Address(RVA = "0x912860", Offset = "0x911C60", VA = "0x10912860")]
		private ObscuredDecimal(decimal value)
		{
		}

		// Token: 0x060000EB RID: 235 RVA: 0x00002B94 File Offset: 0x00000D94
		[Token(Token = "0x60000EB")]
		[Address(RVA = "0x912080", Offset = "0x911480", VA = "0x10912080")]
		public static decimal Encrypt(decimal value, long key)
		{
			return 0m;
		}

		// Token: 0x060000EC RID: 236 RVA: 0x00002BAC File Offset: 0x00000DAC
		[Token(Token = "0x60000EC")]
		[Address(RVA = "0x912080", Offset = "0x911480", VA = "0x10912080")]
		public static decimal Decrypt(decimal value, long key)
		{
			return 0m;
		}

		// Token: 0x060000ED RID: 237 RVA: 0x00002BC4 File Offset: 0x00000DC4
		[Token(Token = "0x60000ED")]
		[Address(RVA = "0x912270", Offset = "0x911670", VA = "0x10912270")]
		public static ObscuredDecimal FromEncrypted(decimal encrypted, long key)
		{
			return default(ObscuredDecimal);
		}

		// Token: 0x060000EE RID: 238 RVA: 0x00002BDC File Offset: 0x00000DDC
		[Token(Token = "0x60000EE")]
		[Address(RVA = "0x912340", Offset = "0x911740", VA = "0x10912340")]
		public static long GenerateKey()
		{
			return 0L;
		}

		// Token: 0x060000EF RID: 239 RVA: 0x00002BF4 File Offset: 0x00000DF4
		[Token(Token = "0x60000EF")]
		[Address(RVA = "0x912380", Offset = "0x911780", VA = "0x10912380")]
		public decimal GetEncrypted(out long key)
		{
			return 0m;
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60000F0")]
		[Address(RVA = "0x912730", Offset = "0x911B30", VA = "0x10912730")]
		public void SetEncrypted(decimal encrypted, long key)
		{
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x00002C0C File Offset: 0x00000E0C
		[Token(Token = "0x60000F1")]
		[Address(RVA = "0x912350", Offset = "0x911750", VA = "0x10912350")]
		public decimal GetDecrypted()
		{
			return 0m;
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60000F2")]
		[Address(RVA = "0x9126C0", Offset = "0x911AC0", VA = "0x109126C0", Slot = "4")]
		public void RandomizeCryptoKey()
		{
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x00002C24 File Offset: 0x00000E24
		[Token(Token = "0x60000F3")]
		[Address(RVA = "0x912080", Offset = "0x911480", VA = "0x10912080")]
		private static ACTkByte16 InternalEncrypt(decimal value, long key)
		{
			return default(ACTkByte16);
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x00002C3C File Offset: 0x00000E3C
		[Token(Token = "0x60000F4")]
		[Address(RVA = "0x912520", Offset = "0x911920", VA = "0x10912520")]
		private decimal InternalDecrypt()
		{
			return 0m;
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x00002C54 File Offset: 0x00000E54
		[Token(Token = "0x60000F5")]
		[Address(RVA = "0x912AE0", Offset = "0x911EE0", VA = "0x10912AE0")]
		public static implicit operator ObscuredDecimal(decimal value)
		{
			return default(ObscuredDecimal);
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x00002C6C File Offset: 0x00000E6C
		[Token(Token = "0x60000F6")]
		[Address(RVA = "0x912AB0", Offset = "0x911EB0", VA = "0x10912AB0")]
		public static implicit operator decimal(ObscuredDecimal value)
		{
			return 0m;
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x00002C84 File Offset: 0x00000E84
		[Token(Token = "0x60000F7")]
		[Address(RVA = "0x9129E0", Offset = "0x911DE0", VA = "0x109129E0")]
		public static explicit operator ObscuredDecimal(ObscuredFloat f)
		{
			return default(ObscuredDecimal);
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x00002C9C File Offset: 0x00000E9C
		[Token(Token = "0x60000F8")]
		[Address(RVA = "0x912B10", Offset = "0x911F10", VA = "0x10912B10")]
		public static ObscuredDecimal operator ++(ObscuredDecimal input)
		{
			return default(ObscuredDecimal);
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x00002CB4 File Offset: 0x00000EB4
		[Token(Token = "0x60000F9")]
		[Address(RVA = "0x912940", Offset = "0x911D40", VA = "0x10912940")]
		public static ObscuredDecimal operator --(ObscuredDecimal input)
		{
			return default(ObscuredDecimal);
		}

		// Token: 0x060000FA RID: 250 RVA: 0x00002CCC File Offset: 0x00000ECC
		[Token(Token = "0x60000FA")]
		[Address(RVA = "0x912430", Offset = "0x911830", VA = "0x10912430")]
		private static ObscuredDecimal Increment(ObscuredDecimal input, decimal increment)
		{
			return default(ObscuredDecimal);
		}

		// Token: 0x060000FB RID: 251 RVA: 0x00002CE4 File Offset: 0x00000EE4
		[Token(Token = "0x60000FB")]
		[Address(RVA = "0x912400", Offset = "0x911800", VA = "0x10912400", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x060000FC RID: 252 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000FC")]
		[Address(RVA = "0x912830", Offset = "0x911C30", VA = "0x10912830", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x060000FD RID: 253 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000FD")]
		[Address(RVA = "0x912790", Offset = "0x911B90", VA = "0x10912790")]
		public string ToString(string format)
		{
			return null;
		}

		// Token: 0x060000FE RID: 254 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000FE")]
		[Address(RVA = "0x9127C0", Offset = "0x911BC0", VA = "0x109127C0")]
		public string ToString(IFormatProvider provider)
		{
			return null;
		}

		// Token: 0x060000FF RID: 255 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000FF")]
		[Address(RVA = "0x9127F0", Offset = "0x911BF0", VA = "0x109127F0", Slot = "5")]
		public string ToString(string format, IFormatProvider provider)
		{
			return null;
		}

		// Token: 0x06000100 RID: 256 RVA: 0x00002CFC File Offset: 0x00000EFC
		[Token(Token = "0x6000100")]
		[Address(RVA = "0x912160", Offset = "0x911560", VA = "0x10912160", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		// Token: 0x06000101 RID: 257 RVA: 0x00002D14 File Offset: 0x00000F14
		[Token(Token = "0x6000101")]
		[Address(RVA = "0x912220", Offset = "0x911620", VA = "0x10912220", Slot = "6")]
		public bool Equals(ObscuredDecimal obj)
		{
			return default(bool);
		}

		// Token: 0x06000102 RID: 258 RVA: 0x00002D2C File Offset: 0x00000F2C
		[Token(Token = "0x6000102")]
		[Address(RVA = "0x911FC0", Offset = "0x9113C0", VA = "0x10911FC0", Slot = "7")]
		public int CompareTo(ObscuredDecimal other)
		{
			return 0;
		}

		// Token: 0x06000103 RID: 259 RVA: 0x00002D44 File Offset: 0x00000F44
		[Token(Token = "0x6000103")]
		[Address(RVA = "0x912040", Offset = "0x911440", VA = "0x10912040", Slot = "8")]
		public int CompareTo(decimal other)
		{
			return 0;
		}

		// Token: 0x06000104 RID: 260 RVA: 0x00002D5C File Offset: 0x00000F5C
		[Token(Token = "0x6000104")]
		[Address(RVA = "0x912010", Offset = "0x911410", VA = "0x10912010", Slot = "9")]
		public int CompareTo(object obj)
		{
			return 0;
		}

		// Token: 0x06000105 RID: 261 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000105")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		[Obsolete]
		public static void SetNewCryptoKey(long newKey)
		{
		}

		// Token: 0x06000106 RID: 262 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000106")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		[Obsolete]
		public void ApplyNewCryptoKey()
		{
		}

		// Token: 0x06000107 RID: 263 RVA: 0x00002D74 File Offset: 0x00000F74
		[Token(Token = "0x6000107")]
		[Address(RVA = "0x912110", Offset = "0x911510", VA = "0x10912110")]
		[Obsolete]
		public static decimal Encrypt(decimal value)
		{
			return 0m;
		}

		// Token: 0x06000108 RID: 264 RVA: 0x00002D8C File Offset: 0x00000F8C
		[Token(Token = "0x6000108")]
		[Address(RVA = "0x9120C0", Offset = "0x9114C0", VA = "0x109120C0")]
		[Obsolete]
		public static decimal Decrypt(decimal value)
		{
			return 0m;
		}

		// Token: 0x06000109 RID: 265 RVA: 0x00002DA4 File Offset: 0x00000FA4
		[Token(Token = "0x6000109")]
		[Address(RVA = "0x9122F0", Offset = "0x9116F0", VA = "0x109122F0")]
		[Obsolete]
		public static ObscuredDecimal FromEncrypted(decimal encrypted)
		{
			return default(ObscuredDecimal);
		}

		// Token: 0x0600010A RID: 266 RVA: 0x00002DBC File Offset: 0x00000FBC
		[Token(Token = "0x600010A")]
		[Address(RVA = "0x9123B0", Offset = "0x9117B0", VA = "0x109123B0")]
		[Obsolete]
		public decimal GetEncrypted()
		{
			return 0m;
		}

		// Token: 0x0600010B RID: 267 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x600010B")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		[Obsolete]
		public void SetEncrypted(decimal encrypted)
		{
		}

		// Token: 0x04000055 RID: 85
		[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000040")]
		[SerializeField]
		private long currentCryptoKey;

		// Token: 0x04000056 RID: 86
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000041")]
		[SerializeField]
		private ACTkByte16 hiddenValue;

		// Token: 0x04000057 RID: 87
		[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000042")]
		[SerializeField]
		private bool inited;

		// Token: 0x04000058 RID: 88
		[Cpp2IlInjected.FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000043")]
		private decimal fakeValue;

		// Token: 0x04000059 RID: 89
		[Cpp2IlInjected.FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000044")]
		[SerializeField]
		private bool fakeValueActive;

		// Token: 0x02000011 RID: 17
		[Token(Token = "0x2000037")]
		[StructLayout(2)]
		private struct DecimalLongBytesUnion
		{
			// Token: 0x0600010C RID: 268 RVA: 0x00002DD4 File Offset: 0x00000FD4
			[Token(Token = "0x6000400")]
			[Address(RVA = "0x90F880", Offset = "0x90EC80", VA = "0x1090F880")]
			internal static decimal XorDecimalToDecimal(decimal value, long key)
			{
				return 0m;
			}

			// Token: 0x0600010D RID: 269 RVA: 0x00002DEC File Offset: 0x00000FEC
			[Token(Token = "0x6000401")]
			[Address(RVA = "0x90F880", Offset = "0x90EC80", VA = "0x1090F880")]
			internal static ACTkByte16 XorDecimalToB16(decimal value, long key)
			{
				return default(ACTkByte16);
			}

			// Token: 0x0600010E RID: 270 RVA: 0x00002E04 File Offset: 0x00001004
			[Token(Token = "0x6000402")]
			[Address(RVA = "0x90F880", Offset = "0x90EC80", VA = "0x1090F880")]
			internal static decimal XorB16ToDecimal(ACTkByte16 value, long key)
			{
				return 0m;
			}

			// Token: 0x0600010F RID: 271 RVA: 0x00002E1C File Offset: 0x0000101C
			[Token(Token = "0x6000403")]
			[Address(RVA = "0x335630", Offset = "0x334A30", VA = "0x10335630")]
			internal static decimal ConvertB16ToDecimal(ACTkByte16 value)
			{
				return 0m;
			}

			// Token: 0x06000110 RID: 272 RVA: 0x00002E34 File Offset: 0x00001034
			[Token(Token = "0x6000404")]
			[Address(RVA = "0x335630", Offset = "0x334A30", VA = "0x10335630")]
			internal static ACTkByte16 ConvertDecimalToB16(decimal value)
			{
				return default(ACTkByte16);
			}

			// Token: 0x06000111 RID: 273 RVA: 0x00002E4C File Offset: 0x0000104C
			[Token(Token = "0x6000405")]
			[Address(RVA = "0x335630", Offset = "0x334A30", VA = "0x10335630")]
			private static ObscuredDecimal.DecimalLongBytesUnion FromDecimal(decimal value)
			{
				return default(ObscuredDecimal.DecimalLongBytesUnion);
			}

			// Token: 0x06000112 RID: 274 RVA: 0x00002E64 File Offset: 0x00001064
			[Token(Token = "0x6000406")]
			[Address(RVA = "0x335630", Offset = "0x334A30", VA = "0x10335630")]
			private static ObscuredDecimal.DecimalLongBytesUnion FromB16(ACTkByte16 value)
			{
				return default(ObscuredDecimal.DecimalLongBytesUnion);
			}

			// Token: 0x06000113 RID: 275 RVA: 0x00002E7C File Offset: 0x0000107C
			[Token(Token = "0x6000407")]
			[Address(RVA = "0x90F8B0", Offset = "0x90ECB0", VA = "0x1090F8B0")]
			private ObscuredDecimal.DecimalLongBytesUnion XorLongs(long key)
			{
				return default(ObscuredDecimal.DecimalLongBytesUnion);
			}

			// Token: 0x0400005A RID: 90
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400014B")]
			private decimal d;

			// Token: 0x0400005B RID: 91
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400014C")]
			private long l1;

			// Token: 0x0400005C RID: 92
			[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400014D")]
			private long l2;

			// Token: 0x0400005D RID: 93
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400014E")]
			private ACTkByte16 b16;
		}
	}
}
