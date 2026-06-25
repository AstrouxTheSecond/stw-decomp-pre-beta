using System;
using System.Runtime.InteropServices;
using CodeStage.AntiCheat.Common;
using Cpp2IlInjected;
using UnityEngine;

namespace CodeStage.AntiCheat.ObscuredTypes
{
	// Token: 0x02000014 RID: 20
	[Token(Token = "0x2000010")]
	[Serializable]
	public struct ObscuredFloat : IObscuredType, IFormattable, IEquatable<ObscuredFloat>, IComparable<ObscuredFloat>, IComparable<float>, IComparable
	{
		// Token: 0x0600013D RID: 317 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x600012E")]
		[Address(RVA = "0x913C20", Offset = "0x913020", VA = "0x10913C20")]
		private ObscuredFloat(float value)
		{
		}

		// Token: 0x0600013E RID: 318 RVA: 0x0000317C File Offset: 0x0000137C
		[Token(Token = "0x600012F")]
		[Address(RVA = "0x9100D0", Offset = "0x90F4D0", VA = "0x109100D0")]
		public static int Encrypt(float value, int key)
		{
			return 0;
		}

		// Token: 0x0600013F RID: 319 RVA: 0x00003194 File Offset: 0x00001394
		[Token(Token = "0x6000130")]
		[Address(RVA = "0x910100", Offset = "0x90F500", VA = "0x10910100")]
		public static float Decrypt(int value, int key)
		{
			return 0f;
		}

		// Token: 0x06000140 RID: 320 RVA: 0x000031AC File Offset: 0x000013AC
		[Token(Token = "0x6000131")]
		[Address(RVA = "0x910060", Offset = "0x90F460", VA = "0x10910060")]
		public static int MigrateEncrypted(int encrypted, byte fromVersion = 0, byte toVersion = 2)
		{
			return 0;
		}

		// Token: 0x06000141 RID: 321 RVA: 0x000031C4 File Offset: 0x000013C4
		[Token(Token = "0x6000132")]
		[Address(RVA = "0x9137B0", Offset = "0x912BB0", VA = "0x109137B0")]
		public static ObscuredFloat FromEncrypted(int encrypted, int key)
		{
			return default(ObscuredFloat);
		}

		// Token: 0x06000142 RID: 322 RVA: 0x000031DC File Offset: 0x000013DC
		[Token(Token = "0x6000133")]
		[Address(RVA = "0x913850", Offset = "0x912C50", VA = "0x10913850")]
		public static int GenerateKey()
		{
			return 0;
		}

		// Token: 0x06000143 RID: 323 RVA: 0x000031F4 File Offset: 0x000013F4
		[Token(Token = "0x6000134")]
		[Address(RVA = "0x913870", Offset = "0x912C70", VA = "0x10913870")]
		public int GetEncrypted(out int key)
		{
			return 0;
		}

		// Token: 0x06000144 RID: 324 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000135")]
		[Address(RVA = "0x913B10", Offset = "0x912F10", VA = "0x10913B10")]
		public void SetEncrypted(int encrypted, int key)
		{
		}

		// Token: 0x06000145 RID: 325 RVA: 0x0000320C File Offset: 0x0000140C
		[Token(Token = "0x6000136")]
		[Address(RVA = "0x913860", Offset = "0x912C60", VA = "0x10913860")]
		public float GetDecrypted()
		{
			return 0f;
		}

		// Token: 0x06000146 RID: 326 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000137")]
		[Address(RVA = "0x913AC0", Offset = "0x912EC0", VA = "0x10913AC0", Slot = "4")]
		public void RandomizeCryptoKey()
		{
		}

		// Token: 0x06000147 RID: 327 RVA: 0x00003224 File Offset: 0x00001424
		[Token(Token = "0x6000138")]
		[Address(RVA = "0x9139A0", Offset = "0x912DA0", VA = "0x109139A0")]
		private float InternalDecrypt()
		{
			return 0f;
		}

		// Token: 0x06000148 RID: 328 RVA: 0x0000323C File Offset: 0x0000143C
		[Token(Token = "0x6000139")]
		[Address(RVA = "0x913CE0", Offset = "0x9130E0", VA = "0x10913CE0")]
		public static implicit operator ObscuredFloat(float value)
		{
			return default(ObscuredFloat);
		}

		// Token: 0x06000149 RID: 329 RVA: 0x00003254 File Offset: 0x00001454
		[Token(Token = "0x600013A")]
		[Address(RVA = "0x913D60", Offset = "0x913160", VA = "0x10913D60")]
		public static implicit operator float(ObscuredFloat value)
		{
			return 0f;
		}

