using System;
using System.Runtime.InteropServices;
using CodeStage.AntiCheat.Common;
using Cpp2IlInjected;
using UnityEngine;

namespace CodeStage.AntiCheat.ObscuredTypes
{
	// Token: 0x02000012 RID: 18
	[Token(Token = "0x200000F")]
	[Serializable]
	public struct ObscuredDouble : IObscuredType, IFormattable, IEquatable<ObscuredDouble>, IComparable<ObscuredDouble>, IComparable<double>, IComparable
	{
		// Token: 0x06000114 RID: 276 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x600010C")]
		[Address(RVA = "0x913320", Offset = "0x912720", VA = "0x10913320")]
		private ObscuredDouble(double value)
		{
		}

		// Token: 0x06000115 RID: 277 RVA: 0x00002E94 File Offset: 0x00001094
		[Token(Token = "0x600010D")]
		[Address(RVA = "0x90F9D0", Offset = "0x90EDD0", VA = "0x1090F9D0")]
		public static long Encrypt(double value, long key)
		{
			return 0L;
		}

		// Token: 0x06000116 RID: 278 RVA: 0x00002EAC File Offset: 0x000010AC
		[Token(Token = "0x600010E")]
		[Address(RVA = "0x90FA20", Offset = "0x90EE20", VA = "0x1090FA20")]
		public static double Decrypt(long value, long key)
		{
			return 0.0;
		}

		// Token: 0x06000117 RID: 279 RVA: 0x00002EC4 File Offset: 0x000010C4
		[Token(Token = "0x600010F")]
		[Address(RVA = "0x90F900", Offset = "0x90ED00", VA = "0x1090F900")]
		public static long MigrateEncrypted(long encrypted, byte fromVersion = 0, byte toVersion = 2)
		{
			return 0L;
		}

		// Token: 0x06000118 RID: 280 RVA: 0x00002EDC File Offset: 0x000010DC
		[Token(Token = "0x6000110")]
		[Address(RVA = "0x912E20", Offset = "0x912220", VA = "0x10912E20")]
		public static ObscuredDouble FromEncrypted(long encrypted, long key)
		{
			return default(ObscuredDouble);
		}

		// Token: 0x06000119 RID: 281 RVA: 0x00002EF4 File Offset: 0x000010F4
		[Token(Token = "0x6000111")]
		[Address(RVA = "0x912340", Offset = "0x911740", VA = "0x10912340")]
		public static long GenerateKey()
		{
			return 0L;
		}

		// Token: 0x0600011A RID: 282 RVA: 0x00002F0C File Offset: 0x0000110C
		[Token(Token = "0x6000112")]
		[Address(RVA = "0x912EE0", Offset = "0x9122E0", VA = "0x10912EE0")]
		public long GetEncrypted(out long key)
		{
			return 0L;
		}

		// Token: 0x0600011B RID: 283 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000113")]
		[Address(RVA = "0x913210", Offset = "0x912610", VA = "0x10913210")]
		public void SetEncrypted(long encrypted, long key)
		{
		}

		// Token: 0x0600011C RID: 284 RVA: 0x00002F24 File Offset: 0x00001124
		[Token(Token = "0x6000114")]
		[Address(RVA = "0x912ED0", Offset = "0x9122D0", VA = "0x10912ED0")]
		public double GetDecrypted()
		{
			return 0.0;
		}

		// Token: 0x0600011D RID: 285 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000115")]
		[Address(RVA = "0x913190", Offset = "0x912590", VA = "0x10913190", Slot = "4")]
		public void RandomizeCryptoKey()
		{
		}

		// Token: 0x0600011E RID: 286 RVA: 0x00002F3C File Offset: 0x0000113C
		[Token(Token = "0x6000116")]
		[Address(RVA = "0x913020", Offset = "0x912420", VA = "0x10913020")]
		private double InternalDecrypt()
		{
			return 0.0;
		}

		// Token: 0x0600011F RID: 287 RVA: 0x00002F54 File Offset: 0x00001154
		[Token(Token = "0x6000117")]
		[Address(RVA = "0x9134B0", Offset = "0x9128B0", VA = "0x109134B0")]
		public static implicit operator ObscuredDouble(double value)
		{
			return default(ObscuredDouble);
		}

		// Token: 0x06000120 RID: 288 RVA: 0x00002F6C File Offset: 0x0000116C
		[Token(Token = "0x6000118")]
		[Address(RVA = "0x913490", Offset = "0x912890", VA = "0x10913490")]
		public static implicit operator double(ObscuredDouble value)
		{
			return 0.0;
		}

		// Token: 0x06000121 RID: 289 RVA: 0x00002F84 File Offset: 0x00001184
		[Token(Token = "0x6000119")]
		[Address(RVA = "0x913420", Offset = "0x912820", VA = "0x10913420")]
		public static explicit operator ObscuredDouble(ObscuredFloat f)
		{
			return default(ObscuredDouble);
		}

