using System;
using Cpp2IlInjected;
using UnityEngine;

namespace CodeStage.AntiCheat.ObscuredTypes
{
	// Token: 0x02000022 RID: 34
	[Token(Token = "0x200001B")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	[Serializable]
	public struct ObscuredVector2Int : IObscuredType
	{
		// Token: 0x060002B5 RID: 693 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x600029F")]
		[Address(RVA = "0xFD0EE0", Offset = "0xFD02E0", VA = "0x10FD0EE0")]
		private ObscuredVector2Int(Vector2Int value)
		{
		}

		// Token: 0x060002B6 RID: 694 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60002A0")]
		[Address(RVA = "0xFD0DA0", Offset = "0xFD01A0", VA = "0x10FD0DA0")]
		public ObscuredVector2Int(int x, int y)
		{
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x060002B7 RID: 695 RVA: 0x000047B4 File Offset: 0x000029B4
		// (set) Token: 0x060002B8 RID: 696 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x1700000F")]
		public int x
		{
			[Token(Token = "0x60002A1")]
			[Address(RVA = "0xFD1080", Offset = "0xFD0480", VA = "0x10FD1080")]
			get
			{
				return 0;
			}
			[Token(Token = "0x60002A2")]
			[Address(RVA = "0xFD1340", Offset = "0xFD0740", VA = "0x10FD1340")]
			set
			{
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x060002B9 RID: 697 RVA: 0x000047CC File Offset: 0x000029CC
		// (set) Token: 0x060002BA RID: 698 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x17000010")]
		public int y
		{
			[Token(Token = "0x60002A3")]
			[Address(RVA = "0xFD1140", Offset = "0xFD0540", VA = "0x10FD1140")]
			get
			{
				return 0;
			}
			[Token(Token = "0x60002A4")]
			[Address(RVA = "0xFD13A0", Offset = "0xFD07A0", VA = "0x10FD13A0")]
			set
			{
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x060002BB RID: 699 RVA: 0x000047E4 File Offset: 0x000029E4
		// (set) Token: 0x060002BC RID: 700 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x17000011")]
		public int Item
		{
			[Token(Token = "0x60002A5")]
			[Address(RVA = "0xFD1000", Offset = "0xFD0400", VA = "0x10FD1000")]
			get
			{
				return 0;
			}
			[Token(Token = "0x60002A6")]
			[Address(RVA = "0xFD12C0", Offset = "0xFD06C0", VA = "0x10FD12C0")]
			set
			{
			}
		}

		// Token: 0x060002BD RID: 701 RVA: 0x000047FC File Offset: 0x000029FC
		[Token(Token = "0x60002A7")]
		[Address(RVA = "0xFD0870", Offset = "0xFCFC70", VA = "0x10FD0870")]
		public static ObscuredVector2Int.RawEncryptedVector2Int Encrypt(Vector2Int value, int key)
		{
			return default(ObscuredVector2Int.RawEncryptedVector2Int);
		}

		// Token: 0x060002BE RID: 702 RVA: 0x00004814 File Offset: 0x00002A14
		[Token(Token = "0x60002A8")]
		[Address(RVA = "0xFD0840", Offset = "0xFCFC40", VA = "0x10FD0840")]
		public static ObscuredVector2Int.RawEncryptedVector2Int Encrypt(int x, int y, int key)
		{
			return default(ObscuredVector2Int.RawEncryptedVector2Int);
		}

		// Token: 0x060002BF RID: 703 RVA: 0x0000482C File Offset: 0x00002A2C
		[Token(Token = "0x60002A9")]
		[Address(RVA = "0xFD07F0", Offset = "0xFCFBF0", VA = "0x10FD07F0")]
		public static Vector2Int Decrypt(ObscuredVector2Int.RawEncryptedVector2Int value, int key)
		{
			return default(Vector2Int);
		}

		// Token: 0x060002C0 RID: 704 RVA: 0x00004844 File Offset: 0x00002A44
		[Token(Token = "0x60002AA")]
		[Address(RVA = "0xFD0950", Offset = "0xFCFD50", VA = "0x10FD0950")]
		public static ObscuredVector2Int FromEncrypted(ObscuredVector2Int.RawEncryptedVector2Int encrypted, int key)
		{
			return default(ObscuredVector2Int);
		}

		// Token: 0x060002C1 RID: 705 RVA: 0x0000485C File Offset: 0x00002A5C
		[Token(Token = "0x60002AB")]
		[Address(RVA = "0xFCF280", Offset = "0xFCE680", VA = "0x10FCF280")]
		public static int GenerateKey()
		{
			return 0;
		}

		// Token: 0x060002C2 RID: 706 RVA: 0x00004874 File Offset: 0x00002A74
		[Token(Token = "0x60002AC")]
		[Address(RVA = "0xFD09C0", Offset = "0xFCFDC0", VA = "0x10FD09C0")]
		public ObscuredVector2Int.RawEncryptedVector2Int GetEncrypted(out int key)
		{
			return default(ObscuredVector2Int.RawEncryptedVector2Int);
		}

		// Token: 0x060002C3 RID: 707 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60002AD")]
		[Address(RVA = "0xFD0CC0", Offset = "0xFD00C0", VA = "0x10FD0CC0")]
		public void SetEncrypted(ObscuredVector2Int.RawEncryptedVector2Int encrypted, int key)
		{
		}

		// Token: 0x060002C4 RID: 708 RVA: 0x0000488C File Offset: 0x00002A8C
		[Token(Token = "0x60002AE")]
		[Address(RVA = "0xFD09B0", Offset = "0xFCFDB0", VA = "0x10FD09B0")]
		public Vector2Int GetDecrypted()
		{
			return default(Vector2Int);
		}

		// Token: 0x060002C5 RID: 709 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60002AF")]
		[Address(RVA = "0xFD0C00", Offset = "0xFD0000", VA = "0x10FD0C00", Slot = "4")]
		public void RandomizeCryptoKey()
		{
		}

		// Token: 0x060002C6 RID: 710 RVA: 0x000048A4 File Offset: 0x00002AA4
		[Token(Token = "0x60002B0")]
		[Address(RVA = "0xFD0A60", Offset = "0xFCFE60", VA = "0x10FD0A60")]
		private Vector2Int InternalDecrypt()
		{
			return default(Vector2Int);
		}

		// Token: 0x060002C7 RID: 711 RVA: 0x000048BC File Offset: 0x00002ABC
		[Token(Token = "0x60002B1")]
		[Address(RVA = "0xFD1270", Offset = "0xFD0670", VA = "0x10FD1270")]
		public static implicit operator ObscuredVector2Int(Vector2Int value)
		{
			return default(ObscuredVector2Int);
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x000048D4 File Offset: 0x00002AD4
		[Token(Token = "0x60002B2")]
		[Address(RVA = "0xFD12A0", Offset = "0xFD06A0", VA = "0x10FD12A0")]
		public static implicit operator Vector2Int(ObscuredVector2Int value)
		{
			return default(Vector2Int);
		}

		// Token: 0x060002C9 RID: 713 RVA: 0x000048EC File Offset: 0x00002AEC
		[Token(Token = "0x60002B3")]
		[Address(RVA = "0xFD1200", Offset = "0xFD0600", VA = "0x10FD1200")]
		public static implicit operator Vector2(ObscuredVector2Int value)
		{
			return default(Vector2);
		}

		// Token: 0x060002CA RID: 714 RVA: 0x00004904 File Offset: 0x00002B04
		[Token(Token = "0x60002B4")]
		[Address(RVA = "0xFD0A30", Offset = "0xFCFE30", VA = "0x10FD0A30", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x060002CB RID: 715 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002B5")]
		[Address(RVA = "0xFD0D10", Offset = "0xFD0110", VA = "0x10FD0D10", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x060002CC RID: 716 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60002B6")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		[Obsolete]
		public static void SetNewCryptoKey(int newKey)
		{
		}

		// Token: 0x060002CD RID: 717 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60002B7")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		[Obsolete]
		public void ApplyNewCryptoKey()
		{
		}

		// Token: 0x060002CE RID: 718 RVA: 0x0000491C File Offset: 0x00002B1C
		[Token(Token = "0x60002B8")]
		[Address(RVA = "0xFD0900", Offset = "0xFCFD00", VA = "0x10FD0900")]
		[Obsolete]
		public static ObscuredVector2Int.RawEncryptedVector2Int Encrypt(Vector2Int value)
		{
			return default(ObscuredVector2Int.RawEncryptedVector2Int);
		}

		// Token: 0x060002CF RID: 719 RVA: 0x00004934 File Offset: 0x00002B34
		[Token(Token = "0x60002B9")]
		[Address(RVA = "0xFD07A0", Offset = "0xFCFBA0", VA = "0x10FD07A0")]
		[Obsolete]
		public static Vector2Int Decrypt(ObscuredVector2Int.RawEncryptedVector2Int value)
		{
			return default(Vector2Int);
		}

		// Token: 0x060002D0 RID: 720 RVA: 0x0000494C File Offset: 0x00002B4C
		[Token(Token = "0x60002BA")]
		[Address(RVA = "0xFD09E0", Offset = "0xFCFDE0", VA = "0x10FD09E0")]
		[Obsolete]
		public ObscuredVector2Int.RawEncryptedVector2Int GetEncrypted()
		{
			return default(ObscuredVector2Int.RawEncryptedVector2Int);
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60002BB")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		[Obsolete]
		public void SetEncrypted(ObscuredVector2Int.RawEncryptedVector2Int encrypted)
		{
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x0000212A File Offset: 0x0000032A
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60002BC")]
		[Address(RVA = "0xFD0D40", Offset = "0xFD0140", VA = "0x10FD0D40")]
		static ObscuredVector2Int()
		{
		}

		// Token: 0x040000AC RID: 172
		[Token(Token = "0x4000087")]
		private static readonly Vector2Int Zero;

		// Token: 0x040000AD RID: 173
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000088")]
		[SerializeField]
		private int currentCryptoKey;

		// Token: 0x040000AE RID: 174
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000089")]
		[SerializeField]
		private ObscuredVector2Int.RawEncryptedVector2Int hiddenValue;

		// Token: 0x040000AF RID: 175
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400008A")]
		[SerializeField]
		private bool inited;

		// Token: 0x040000B0 RID: 176
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400008B")]
		[SerializeField]
		private Vector2Int fakeValue;

		// Token: 0x040000B1 RID: 177
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400008C")]
		[SerializeField]
		private bool fakeValueActive;

		// Token: 0x02000023 RID: 35
		[Token(Token = "0x200003C")]
		[Serializable]
		public struct RawEncryptedVector2Int
		{
			// Token: 0x040000B2 RID: 178
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400015B")]
			public int x;

			// Token: 0x040000B3 RID: 179
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x400015C")]
			public int y;
		}
	}
}