		// Token: 0x0600014A RID: 330 RVA: 0x0000326C File Offset: 0x0000146C
		[Token(Token = "0x600013B")]
		[Address(RVA = "0x913D80", Offset = "0x913180", VA = "0x10913D80")]
		public static ObscuredFloat operator ++(ObscuredFloat input)
		{
			return default(ObscuredFloat);
		}

		// Token: 0x0600014B RID: 331 RVA: 0x00003284 File Offset: 0x00001484
		[Token(Token = "0x600013C")]
		[Address(RVA = "0x913CA0", Offset = "0x9130A0", VA = "0x10913CA0")]
		public static ObscuredFloat operator --(ObscuredFloat input)
		{
			return default(ObscuredFloat);
		}

		// Token: 0x0600014C RID: 332 RVA: 0x0000329C File Offset: 0x0000149C
		[Token(Token = "0x600013D")]
		[Address(RVA = "0x913910", Offset = "0x912D10", VA = "0x10913910")]
		private static ObscuredFloat Increment(ObscuredFloat input, int increment)
		{
			return default(ObscuredFloat);
		}

		// Token: 0x0600014D RID: 333 RVA: 0x000032B4 File Offset: 0x000014B4
		[Token(Token = "0x600013E")]
		[Address(RVA = "0x9138E0", Offset = "0x912CE0", VA = "0x109138E0", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x0600014E RID: 334 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600013F")]
		[Address(RVA = "0x913BF0", Offset = "0x912FF0", VA = "0x10913BF0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x0600014F RID: 335 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000140")]
		[Address(RVA = "0x913BC0", Offset = "0x912FC0", VA = "0x10913BC0")]
		public string ToString(string format)
		{
			return null;
		}

		// Token: 0x06000150 RID: 336 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000141")]
		[Address(RVA = "0x913B60", Offset = "0x912F60", VA = "0x10913B60")]
		public string ToString(IFormatProvider provider)
		{
			return null;
		}

		// Token: 0x06000151 RID: 337 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000142")]
		[Address(RVA = "0x913B90", Offset = "0x912F90", VA = "0x10913B90", Slot = "5")]
		public string ToString(string format, IFormatProvider provider)
		{
			return null;
		}

		// Token: 0x06000152 RID: 338 RVA: 0x000032CC File Offset: 0x000014CC
		[Token(Token = "0x6000143")]
		[Address(RVA = "0x913700", Offset = "0x912B00", VA = "0x10913700", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		// Token: 0x06000153 RID: 339 RVA: 0x000032E4 File Offset: 0x000014E4
		[Token(Token = "0x6000144")]
		[Address(RVA = "0x9136B0", Offset = "0x912AB0", VA = "0x109136B0", Slot = "6")]
		public bool Equals(ObscuredFloat obj)
		{
			return default(bool);
		}

		// Token: 0x06000154 RID: 340 RVA: 0x000032FC File Offset: 0x000014FC
		[Token(Token = "0x6000145")]
		[Address(RVA = "0x913550", Offset = "0x912950", VA = "0x10913550", Slot = "7")]
		public int CompareTo(ObscuredFloat other)
		{
			return 0;
		}

		// Token: 0x06000155 RID: 341 RVA: 0x00003314 File Offset: 0x00001514
		[Token(Token = "0x6000146")]
		[Address(RVA = "0x9135A0", Offset = "0x9129A0", VA = "0x109135A0", Slot = "8")]
		public int CompareTo(float other)
		{
			return 0;
		}

		// Token: 0x06000156 RID: 342 RVA: 0x0000332C File Offset: 0x0000152C
		[Token(Token = "0x6000147")]
		[Address(RVA = "0x9135E0", Offset = "0x9129E0", VA = "0x109135E0", Slot = "9")]
		public int CompareTo(object obj)
		{
			return 0;
		}

		// Token: 0x06000157 RID: 343 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000148")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		[Obsolete]
		public static void SetNewCryptoKey(int newKey)
		{
		}

		// Token: 0x06000158 RID: 344 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000149")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		[Obsolete]
		public void ApplyNewCryptoKey()
		{
		}

		// Token: 0x06000159 RID: 345 RVA: 0x00003344 File Offset: 0x00001544
		[Token(Token = "0x600014A")]
		[Address(RVA = "0x913660", Offset = "0x912A60", VA = "0x10913660")]
		[Obsolete]
		public static int Encrypt(float value)
		{
			return 0;
		}

		// Token: 0x0600015A RID: 346 RVA: 0x0000335C File Offset: 0x0000155C
		[Token(Token = "0x600014B")]
		[Address(RVA = "0x913610", Offset = "0x912A10", VA = "0x10913610")]
		[Obsolete]
		public static float Decrypt(int value)
		{
			return 0f;
		}

		// Token: 0x0600015B RID: 347 RVA: 0x00003374 File Offset: 0x00001574
		[Token(Token = "0x600014C")]
		[Address(RVA = "0x913800", Offset = "0x912C00", VA = "0x10913800")]
		[Obsolete]
		public static ObscuredFloat FromEncrypted(int encrypted)
		{
			return default(ObscuredFloat);
		}

		// Token: 0x0600015C RID: 348 RVA: 0x0000338C File Offset: 0x0000158C
		[Token(Token = "0x600014D")]
		[Address(RVA = "0x913890", Offset = "0x912C90", VA = "0x10913890")]
		[Obsolete]
		public int GetEncrypted()
		{
			return 0;
		}

		// Token: 0x0600015D RID: 349 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x600014E")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		[Obsolete]
		public void SetEncrypted(int encrypted)
		{
		}

		// Token: 0x04000067 RID: 103
		[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400004B")]
		[SerializeField]
		private int currentCryptoKey;

		// Token: 0x04000068 RID: 104
		[Cpp2IlInjected.FieldOffset(Offset = "0x4")]
		[Token(Token = "0x400004C")]
		[SerializeField]
		private int hiddenValue;

		// Token: 0x04000069 RID: 105
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400004D")]
		[SerializeField]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x43590", Offset = "0x42990")]
		private ACTkByte4 hiddenValueOldByte4;

		// Token: 0x0400006A RID: 106
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400004E")]
		[SerializeField]
		private bool inited;

		// Token: 0x0400006B RID: 107
		[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400004F")]
		[SerializeField]
		private float fakeValue;

		// Token: 0x0400006C RID: 108
		[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000050")]
		[SerializeField]
		private bool fakeValueActive;

		// Token: 0x02000015 RID: 21
		[Token(Token = "0x2000039")]
		[StructLayout(2)]
		internal struct FloatIntBytesUnion
		{
			// Token: 0x0600015E RID: 350 RVA: 0x000033A4 File Offset: 0x000015A4
			[Token(Token = "0x600040F")]
			[Address(RVA = "0x910060", Offset = "0x90F460", VA = "0x10910060")]
			public static int Migrate(int value, byte fromVersion, byte toVersion)
			{
				return 0;
			}

			// Token: 0x0600015F RID: 351 RVA: 0x000033BC File Offset: 0x000015BC
			[Token(Token = "0x6000410")]
			[Address(RVA = "0x9100D0", Offset = "0x90F4D0", VA = "0x109100D0")]
			internal static int XorFloatToInt(float value, int key)
			{
				return 0;
			}

			// Token: 0x06000160 RID: 352 RVA: 0x000033D4 File Offset: 0x000015D4
			[Token(Token = "0x6000411")]
			[Address(RVA = "0x910100", Offset = "0x90F500", VA = "0x10910100")]
			internal static float XorIntToFloat(int value, int key)
			{
				return 0f;
			}

			// Token: 0x06000161 RID: 353 RVA: 0x000033EC File Offset: 0x000015EC
			[Token(Token = "0x6000412")]
			[Address(RVA = "0x910040", Offset = "0x90F440", VA = "0x10910040")]
			private static ObscuredFloat.FloatIntBytesUnion FromFloat(float value)
			{
				return default(ObscuredFloat.FloatIntBytesUnion);
			}

			// Token: 0x06000162 RID: 354 RVA: 0x00003404 File Offset: 0x00001604
			[Token(Token = "0x6000413")]
			[Address(RVA = "0x2903E0", Offset = "0x28F7E0", VA = "0x102903E0")]
			private static ObscuredFloat.FloatIntBytesUnion FromInt(int value)
			{
				return default(ObscuredFloat.FloatIntBytesUnion);
			}

			// Token: 0x06000163 RID: 355 RVA: 0x0000341C File Offset: 0x0000161C
			[Token(Token = "0x6000414")]
			[Address(RVA = "0x910090", Offset = "0x90F490", VA = "0x10910090")]
			private ObscuredFloat.FloatIntBytesUnion Shuffle(int key)
			{
				return default(ObscuredFloat.FloatIntBytesUnion);
			}

			// Token: 0x06000164 RID: 356 RVA: 0x00003434 File Offset: 0x00001634
			[Token(Token = "0x6000415")]
			[Address(RVA = "0x9100B0", Offset = "0x90F4B0", VA = "0x109100B0")]
			private ObscuredFloat.FloatIntBytesUnion UnShuffle(int key)
			{
				return default(ObscuredFloat.FloatIntBytesUnion);
			}

			// Token: 0x0400006D RID: 109
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000152")]
			internal float f;

			// Token: 0x0400006E RID: 110
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000153")]
			internal int i;

			// Token: 0x0400006F RID: 111
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000154")]
			internal ACTkByte4 b4;
		}
	}
}
