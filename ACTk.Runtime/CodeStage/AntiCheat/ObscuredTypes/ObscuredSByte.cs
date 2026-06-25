using System;
using Cpp2IlInjected;

namespace CodeStage.AntiCheat.ObscuredTypes
{
	// Token: 0x0200001A RID: 26
	[Token(Token = "0x2000014")]
	[Serializable]
	public struct ObscuredSByte : IObscuredType, IFormattable, IEquatable<ObscuredSByte>, IComparable<ObscuredSByte>, IComparable<sbyte>, IComparable
	{
		// Token: 0x060001C1 RID: 449 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60001AB")]
		[Address(RVA = "0x916100", Offset = "0x915500", VA = "0x10916100")]
		private ObscuredSByte(sbyte value)
		{
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x00003A1C File Offset: 0x00001C1C
		[Token(Token = "0x60001AC")]
		[Address(RVA = "0x910BD0", Offset = "0x90FFD0", VA = "0x10910BD0")]
		public static sbyte Encrypt(sbyte value, sbyte key)
		{
			return 0;
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x00003A34 File Offset: 0x00001C34
		[Token(Token = "0x60001AD")]
		[Address(RVA = "0x910BD0", Offset = "0x90FFD0", VA = "0x10910BD0")]
		public static sbyte Decrypt(sbyte value, sbyte key)
		{
			return 0;
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x00003A4C File Offset: 0x00001C4C
		[Token(Token = "0x60001AE")]
		[Address(RVA = "0x915DE0", Offset = "0x9151E0", VA = "0x10915DE0")]
		public static ObscuredSByte FromEncrypted(sbyte encrypted, sbyte key)
		{
			return default(ObscuredSByte);
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x00003A64 File Offset: 0x00001C64
		[Token(Token = "0x60001AF")]
		[Address(RVA = "0x915E30", Offset = "0x915230", VA = "0x10915E30")]
		public static sbyte GenerateKey()
		{
			return 0;
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x00003A7C File Offset: 0x00001C7C
		[Token(Token = "0x60001B0")]
		[Address(RVA = "0x910E30", Offset = "0x910230", VA = "0x10910E30")]
		public sbyte GetEncrypted(out sbyte key)
		{
			return 0;
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60001B1")]
		[Address(RVA = "0x915FF0", Offset = "0x9153F0", VA = "0x10915FF0")]
		public void SetEncrypted(sbyte encrypted, sbyte key)
		{
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x00003A94 File Offset: 0x00001C94
		[Token(Token = "0x60001B2")]
		[Address(RVA = "0x915E40", Offset = "0x915240", VA = "0x10915E40")]
		public sbyte GetDecrypted()
		{
			return 0;
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60001B3")]
		[Address(RVA = "0x915FC0", Offset = "0x9153C0", VA = "0x10915FC0", Slot = "4")]
		public void RandomizeCryptoKey()
		{
		}

		// Token: 0x060001CA RID: 458 RVA: 0x00003AAC File Offset: 0x00001CAC
		[Token(Token = "0x60001B4")]
		[Address(RVA = "0x915F20", Offset = "0x915320", VA = "0x10915F20")]
		private sbyte InternalDecrypt()
		{
			return 0;
		}

		// Token: 0x060001CB RID: 459 RVA: 0x00003AC4 File Offset: 0x00001CC4
		[Token(Token = "0x60001B5")]
		[Address(RVA = "0x9161B0", Offset = "0x9155B0", VA = "0x109161B0")]
		public static implicit operator ObscuredSByte(sbyte value)
		{
			return default(ObscuredSByte);
		}

		// Token: 0x060001CC RID: 460 RVA: 0x00003ADC File Offset: 0x00001CDC
		[Token(Token = "0x60001B6")]
		[Address(RVA = "0x916210", Offset = "0x915610", VA = "0x10916210")]
		public static implicit operator sbyte(ObscuredSByte value)
		{
			return 0;
		}

		// Token: 0x060001CD RID: 461 RVA: 0x00003AF4 File Offset: 0x00001CF4
		[Token(Token = "0x60001B7")]
		[Address(RVA = "0x916230", Offset = "0x915630", VA = "0x10916230")]
		public static ObscuredSByte operator ++(ObscuredSByte input)
		{
			return default(ObscuredSByte);
		}

		// Token: 0x060001CE RID: 462 RVA: 0x00003B0C File Offset: 0x00001D0C
		[Token(Token = "0x60001B8")]
		[Address(RVA = "0x916150", Offset = "0x915550", VA = "0x10916150")]
		public static ObscuredSByte operator --(ObscuredSByte input)
		{
			return default(ObscuredSByte);
		}

		// Token: 0x060001CF RID: 463 RVA: 0x00003B24 File Offset: 0x00001D24
		[Token(Token = "0x60001B9")]
		[Address(RVA = "0x915ED0", Offset = "0x9152D0", VA = "0x10915ED0")]
		private static ObscuredSByte Increment(ObscuredSByte input, int increment)
		{
			return default(ObscuredSByte);
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x00003B3C File Offset: 0x00001D3C
		[Token(Token = "0x60001BA")]
		[Address(RVA = "0x915EA0", Offset = "0x9152A0", VA = "0x10915EA0", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001BB")]
		[Address(RVA = "0x9160A0", Offset = "0x9154A0", VA = "0x109160A0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001BC")]
		[Address(RVA = "0x916040", Offset = "0x915440", VA = "0x10916040")]
		public string ToString(string format)
		{
			return null;
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001BD")]
		[Address(RVA = "0x9160D0", Offset = "0x9154D0", VA = "0x109160D0")]
		public string ToString(IFormatProvider provider)
		{
			return null;
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001BE")]
		[Address(RVA = "0x916070", Offset = "0x915470", VA = "0x10916070", Slot = "5")]
		public string ToString(string format, IFormatProvider provider)
		{
			return null;
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x00003B54 File Offset: 0x00001D54
		[Token(Token = "0x60001BF")]
		[Address(RVA = "0x915CE0", Offset = "0x9150E0", VA = "0x10915CE0", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x00003B6C File Offset: 0x00001D6C
		[Token(Token = "0x60001C0")]
		[Address(RVA = "0x910C80", Offset = "0x910080", VA = "0x10910C80", Slot = "6")]
		public bool Equals(ObscuredSByte obj)
		{
			return default(bool);
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x00003B84 File Offset: 0x00001D84
		[Token(Token = "0x60001C1")]
		[Address(RVA = "0x915C50", Offset = "0x915050", VA = "0x10915C50", Slot = "7")]
		public int CompareTo(ObscuredSByte other)
		{
			return 0;
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x00003B9C File Offset: 0x00001D9C
		[Token(Token = "0x60001C2")]
		[Address(RVA = "0x915BF0", Offset = "0x914FF0", VA = "0x10915BF0", Slot = "8")]
		public int CompareTo(sbyte other)
		{
			return 0;
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x00003BB4 File Offset: 0x00001DB4
		[Token(Token = "0x60001C3")]
		[Address(RVA = "0x915C20", Offset = "0x915020", VA = "0x10915C20", Slot = "9")]
		public int CompareTo(object obj)
		{
			return 0;
		}

		// Token: 0x060001DA RID: 474 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60001C4")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		[Obsolete]
		public static void SetNewCryptoKey(sbyte newKey)
		{
		}

		// Token: 0x060001DB RID: 475 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60001C5")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		[Obsolete]
		public void ApplyNewCryptoKey()
		{
		}

		// Token: 0x060001DC RID: 476 RVA: 0x00003BCC File Offset: 0x00001DCC
		[Token(Token = "0x60001C6")]
		[Address(RVA = "0x915C90", Offset = "0x915090", VA = "0x10915C90")]
		[Obsolete]
		public static sbyte EncryptDecrypt(sbyte value)
		{
			return 0;
		}

		// Token: 0x060001DD RID: 477 RVA: 0x00003BE4 File Offset: 0x00001DE4
		[Token(Token = "0x60001C7")]
		[Address(RVA = "0x910BD0", Offset = "0x90FFD0", VA = "0x10910BD0")]
		[Obsolete]
		public static sbyte EncryptDecrypt(sbyte value, sbyte key)
		{
			return 0;
		}

		// Token: 0x060001DE RID: 478 RVA: 0x00003BFC File Offset: 0x00001DFC
		[Token(Token = "0x60001C8")]
		[Address(RVA = "0x915D90", Offset = "0x915190", VA = "0x10915D90")]
		[Obsolete]
		public static ObscuredSByte FromEncrypted(sbyte encrypted)
		{
			return default(ObscuredSByte);
		}

		// Token: 0x060001DF RID: 479 RVA: 0x00003C14 File Offset: 0x00001E14
		[Token(Token = "0x60001C9")]
		[Address(RVA = "0x915E50", Offset = "0x915250", VA = "0x10915E50")]
		[Obsolete]
		public sbyte GetEncrypted()
		{
			return 0;
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60001CA")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		[Obsolete]
		public void SetEncrypted(sbyte encrypted)
		{
		}

		// Token: 0x04000084 RID: 132
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000061")]
		private sbyte currentCryptoKey;

		// Token: 0x04000085 RID: 133
		[FieldOffset(Offset = "0x1")]
		[Token(Token = "0x4000062")]
		private sbyte hiddenValue;

		// Token: 0x04000086 RID: 134
		[FieldOffset(Offset = "0x2")]
		[Token(Token = "0x4000063")]
		private bool inited;

		// Token: 0x04000087 RID: 135
		[FieldOffset(Offset = "0x3")]
		[Token(Token = "0x4000064")]
		private sbyte fakeValue;

		// Token: 0x04000088 RID: 136
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000065")]
		private bool fakeValueActive;
	}
}