		// Token: 0x06000122 RID: 290 RVA: 0x00002F9C File Offset: 0x0000119C
		[Token(Token = "0x600011A")]
		[Address(RVA = "0x9134F0", Offset = "0x9128F0", VA = "0x109134F0")]
		public static ObscuredDouble operator ++(ObscuredDouble input)
		{
			return default(ObscuredDouble);
		}

		// Token: 0x06000123 RID: 291 RVA: 0x00002FB4 File Offset: 0x000011B4
		[Token(Token = "0x600011B")]
		[Address(RVA = "0x9133C0", Offset = "0x9127C0", VA = "0x109133C0")]
		public static ObscuredDouble operator --(ObscuredDouble input)
		{
			return default(ObscuredDouble);
		}

		// Token: 0x06000124 RID: 292 RVA: 0x00002FCC File Offset: 0x000011CC
		[Token(Token = "0x600011C")]
		[Address(RVA = "0x912F80", Offset = "0x912380", VA = "0x10912F80")]
		private static ObscuredDouble Increment(ObscuredDouble input, double increment)
		{
			return default(ObscuredDouble);
		}

		// Token: 0x06000125 RID: 293 RVA: 0x00002FE4 File Offset: 0x000011E4
		[Token(Token = "0x600011D")]
		[Address(RVA = "0x912F50", Offset = "0x912350", VA = "0x10912F50", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x06000126 RID: 294 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600011E")]
		[Address(RVA = "0x9132C0", Offset = "0x9126C0", VA = "0x109132C0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x06000127 RID: 295 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600011F")]
		[Address(RVA = "0x913290", Offset = "0x912690", VA = "0x10913290")]
		public string ToString(string format)
		{
			return null;
		}

		// Token: 0x06000128 RID: 296 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000120")]
		[Address(RVA = "0x913260", Offset = "0x912660", VA = "0x10913260")]
		public string ToString(IFormatProvider provider)
		{
			return null;
		}

		// Token: 0x06000129 RID: 297 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000121")]
		[Address(RVA = "0x9132F0", Offset = "0x9126F0", VA = "0x109132F0", Slot = "5")]
		public string ToString(string format, IFormatProvider provider)
		{
			return null;
		}

		// Token: 0x0600012A RID: 298 RVA: 0x00002FFC File Offset: 0x000011FC
		[Token(Token = "0x6000122")]
		[Address(RVA = "0x912D10", Offset = "0x912110", VA = "0x10912D10", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		// Token: 0x0600012B RID: 299 RVA: 0x00003014 File Offset: 0x00001214
		[Token(Token = "0x6000123")]
		[Address(RVA = "0x912DD0", Offset = "0x9121D0", VA = "0x10912DD0", Slot = "6")]
		public bool Equals(ObscuredDouble obj)
		{
			return default(bool);
		}

		// Token: 0x0600012C RID: 300 RVA: 0x0000302C File Offset: 0x0000122C
		[Token(Token = "0x6000124")]
		[Address(RVA = "0x912BB0", Offset = "0x911FB0", VA = "0x10912BB0", Slot = "7")]
		public int CompareTo(ObscuredDouble other)
		{
			return 0;
		}

		// Token: 0x0600012D RID: 301 RVA: 0x00003044 File Offset: 0x00001244
		[Token(Token = "0x6000125")]
		[Address(RVA = "0x912C00", Offset = "0x912000", VA = "0x10912C00", Slot = "8")]
		public int CompareTo(double other)
		{
			return 0;
		}

		// Token: 0x0600012E RID: 302 RVA: 0x0000305C File Offset: 0x0000125C
		[Token(Token = "0x6000126")]
		[Address(RVA = "0x912C40", Offset = "0x912040", VA = "0x10912C40", Slot = "9")]
		public int CompareTo(object obj)
		{
			return 0;
		}

		// Token: 0x0600012F RID: 303 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000127")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		[Obsolete]
		public static void SetNewCryptoKey(long newKey)
		{
		}

		// Token: 0x06000130 RID: 304 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000128")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		[Obsolete]
		public void ApplyNewCryptoKey()
		{
		}

		// Token: 0x06000131 RID: 305 RVA: 0x00003074 File Offset: 0x00001274
		[Token(Token = "0x6000129")]
		[Address(RVA = "0x912CC0", Offset = "0x9120C0", VA = "0x10912CC0")]
		[Obsolete]
		public static long Encrypt(double value)
		{
			return 0L;
		}

		// Token: 0x06000132 RID: 306 RVA: 0x0000308C File Offset: 0x0000128C
		[Token(Token = "0x600012A")]
		[Address(RVA = "0x912C70", Offset = "0x912070", VA = "0x10912C70")]
		[Obsolete]
		public static double Decrypt(long value)
		{
			return 0.0;
		}

		// Token: 0x06000133 RID: 307 RVA: 0x000030A4 File Offset: 0x000012A4
		[Token(Token = "0x600012B")]
		[Address(RVA = "0x912E80", Offset = "0x912280", VA = "0x10912E80")]
		[Obsolete]
		public static ObscuredDouble FromEncrypted(long encrypted)
		{
			return default(ObscuredDouble);
		}

		// Token: 0x06000134 RID: 308 RVA: 0x000030BC File Offset: 0x000012BC
		[Token(Token = "0x600012C")]
		[Address(RVA = "0x912F00", Offset = "0x912300", VA = "0x10912F00")]
		[Obsolete]
		public long GetEncrypted()
		{
			return 0L;
		}

		// Token: 0x06000135 RID: 309 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x600012D")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		[Obsolete]
		public void SetEncrypted(long encrypted)
		{
		}

		// Token: 0x0400005E RID: 94
		[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000045")]
		[SerializeField]
		private long currentCryptoKey;

		// Token: 0x0400005F RID: 95
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000046")]
		[SerializeField]
		private long hiddenValue;

		// Token: 0x04000060 RID: 96
		[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000047")]
		[SerializeField]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x43590", Offset = "0x42990")]
		private ACTkByte8 hiddenValueOldByte8;

		// Token: 0x04000061 RID: 97
		[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000048")]
		[SerializeField]
		private bool inited;

		// Token: 0x04000062 RID: 98
		[Cpp2IlInjected.FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000049")]
		[SerializeField]
		private double fakeValue;

		// Token: 0x04000063 RID: 99
		[Cpp2IlInjected.FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400004A")]
		[SerializeField]
		private bool fakeValueActive;

		// Token: 0x02000013 RID: 19
		[Token(Token = "0x2000038")]
		[StructLayout(2)]
		private struct DoubleLongBytesUnion
		{
			// Token: 0x06000136 RID: 310 RVA: 0x000030D4 File Offset: 0x000012D4
			[Token(Token = "0x6000408")]
			[Address(RVA = "0x90F900", Offset = "0x90ED00", VA = "0x1090F900")]
			internal static long Migrate(long value, byte fromVersion, byte toVersion)
			{
				return 0L;
			}

			// Token: 0x06000137 RID: 311 RVA: 0x000030EC File Offset: 0x000012EC
			[Token(Token = "0x6000409")]
			[Address(RVA = "0x90F9D0", Offset = "0x90EDD0", VA = "0x1090F9D0")]
			internal static long XorDoubleToLong(double value, long key)
			{
				return 0L;
			}

			// Token: 0x06000138 RID: 312 RVA: 0x00003104 File Offset: 0x00001304
			[Token(Token = "0x600040A")]
			[Address(RVA = "0x90FA20", Offset = "0x90EE20", VA = "0x1090FA20")]
			internal static double XorLongToDouble(long value, long key)
			{
				return 0.0;
			}

			// Token: 0x06000139 RID: 313 RVA: 0x0000311C File Offset: 0x0000131C
			[Token(Token = "0x600040B")]
			[Address(RVA = "0x90F8E0", Offset = "0x90ECE0", VA = "0x1090F8E0")]
			private static ObscuredDouble.DoubleLongBytesUnion FromDouble(double value)
			{
				return default(ObscuredDouble.DoubleLongBytesUnion);
			}

			// Token: 0x0600013A RID: 314 RVA: 0x00003134 File Offset: 0x00001334
			[Token(Token = "0x600040C")]
			[Address(RVA = "0x387AC0", Offset = "0x386EC0", VA = "0x10387AC0")]
			private static ObscuredDouble.DoubleLongBytesUnion FromLong(long value)
			{
				return default(ObscuredDouble.DoubleLongBytesUnion);
			}

			// Token: 0x0600013B RID: 315 RVA: 0x0000314C File Offset: 0x0000134C
			[Token(Token = "0x600040D")]
			[Address(RVA = "0x90F950", Offset = "0x90ED50", VA = "0x1090F950")]
			private ObscuredDouble.DoubleLongBytesUnion Shuffle(long key)
			{
				return default(ObscuredDouble.DoubleLongBytesUnion);
			}

			// Token: 0x0600013C RID: 316 RVA: 0x00003164 File Offset: 0x00001364
			[Token(Token = "0x600040E")]
			[Address(RVA = "0x90F990", Offset = "0x90ED90", VA = "0x1090F990")]
			private ObscuredDouble.DoubleLongBytesUnion UnShuffle(long key)
			{
				return default(ObscuredDouble.DoubleLongBytesUnion);
			}

			// Token: 0x04000064 RID: 100
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400014F")]
			internal double d;

			// Token: 0x04000065 RID: 101
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000150")]
			internal long l;

			// Token: 0x04000066 RID: 102
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000151")]
			internal ACTkByte8 b8;
		}
	}
}
