using System;
using Cpp2IlInjected;
using UnityEngine;

namespace CodeStage.AntiCheat.ObscuredTypes
{
	// Token: 0x02000026 RID: 38
	[Token(Token = "0x200001D")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	[Serializable]
	public struct ObscuredVector3Int : IObscuredType
	{
		// Token: 0x06000305 RID: 773 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60002EF")]
		[Address(RVA = "0xFD2D80", Offset = "0xFD2180", VA = "0x10FD2D80")]
		private ObscuredVector3Int(Vector3Int value)
		{
		}

		// Token: 0x06000306 RID: 774 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60002F0")]
		[Address(RVA = "0xFD2C00", Offset = "0xFD2000", VA = "0x10FD2C00")]
		public ObscuredVector3Int(int x, int y, int z)
		{
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000307 RID: 775 RVA: 0x00004CC4 File Offset: 0x00002EC4
		// (set) Token: 0x06000308 RID: 776 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x17000016")]
		public int x
		{
			[Token(Token = "0x60002F1")]
			[Address(RVA = "0xFD2F30", Offset = "0xFD2330", VA = "0x10FD2F30")]
			get
			{
				return 0;
			}
			[Token(Token = "0x60002F2")]
			[Address(RVA = "0xFD3EB0", Offset = "0xFD32B0", VA = "0x10FD3EB0")]
			set
			{
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000309 RID: 777 RVA: 0x00004CDC File Offset: 0x00002EDC
		// (set) Token: 0x0600030A RID: 778 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x17000017")]
		public int y
		{
			[Token(Token = "0x60002F3")]
			[Address(RVA = "0xFD3000", Offset = "0xFD2400", VA = "0x10FD3000")]
			get
			{
				return 0;
			}
			[Token(Token = "0x60002F4")]
			[Address(RVA = "0xFD3F20", Offset = "0xFD3320", VA = "0x10FD3F20")]
			set
			{
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600030B RID: 779 RVA: 0x00004CF4 File Offset: 0x00002EF4
		// (set) Token: 0x0600030C RID: 780 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x17000018")]
		public int z
		{
			[Token(Token = "0x60002F5")]
			[Address(RVA = "0xFD30C0", Offset = "0xFD24C0", VA = "0x10FD30C0")]
			get
			{
				return 0;
			}
			[Token(Token = "0x60002F6")]
			[Address(RVA = "0xFD3F90", Offset = "0xFD3390", VA = "0x10FD3F90")]
			set
			{
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600030D RID: 781 RVA: 0x00004D0C File Offset: 0x00002F0C
		// (set) Token: 0x0600030E RID: 782 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x17000019")]
		public int Item
		{
			[Token(Token = "0x60002F7")]
			[Address(RVA = "0xFD2EA0", Offset = "0xFD22A0", VA = "0x10FD2EA0")]
			get
			{
				return 0;
			}
			[Token(Token = "0x60002F8")]
			[Address(RVA = "0xFD3E10", Offset = "0xFD3210", VA = "0x10FD3E10")]
			set
			{
			}
		}

		// Token: 0x0600030F RID: 783 RVA: 0x00004D24 File Offset: 0x00002F24
		[Token(Token = "0x60002F9")]
		[Address(RVA = "0xFD2490", Offset = "0xFD1890", VA = "0x10FD2490")]
		public static ObscuredVector3Int.RawEncryptedVector3Int Encrypt(Vector3Int value, int key)
		{
			return default(ObscuredVector3Int.RawEncryptedVector3Int);
		}

		// Token: 0x06000310 RID: 784 RVA: 0x00004D3C File Offset: 0x00002F3C
		[Token(Token = "0x60002FA")]
		[Address(RVA = "0xFD25A0", Offset = "0xFD19A0", VA = "0x10FD25A0")]
		public static ObscuredVector3Int.RawEncryptedVector3Int Encrypt(int x, int y, int z, int key)
		{
			return default(ObscuredVector3Int.RawEncryptedVector3Int);
		}

		// Token: 0x06000311 RID: 785 RVA: 0x00004D54 File Offset: 0x00002F54
		[Token(Token = "0x60002FB")]
		[Address(RVA = "0xFD2430", Offset = "0xFD1830", VA = "0x10FD2430")]
		public static Vector3Int Decrypt(ObscuredVector3Int.RawEncryptedVector3Int value, int key)
		{
			return default(Vector3Int);
		}

		// Token: 0x06000312 RID: 786 RVA: 0x00004D6C File Offset: 0x00002F6C
		[Token(Token = "0x60002FC")]
		[Address(RVA = "0xFD2630", Offset = "0xFD1A30", VA = "0x10FD2630")]
		public static ObscuredVector3Int FromEncrypted(ObscuredVector3Int.RawEncryptedVector3Int encrypted, int key)
		{
			return default(ObscuredVector3Int);
		}

		// Token: 0x06000313 RID: 787 RVA: 0x00004D84 File Offset: 0x00002F84
		[Token(Token = "0x60002FD")]
		[Address(RVA = "0xFCF280", Offset = "0xFCE680", VA = "0x10FCF280")]
		public static int GenerateKey()
		{
			return 0;
		}

		// Token: 0x06000314 RID: 788 RVA: 0x00004D9C File Offset: 0x00002F9C
		[Token(Token = "0x60002FE")]
		[Address(RVA = "0xFD26E0", Offset = "0xFD1AE0", VA = "0x10FD26E0")]
		public ObscuredVector3Int.RawEncryptedVector3Int GetEncrypted(out int key)
		{
			return default(ObscuredVector3Int.RawEncryptedVector3Int);
		}

		// Token: 0x06000315 RID: 789 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60002FF")]
		[Address(RVA = "0xFD2AB0", Offset = "0xFD1EB0", VA = "0x10FD2AB0")]
		public void SetEncrypted(ObscuredVector3Int.RawEncryptedVector3Int encrypted, int key)
		{
		}

		// Token: 0x06000316 RID: 790 RVA: 0x00004DB4 File Offset: 0x00002FB4
		[Token(Token = "0x6000300")]
		[Address(RVA = "0xFD26B0", Offset = "0xFD1AB0", VA = "0x10FD26B0")]
		public Vector3Int GetDecrypted()
		{
			return default(Vector3Int);
		}

		// Token: 0x06000317 RID: 791 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000301")]
		[Address(RVA = "0xFD29C0", Offset = "0xFD1DC0", VA = "0x10FD29C0", Slot = "4")]
		public void RandomizeCryptoKey()
		{
		}

		// Token: 0x06000318 RID: 792 RVA: 0x00004DCC File Offset: 0x00002FCC
		[Token(Token = "0x6000302")]
		[Address(RVA = "0xFD27A0", Offset = "0xFD1BA0", VA = "0x10FD27A0")]
		private Vector3Int InternalDecrypt()
		{
			return default(Vector3Int);
		}

		// Token: 0x06000319 RID: 793 RVA: 0x00004DE4 File Offset: 0x00002FE4
		[Token(Token = "0x6000303")]
		[Address(RVA = "0xFD36F0", Offset = "0xFD2AF0", VA = "0x10FD36F0")]
		public static implicit operator ObscuredVector3Int(Vector3Int value)
		{
			return default(ObscuredVector3Int);
		}

		// Token: 0x0600031A RID: 794 RVA: 0x00004DFC File Offset: 0x00002FFC
		[Token(Token = "0x6000304")]
		[Address(RVA = "0xFD36C0", Offset = "0xFD2AC0", VA = "0x10FD36C0")]
		public static implicit operator Vector3Int(ObscuredVector3Int value)
		{
			return default(Vector3Int);
		}

		// Token: 0x0600031B RID: 795 RVA: 0x00004E14 File Offset: 0x00003014
		[Token(Token = "0x6000305")]
		[Address(RVA = "0xFD3730", Offset = "0xFD2B30", VA = "0x10FD3730")]
		public static implicit operator Vector3(ObscuredVector3Int value)
		{
			return default(Vector3);
		}

		// Token: 0x0600031C RID: 796 RVA: 0x00004E2C File Offset: 0x0000302C
		[Token(Token = "0x6000306")]
		[Address(RVA = "0xFD33A0", Offset = "0xFD27A0", VA = "0x10FD33A0")]
		public static ObscuredVector3Int operator +(ObscuredVector3Int a, ObscuredVector3Int b)
		{
			return default(ObscuredVector3Int);
		}

		// Token: 0x0600031D RID: 797 RVA: 0x00004E44 File Offset: 0x00003044
		[Token(Token = "0x6000307")]
		[Address(RVA = "0xFD3290", Offset = "0xFD2690", VA = "0x10FD3290")]
		public static ObscuredVector3Int operator +(Vector3Int a, ObscuredVector3Int b)
		{
			return default(ObscuredVector3Int);
		}

		// Token: 0x0600031E RID: 798 RVA: 0x00004E5C File Offset: 0x0000305C
		[Token(Token = "0x6000308")]
		[Address(RVA = "0xFD3180", Offset = "0xFD2580", VA = "0x10FD3180")]
		public static ObscuredVector3Int operator +(ObscuredVector3Int a, Vector3Int b)
		{
			return default(ObscuredVector3Int);
		}

		// Token: 0x0600031F RID: 799 RVA: 0x00004E74 File Offset: 0x00003074
		[Token(Token = "0x6000309")]
		[Address(RVA = "0xFD3CE0", Offset = "0xFD30E0", VA = "0x10FD3CE0")]
		public static ObscuredVector3Int operator -(ObscuredVector3Int a, ObscuredVector3Int b)
		{
			return default(ObscuredVector3Int);
		}

		// Token: 0x06000320 RID: 800 RVA: 0x00004E8C File Offset: 0x0000308C
		[Token(Token = "0x600030A")]
		[Address(RVA = "0xFD3BD0", Offset = "0xFD2FD0", VA = "0x10FD3BD0")]
		public static ObscuredVector3Int operator -(Vector3Int a, ObscuredVector3Int b)
		{
			return default(ObscuredVector3Int);
		}

		// Token: 0x06000321 RID: 801 RVA: 0x00004EA4 File Offset: 0x000030A4
		[Token(Token = "0x600030B")]
		[Address(RVA = "0xFD3AC0", Offset = "0xFD2EC0", VA = "0x10FD3AC0")]
		public static ObscuredVector3Int operator -(ObscuredVector3Int a, Vector3Int b)
		{
			return default(ObscuredVector3Int);
		}

		// Token: 0x06000322 RID: 802 RVA: 0x00004EBC File Offset: 0x000030BC
		[Token(Token = "0x600030C")]
		[Address(RVA = "0xFD39C0", Offset = "0xFD2DC0", VA = "0x10FD39C0")]
		public static ObscuredVector3Int operator *(ObscuredVector3Int a, int d)
		{
			return default(ObscuredVector3Int);
		}

		// Token: 0x06000323 RID: 803 RVA: 0x00004ED4 File Offset: 0x000030D4
		[Token(Token = "0x600030D")]
		[Address(RVA = "0xFD34D0", Offset = "0xFD28D0", VA = "0x10FD34D0")]
		public static bool operator ==(ObscuredVector3Int lhs, ObscuredVector3Int rhs)
		{
			return default(bool);
		}

		// Token: 0x06000324 RID: 804 RVA: 0x00004EEC File Offset: 0x000030EC
		[Token(Token = "0x600030E")]
		[Address(RVA = "0xFD3620", Offset = "0xFD2A20", VA = "0x10FD3620")]
		public static bool operator ==(Vector3Int lhs, ObscuredVector3Int rhs)
		{
			return default(bool);
		}

		// Token: 0x06000325 RID: 805 RVA: 0x00004F04 File Offset: 0x00003104
		[Token(Token = "0x600030F")]
		[Address(RVA = "0xFD3580", Offset = "0xFD2980", VA = "0x10FD3580")]
		public static bool operator ==(ObscuredVector3Int lhs, Vector3Int rhs)
		{
			return default(bool);
		}

		// Token: 0x06000326 RID: 806 RVA: 0x00004F1C File Offset: 0x0000311C
		[Token(Token = "0x6000310")]
		[Address(RVA = "0xFD3870", Offset = "0xFD2C70", VA = "0x10FD3870")]
		public static bool operator !=(ObscuredVector3Int lhs, ObscuredVector3Int rhs)
		{
			return default(bool);
		}

		// Token: 0x06000327 RID: 807 RVA: 0x00004F34 File Offset: 0x00003134
		[Token(Token = "0x6000311")]
		[Address(RVA = "0xFD37D0", Offset = "0xFD2BD0", VA = "0x10FD37D0")]
		public static bool operator !=(Vector3Int lhs, ObscuredVector3Int rhs)
		{
			return default(bool);
		}

		// Token: 0x06000328 RID: 808 RVA: 0x00004F4C File Offset: 0x0000314C
		[Token(Token = "0x6000312")]
		[Address(RVA = "0xFD3920", Offset = "0xFD2D20", VA = "0x10FD3920")]
		public static bool operator !=(ObscuredVector3Int lhs, Vector3Int rhs)
		{
			return default(bool);
		}

		// Token: 0x06000329 RID: 809 RVA: 0x00004F64 File Offset: 0x00003164
		[Token(Token = "0x6000313")]
		[Address(RVA = "0xFD25F0", Offset = "0xFD19F0", VA = "0x10FD25F0", Slot = "0")]
		public override bool Equals(object other)
		{
			return default(bool);
		}

		// Token: 0x0600032A RID: 810 RVA: 0x00004F7C File Offset: 0x0000317C
		[Token(Token = "0x6000314")]
		[Address(RVA = "0xFD2760", Offset = "0xFD1B60", VA = "0x10FD2760", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x0600032B RID: 811 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000315")]
		[Address(RVA = "0xFD2B10", Offset = "0xFD1F10", VA = "0x10FD2B10", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x0600032C RID: 812 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000316")]
		[Address(RVA = "0xFD2B50", Offset = "0xFD1F50", VA = "0x10FD2B50")]
		public string ToString(string format)
		{
			return null;
		}

		// Token: 0x0600032D RID: 813 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000317")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		[Obsolete]
		public static void SetNewCryptoKey(int newKey)
		{
		}

		// Token: 0x0600032E RID: 814 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000318")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		[Obsolete]
		public void ApplyNewCryptoKey()
		{
		}

		// Token: 0x0600032F RID: 815 RVA: 0x00004F94 File Offset: 0x00003194
		[Token(Token = "0x6000319")]
		[Address(RVA = "0xFD2550", Offset = "0xFD1950", VA = "0x10FD2550")]
		[Obsolete]
		public static ObscuredVector3Int.RawEncryptedVector3Int Encrypt(Vector3Int value)
		{
			return default(ObscuredVector3Int.RawEncryptedVector3Int);
		}

		// Token: 0x06000330 RID: 816 RVA: 0x00004FAC File Offset: 0x000031AC
		[Token(Token = "0x600031A")]
		[Address(RVA = "0xFD23E0", Offset = "0xFD17E0", VA = "0x10FD23E0")]
		[Obsolete]
		public static Vector3Int Decrypt(ObscuredVector3Int.RawEncryptedVector3Int value)
		{
			return default(Vector3Int);
		}

		// Token: 0x06000331 RID: 817 RVA: 0x00004FC4 File Offset: 0x000031C4
		[Token(Token = "0x600031B")]
		[Address(RVA = "0xFD2710", Offset = "0xFD1B10", VA = "0x10FD2710")]
		[Obsolete]
		public ObscuredVector3Int.RawEncryptedVector3Int GetEncrypted()
		{
			return default(ObscuredVector3Int.RawEncryptedVector3Int);
		}

		// Token: 0x06000332 RID: 818 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x600031C")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		[Obsolete]
		public void SetEncrypted(ObscuredVector3Int.RawEncryptedVector3Int encrypted)
		{
		}

		// Token: 0x06000333 RID: 819 RVA: 0x0000212A File Offset: 0x0000032A
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600031D")]
		[Address(RVA = "0xFD2B90", Offset = "0xFD1F90", VA = "0x10FD2B90")]
		static ObscuredVector3Int()
		{
		}

		// Token: 0x040000BD RID: 189
		[Token(Token = "0x4000093")]
		private static readonly Vector3Int Zero;

		// Token: 0x040000BE RID: 190
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000094")]
		[SerializeField]
		private int currentCryptoKey;

		// Token: 0x040000BF RID: 191
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000095")]
		[SerializeField]
		private ObscuredVector3Int.RawEncryptedVector3Int hiddenValue;

		// Token: 0x040000C0 RID: 192
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000096")]
		[SerializeField]
		private bool inited;

		// Token: 0x040000C1 RID: 193
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000097")]
		[SerializeField]
		private Vector3Int fakeValue;

		// Token: 0x040000C2 RID: 194
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000098")]
		[SerializeField]
		private bool fakeValueActive;

		// Token: 0x02000027 RID: 39
		[Token(Token = "0x200003E")]
		[Serializable]
		public struct RawEncryptedVector3Int
		{
			// Token: 0x040000C3 RID: 195
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000160")]
			public int x;

			// Token: 0x040000C4 RID: 196
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x4000161")]
			public int y;

			// Token: 0x040000C5 RID: 197
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000162")]
			public int z;
		}
	}
}
