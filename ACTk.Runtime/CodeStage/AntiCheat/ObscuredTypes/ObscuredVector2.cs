using System;
using Cpp2IlInjected;
using UnityEngine;

namespace CodeStage.AntiCheat.ObscuredTypes
{
	// Token: 0x02000020 RID: 32
	[Token(Token = "0x200001A")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	[Serializable]
	public struct ObscuredVector2 : IObscuredType
	{
		// Token: 0x06000295 RID: 661 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x600027F")]
		[Address(RVA = "0xFD1C50", Offset = "0xFD1050", VA = "0x10FD1C50")]
		private ObscuredVector2(Vector2 value)
		{
		}

		// Token: 0x06000296 RID: 662 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000280")]
		[Address(RVA = "0xFD1D60", Offset = "0xFD1160", VA = "0x10FD1D60")]
		public ObscuredVector2(float x, float y)
		{
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000297 RID: 663 RVA: 0x000045EC File Offset: 0x000027EC
		// (set) Token: 0x06000298 RID: 664 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x1700000C")]
		public float x
		{
			[Token(Token = "0x6000281")]
			[Address(RVA = "0xFD1F50", Offset = "0xFD1350", VA = "0x10FD1F50")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000282")]
			[Address(RVA = "0xFD2320", Offset = "0xFD1720", VA = "0x10FD2320")]
			set
			{
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000299 RID: 665 RVA: 0x00004604 File Offset: 0x00002804
		// (set) Token: 0x0600029A RID: 666 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x1700000D")]
		public float y
		{
			[Token(Token = "0x6000283")]
			[Address(RVA = "0xFD2060", Offset = "0xFD1460", VA = "0x10FD2060")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000284")]
			[Address(RVA = "0xFD2380", Offset = "0xFD1780", VA = "0x10FD2380")]
			set
			{
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600029B RID: 667 RVA: 0x0000461C File Offset: 0x0000281C
		// (set) Token: 0x0600029C RID: 668 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x1700000E")]
		public float Item
		{
			[Token(Token = "0x6000285")]
			[Address(RVA = "0xFD1ED0", Offset = "0xFD12D0", VA = "0x10FD1ED0")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000286")]
			[Address(RVA = "0xFD2220", Offset = "0xFD1620", VA = "0x10FD2220")]
			set
			{
			}
		}

		// Token: 0x0600029D RID: 669 RVA: 0x00004634 File Offset: 0x00002834
		[Token(Token = "0x6000287")]
		[Address(RVA = "0xFD15E0", Offset = "0xFD09E0", VA = "0x10FD15E0")]
		public static ObscuredVector2.RawEncryptedVector2 Encrypt(Vector2 value, int key)
		{
			return default(ObscuredVector2.RawEncryptedVector2);
		}

		// Token: 0x0600029E RID: 670 RVA: 0x0000464C File Offset: 0x0000284C
		[Token(Token = "0x6000288")]
		[Address(RVA = "0xFD1660", Offset = "0xFD0A60", VA = "0x10FD1660")]
		public static ObscuredVector2.RawEncryptedVector2 Encrypt(float x, float y, int key)
		{
			return default(ObscuredVector2.RawEncryptedVector2);
		}

		// Token: 0x0600029F RID: 671 RVA: 0x00004664 File Offset: 0x00002864
		[Token(Token = "0x6000289")]
		[Address(RVA = "0xFD14F0", Offset = "0xFD08F0", VA = "0x10FD14F0")]
		public static Vector2 Decrypt(ObscuredVector2.RawEncryptedVector2 value, int key)
		{
			return default(Vector2);
		}

		// Token: 0x060002A0 RID: 672 RVA: 0x0000467C File Offset: 0x0000287C
		[Token(Token = "0x600028A")]
		[Address(RVA = "0xFD16A0", Offset = "0xFD0AA0", VA = "0x10FD16A0")]
		public static ObscuredVector2 FromEncrypted(ObscuredVector2.RawEncryptedVector2 encrypted, int key)
		{
			return default(ObscuredVector2);
		}

		// Token: 0x060002A1 RID: 673 RVA: 0x00004694 File Offset: 0x00002894
		[Token(Token = "0x600028B")]
		[Address(RVA = "0xFCF280", Offset = "0xFCE680", VA = "0x10FCF280")]
		public static int GenerateKey()
		{
			return 0;
		}

		// Token: 0x060002A2 RID: 674 RVA: 0x000046AC File Offset: 0x000028AC
		[Token(Token = "0x600028C")]
		[Address(RVA = "0xFD1400", Offset = "0xFD0800", VA = "0x10FD1400")]
		private static bool CompareVectorsWithTolerance(Vector2 vector1, Vector2 vector2)
		{
			return default(bool);
		}

		// Token: 0x060002A3 RID: 675 RVA: 0x000046C4 File Offset: 0x000028C4
		[Token(Token = "0x600028D")]
		[Address(RVA = "0xFD09C0", Offset = "0xFCFDC0", VA = "0x10FD09C0")]
		public ObscuredVector2.RawEncryptedVector2 GetEncrypted(out int key)
		{
			return default(ObscuredVector2.RawEncryptedVector2);
		}

		// Token: 0x060002A4 RID: 676 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x600028E")]
		[Address(RVA = "0xFD1B10", Offset = "0xFD0F10", VA = "0x10FD1B10")]
		public void SetEncrypted(ObscuredVector2.RawEncryptedVector2 encrypted, int key)
		{
		}

		// Token: 0x060002A5 RID: 677 RVA: 0x000046DC File Offset: 0x000028DC
		[Token(Token = "0x600028F")]
		[Address(RVA = "0xFD1710", Offset = "0xFD0B10", VA = "0x10FD1710")]
		public Vector2 GetDecrypted()
		{
			return default(Vector2);
		}

		// Token: 0x060002A6 RID: 678 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000290")]
		[Address(RVA = "0xFD1A50", Offset = "0xFD0E50", VA = "0x10FD1A50", Slot = "4")]
		public void RandomizeCryptoKey()
		{
		}

		// Token: 0x060002A7 RID: 679 RVA: 0x000046F4 File Offset: 0x000028F4
		[Token(Token = "0x6000291")]
		[Address(RVA = "0xFD17A0", Offset = "0xFD0BA0", VA = "0x10FD17A0")]
		private Vector2 InternalDecrypt()
		{
			return default(Vector2);
		}

		// Token: 0x060002A8 RID: 680 RVA: 0x0000470C File Offset: 0x0000290C
		[Token(Token = "0x6000292")]
		[Address(RVA = "0xFD21D0", Offset = "0xFD15D0", VA = "0x10FD21D0")]
		public static implicit operator ObscuredVector2(Vector2 value)
		{
			return default(ObscuredVector2);
		}

		// Token: 0x060002A9 RID: 681 RVA: 0x00004724 File Offset: 0x00002924
		[Token(Token = "0x6000293")]
		[Address(RVA = "0xFD2200", Offset = "0xFD1600", VA = "0x10FD2200")]
		public static implicit operator Vector2(ObscuredVector2 value)
		{
			return default(Vector2);
		}

		// Token: 0x060002AA RID: 682 RVA: 0x0000473C File Offset: 0x0000293C
		[Token(Token = "0x6000294")]
		[Address(RVA = "0xFD2170", Offset = "0xFD1570", VA = "0x10FD2170")]
		public static implicit operator Vector3(ObscuredVector2 value)
		{
			return default(Vector3);
		}

		// Token: 0x060002AB RID: 683 RVA: 0x00004754 File Offset: 0x00002954
		[Token(Token = "0x6000295")]
		[Address(RVA = "0xFD1770", Offset = "0xFD0B70", VA = "0x10FD1770", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x060002AC RID: 684 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000296")]
		[Address(RVA = "0xFD1BB0", Offset = "0xFD0FB0", VA = "0x10FD1BB0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x060002AD RID: 685 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000297")]
		[Address(RVA = "0xFD1B80", Offset = "0xFD0F80", VA = "0x10FD1B80")]
		public string ToString(string format)
		{
			return null;
		}

		// Token: 0x060002AE RID: 686 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000298")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		[Obsolete]
		public static void SetNewCryptoKey(int newKey)
		{
		}

		// Token: 0x060002AF RID: 687 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000299")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		[Obsolete]
		public void ApplyNewCryptoKey()
		{
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x0000476C File Offset: 0x0000296C
		[Token(Token = "0x600029A")]
		[Address(RVA = "0xFD1590", Offset = "0xFD0990", VA = "0x10FD1590")]
		[Obsolete]
		public static ObscuredVector2.RawEncryptedVector2 Encrypt(Vector2 value)
		{
			return default(ObscuredVector2.RawEncryptedVector2);
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x00004784 File Offset: 0x00002984
		[Token(Token = "0x600029B")]
		[Address(RVA = "0xFD1540", Offset = "0xFD0940", VA = "0x10FD1540")]
		[Obsolete]
		public static Vector2 Decrypt(ObscuredVector2.RawEncryptedVector2 value)
		{
			return default(Vector2);
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x0000479C File Offset: 0x0000299C
		[Token(Token = "0x600029C")]
		[Address(RVA = "0xFD1720", Offset = "0xFD0B20", VA = "0x10FD1720")]
		[Obsolete]
		public ObscuredVector2.RawEncryptedVector2 GetEncrypted()
		{
			return default(ObscuredVector2.RawEncryptedVector2);
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x600029D")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		[Obsolete]
		public void SetEncrypted(ObscuredVector2.RawEncryptedVector2 encrypted)
		{
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x0000212A File Offset: 0x0000032A
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600029E")]
		[Address(RVA = "0xFD1BE0", Offset = "0xFD0FE0", VA = "0x10FD1BE0")]
		static ObscuredVector2()
		{
		}

		// Token: 0x040000A4 RID: 164
		[Token(Token = "0x4000081")]
		private static readonly Vector2 Zero;

		// Token: 0x040000A5 RID: 165
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000082")]
		[SerializeField]
		private int currentCryptoKey;

		// Token: 0x040000A6 RID: 166
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000083")]
		[SerializeField]
		private ObscuredVector2.RawEncryptedVector2 hiddenValue;

		// Token: 0x040000A7 RID: 167
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000084")]
		[SerializeField]
		private bool inited;

		// Token: 0x040000A8 RID: 168
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000085")]
		[SerializeField]
		private Vector2 fakeValue;

		// Token: 0x040000A9 RID: 169
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000086")]
		[SerializeField]
		private bool fakeValueActive;

		// Token: 0x02000021 RID: 33
		[Token(Token = "0x200003B")]
		[Serializable]
		public struct RawEncryptedVector2
		{
			// Token: 0x040000AA RID: 170
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000159")]
			public int x;

			// Token: 0x040000AB RID: 171
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x400015A")]
			public int y;
		}
	}
}
