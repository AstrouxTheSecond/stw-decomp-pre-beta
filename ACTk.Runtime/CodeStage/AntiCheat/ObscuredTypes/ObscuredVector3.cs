using System;
using Cpp2IlInjected;
using UnityEngine;

namespace CodeStage.AntiCheat.ObscuredTypes
{
	// Token: 0x02000024 RID: 36
	[Token(Token = "0x200001C")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	[Serializable]
	public struct ObscuredVector3 : IObscuredType
	{
		// Token: 0x060002D3 RID: 723 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60002BD")]
		[Address(RVA = "0xFD4B80", Offset = "0xFD3F80", VA = "0x10FD4B80")]
		private ObscuredVector3(Vector3 value)
		{
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60002BE")]
		[Address(RVA = "0xFD49E0", Offset = "0xFD3DE0", VA = "0x10FD49E0")]
		public ObscuredVector3(float x, float y, float z)
		{
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x060002D5 RID: 725 RVA: 0x00004964 File Offset: 0x00002B64
		// (set) Token: 0x060002D6 RID: 726 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x17000012")]
		public float x
		{
			[Token(Token = "0x60002BF")]
			[Address(RVA = "0xFD4D30", Offset = "0xFD4130", VA = "0x10FD4D30")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x60002C0")]
			[Address(RVA = "0xFD6030", Offset = "0xFD5430", VA = "0x10FD6030")]
			set
			{
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x060002D7 RID: 727 RVA: 0x0000497C File Offset: 0x00002B7C
		// (set) Token: 0x060002D8 RID: 728 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x17000013")]
		public float y
		{
			[Token(Token = "0x60002C1")]
			[Address(RVA = "0xFD4E40", Offset = "0xFD4240", VA = "0x10FD4E40")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x60002C2")]
			[Address(RVA = "0xFD60A0", Offset = "0xFD54A0", VA = "0x10FD60A0")]
			set
			{
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x060002D9 RID: 729 RVA: 0x00004994 File Offset: 0x00002B94
		// (set) Token: 0x060002DA RID: 730 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x17000014")]
		public float z
		{
			[Token(Token = "0x60002C3")]
			[Address(RVA = "0xFD4F50", Offset = "0xFD4350", VA = "0x10FD4F50")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x60002C4")]
			[Address(RVA = "0xFD6110", Offset = "0xFD5510", VA = "0x10FD6110")]
			set
			{
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x060002DB RID: 731 RVA: 0x000049AC File Offset: 0x00002BAC
		// (set) Token: 0x060002DC RID: 732 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x17000015")]
		public float Item
		{
			[Token(Token = "0x60002C5")]
			[Address(RVA = "0xFD4CA0", Offset = "0xFD40A0", VA = "0x10FD4CA0")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x60002C6")]
			[Address(RVA = "0xFD5F80", Offset = "0xFD5380", VA = "0x10FD5F80")]
			set
			{
			}
		}

		// Token: 0x060002DD RID: 733 RVA: 0x000049C4 File Offset: 0x00002BC4
		[Token(Token = "0x60002C7")]
		[Address(RVA = "0xFD41D0", Offset = "0xFD35D0", VA = "0x10FD41D0")]
		public static ObscuredVector3.RawEncryptedVector3 Encrypt(Vector3 value, int key)
		{
			return default(ObscuredVector3.RawEncryptedVector3);
		}

		// Token: 0x060002DE RID: 734 RVA: 0x000049DC File Offset: 0x00002BDC
		[Token(Token = "0x60002C8")]
		[Address(RVA = "0xFD42D0", Offset = "0xFD36D0", VA = "0x10FD42D0")]
		public static ObscuredVector3.RawEncryptedVector3 Encrypt(float x, float y, float z, int key)
		{
			return default(ObscuredVector3.RawEncryptedVector3);
		}

		// Token: 0x060002DF RID: 735 RVA: 0x000049F4 File Offset: 0x00002BF4
		[Token(Token = "0x60002C9")]
		[Address(RVA = "0xFD4180", Offset = "0xFD3580", VA = "0x10FD4180")]
		public static Vector3 Decrypt(ObscuredVector3.RawEncryptedVector3 value, int key)
		{
			return default(Vector3);
		}

		// Token: 0x060002E0 RID: 736 RVA: 0x00004A0C File Offset: 0x00002C0C
		[Token(Token = "0x60002CA")]
		[Address(RVA = "0xFD4380", Offset = "0xFD3780", VA = "0x10FD4380")]
		public static ObscuredVector3 FromEncrypted(ObscuredVector3.RawEncryptedVector3 encrypted, int key)
		{
			return default(ObscuredVector3);
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x00004A24 File Offset: 0x00002C24
		[Token(Token = "0x60002CB")]
		[Address(RVA = "0xFCF280", Offset = "0xFCE680", VA = "0x10FCF280")]
		public static int GenerateKey()
		{
			return 0;
		}

		// Token: 0x060002E2 RID: 738 RVA: 0x00004A3C File Offset: 0x00002C3C
		[Token(Token = "0x60002CC")]
		[Address(RVA = "0xFD4000", Offset = "0xFD3400", VA = "0x10FD4000")]
		private static bool CompareVectorsWithTolerance(Vector3 vector1, Vector3 vector2)
		{
			return default(bool);
		}

		// Token: 0x060002E3 RID: 739 RVA: 0x00004A54 File Offset: 0x00002C54
		[Token(Token = "0x60002CD")]
		[Address(RVA = "0xFD26E0", Offset = "0xFD1AE0", VA = "0x10FD26E0")]
		public ObscuredVector3.RawEncryptedVector3 GetEncrypted(out int key)
		{
			return default(ObscuredVector3.RawEncryptedVector3);
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60002CE")]
		[Address(RVA = "0xFD4890", Offset = "0xFD3C90", VA = "0x10FD4890")]
		public void SetEncrypted(ObscuredVector3.RawEncryptedVector3 encrypted, int key)
		{
		}

		// Token: 0x060002E5 RID: 741 RVA: 0x00004A6C File Offset: 0x00002C6C
		[Token(Token = "0x60002CF")]
		[Address(RVA = "0xFD4400", Offset = "0xFD3800", VA = "0x10FD4400")]
		public Vector3 GetDecrypted()
		{
			return default(Vector3);
		}

		// Token: 0x060002E6 RID: 742 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60002D0")]
		[Address(RVA = "0xFD47A0", Offset = "0xFD3BA0", VA = "0x10FD47A0", Slot = "4")]
		public void RandomizeCryptoKey()
		{
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x00004A84 File Offset: 0x00002C84
		[Token(Token = "0x60002D1")]
		[Address(RVA = "0xFD44C0", Offset = "0xFD38C0", VA = "0x10FD44C0")]
		private Vector3 InternalDecrypt()
		{
			return default(Vector3);
		}

		// Token: 0x060002E8 RID: 744 RVA: 0x00004A9C File Offset: 0x00002C9C
		[Token(Token = "0x60002D2")]
		[Address(RVA = "0xFD56E0", Offset = "0xFD4AE0", VA = "0x10FD56E0")]
		public static implicit operator ObscuredVector3(Vector3 value)
		{
			return default(ObscuredVector3);
		}

		// Token: 0x060002E9 RID: 745 RVA: 0x00004AB4 File Offset: 0x00002CB4
		[Token(Token = "0x60002D3")]
		[Address(RVA = "0xFD56B0", Offset = "0xFD4AB0", VA = "0x10FD56B0")]
		public static implicit operator Vector3(ObscuredVector3 value)
		{
			return default(Vector3);
		}

		// Token: 0x060002EA RID: 746 RVA: 0x00004ACC File Offset: 0x00002CCC
		[Token(Token = "0x60002D4")]
		[Address(RVA = "0xFD5170", Offset = "0xFD4570", VA = "0x10FD5170")]
		public static ObscuredVector3 operator +(ObscuredVector3 a, ObscuredVector3 b)
		{
			return default(ObscuredVector3);
		}

		// Token: 0x060002EB RID: 747 RVA: 0x00004AE4 File Offset: 0x00002CE4
		[Token(Token = "0x60002D5")]
		[Address(RVA = "0xFD5060", Offset = "0xFD4460", VA = "0x10FD5060")]
		public static ObscuredVector3 operator +(Vector3 a, ObscuredVector3 b)
		{
			return default(ObscuredVector3);
		}

		// Token: 0x060002EC RID: 748 RVA: 0x00004AFC File Offset: 0x00002CFC
		[Token(Token = "0x60002D6")]
		[Address(RVA = "0xFD52A0", Offset = "0xFD46A0", VA = "0x10FD52A0")]
		public static ObscuredVector3 operator +(ObscuredVector3 a, Vector3 b)
		{
			return default(ObscuredVector3);
		}

		// Token: 0x060002ED RID: 749 RVA: 0x00004B14 File Offset: 0x00002D14
		[Token(Token = "0x60002D7")]
		[Address(RVA = "0xFD5D50", Offset = "0xFD5150", VA = "0x10FD5D50")]
		public static ObscuredVector3 operator -(ObscuredVector3 a, ObscuredVector3 b)
		{
			return default(ObscuredVector3);
		}

		// Token: 0x060002EE RID: 750 RVA: 0x00004B2C File Offset: 0x00002D2C
		[Token(Token = "0x60002D8")]
		[Address(RVA = "0xFD5C40", Offset = "0xFD5040", VA = "0x10FD5C40")]
		public static ObscuredVector3 operator -(Vector3 a, ObscuredVector3 b)
		{
			return default(ObscuredVector3);
		}

		// Token: 0x060002EF RID: 751 RVA: 0x00004B44 File Offset: 0x00002D44
		[Token(Token = "0x60002D9")]
		[Address(RVA = "0xFD5B30", Offset = "0xFD4F30", VA = "0x10FD5B30")]
		public static ObscuredVector3 operator -(ObscuredVector3 a, Vector3 b)
		{
			return default(ObscuredVector3);
		}

		// Token: 0x060002F0 RID: 752 RVA: 0x00004B5C File Offset: 0x00002D5C
		[Token(Token = "0x60002DA")]
		[Address(RVA = "0xFD5E80", Offset = "0xFD5280", VA = "0x10FD5E80")]
		public static ObscuredVector3 operator -(ObscuredVector3 a)
		{
			return default(ObscuredVector3);
		}

		// Token: 0x060002F1 RID: 753 RVA: 0x00004B74 File Offset: 0x00002D74
		[Token(Token = "0x60002DB")]
		[Address(RVA = "0xFD5A20", Offset = "0xFD4E20", VA = "0x10FD5A20")]
		public static ObscuredVector3 operator *(ObscuredVector3 a, float d)
		{
			return default(ObscuredVector3);
		}

		// Token: 0x060002F2 RID: 754 RVA: 0x00004B8C File Offset: 0x00002D8C
		[Token(Token = "0x60002DC")]
		[Address(RVA = "0xFD5910", Offset = "0xFD4D10", VA = "0x10FD5910")]
		public static ObscuredVector3 operator *(float d, ObscuredVector3 a)
		{
			return default(ObscuredVector3);
		}

		// Token: 0x060002F3 RID: 755 RVA: 0x00004BA4 File Offset: 0x00002DA4
		[Token(Token = "0x60002DD")]
		[Address(RVA = "0xFD53B0", Offset = "0xFD47B0", VA = "0x10FD53B0")]
		public static ObscuredVector3 operator /(ObscuredVector3 a, float d)
		{
			return default(ObscuredVector3);
		}

		// Token: 0x060002F4 RID: 756 RVA: 0x00004BBC File Offset: 0x00002DBC
		[Token(Token = "0x60002DE")]
		[Address(RVA = "0xFD5600", Offset = "0xFD4A00", VA = "0x10FD5600")]
		public static bool operator ==(ObscuredVector3 lhs, ObscuredVector3 rhs)
		{
			return default(bool);
		}

		// Token: 0x060002F5 RID: 757 RVA: 0x00004BD4 File Offset: 0x00002DD4
		[Token(Token = "0x60002DF")]
		[Address(RVA = "0xFD5560", Offset = "0xFD4960", VA = "0x10FD5560")]
		public static bool operator ==(Vector3 lhs, ObscuredVector3 rhs)
		{
			return default(bool);
		}

		// Token: 0x060002F6 RID: 758 RVA: 0x00004BEC File Offset: 0x00002DEC
		[Token(Token = "0x60002E0")]
		[Address(RVA = "0xFD54C0", Offset = "0xFD48C0", VA = "0x10FD54C0")]
		public static bool operator ==(ObscuredVector3 lhs, Vector3 rhs)
		{
			return default(bool);
		}

		// Token: 0x060002F7 RID: 759 RVA: 0x00004C04 File Offset: 0x00002E04
		[Token(Token = "0x60002E1")]
		[Address(RVA = "0xFD5860", Offset = "0xFD4C60", VA = "0x10FD5860")]
		public static bool operator !=(ObscuredVector3 lhs, ObscuredVector3 rhs)
		{
			return default(bool);
		}

		// Token: 0x060002F8 RID: 760 RVA: 0x00004C1C File Offset: 0x00002E1C
		[Token(Token = "0x60002E2")]
		[Address(RVA = "0xFD57C0", Offset = "0xFD4BC0", VA = "0x10FD57C0")]
		public static bool operator !=(Vector3 lhs, ObscuredVector3 rhs)
		{
			return default(bool);
		}

		// Token: 0x060002F9 RID: 761 RVA: 0x00004C34 File Offset: 0x00002E34
		[Token(Token = "0x60002E3")]
		[Address(RVA = "0xFD5720", Offset = "0xFD4B20", VA = "0x10FD5720")]
		public static bool operator !=(ObscuredVector3 lhs, Vector3 rhs)
		{
			return default(bool);
		}

		// Token: 0x060002FA RID: 762 RVA: 0x00004C4C File Offset: 0x00002E4C
		[Token(Token = "0x60002E4")]
		[Address(RVA = "0xFD4340", Offset = "0xFD3740", VA = "0x10FD4340", Slot = "0")]
		public override bool Equals(object other)
		{
			return default(bool);
		}

		// Token: 0x060002FB RID: 763 RVA: 0x00004C64 File Offset: 0x00002E64
		[Token(Token = "0x60002E5")]
		[Address(RVA = "0xFD4480", Offset = "0xFD3880", VA = "0x10FD4480", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x060002FC RID: 764 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002E6")]
		[Address(RVA = "0xFD48F0", Offset = "0xFD3CF0", VA = "0x10FD48F0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x060002FD RID: 765 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002E7")]
		[Address(RVA = "0xFD4930", Offset = "0xFD3D30", VA = "0x10FD4930")]
		public string ToString(string format)
		{
			return null;
		}

		// Token: 0x060002FE RID: 766 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60002E8")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		[Obsolete]
		public static void SetNewCryptoKey(int newKey)
		{
		}

		// Token: 0x060002FF RID: 767 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60002E9")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		[Obsolete]
		public void ApplyNewCryptoKey()
		{
		}

		// Token: 0x06000300 RID: 768 RVA: 0x00004C7C File Offset: 0x00002E7C
		[Token(Token = "0x60002EA")]
		[Address(RVA = "0xFD4280", Offset = "0xFD3680", VA = "0x10FD4280")]
		[Obsolete]
		public static ObscuredVector3.RawEncryptedVector3 Encrypt(Vector3 value)
		{
			return default(ObscuredVector3.RawEncryptedVector3);
		}

		// Token: 0x06000301 RID: 769 RVA: 0x00004C94 File Offset: 0x00002E94
		[Token(Token = "0x60002EB")]
		[Address(RVA = "0xFD4130", Offset = "0xFD3530", VA = "0x10FD4130")]
		[Obsolete]
		public static Vector3 Decrypt(ObscuredVector3.RawEncryptedVector3 value)
		{
			return default(Vector3);
		}

		// Token: 0x06000302 RID: 770 RVA: 0x00004CAC File Offset: 0x00002EAC
		[Token(Token = "0x60002EC")]
		[Address(RVA = "0xFD4430", Offset = "0xFD3830", VA = "0x10FD4430")]
		[Obsolete]
		public ObscuredVector3.RawEncryptedVector3 GetEncrypted()
		{
			return default(ObscuredVector3.RawEncryptedVector3);
		}

		// Token: 0x06000303 RID: 771 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60002ED")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		[Obsolete]
		public void SetEncrypted(ObscuredVector3.RawEncryptedVector3 encrypted)
		{
		}

		// Token: 0x06000304 RID: 772 RVA: 0x0000212A File Offset: 0x0000032A
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60002EE")]
		[Address(RVA = "0xFD4970", Offset = "0xFD3D70", VA = "0x10FD4970")]
		static ObscuredVector3()
		{
		}

		// Token: 0x040000B4 RID: 180
		[Token(Token = "0x400008D")]
		private static readonly Vector3 Zero;

		// Token: 0x040000B5 RID: 181
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400008E")]
		[SerializeField]
		private int currentCryptoKey;

		// Token: 0x040000B6 RID: 182
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x400008F")]
		[SerializeField]
		private ObscuredVector3.RawEncryptedVector3 hiddenValue;

		// Token: 0x040000B7 RID: 183
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000090")]
		[SerializeField]
		private bool inited;

		// Token: 0x040000B8 RID: 184
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000091")]
		[SerializeField]
		private Vector3 fakeValue;

		// Token: 0x040000B9 RID: 185
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000092")]
		[SerializeField]
		private bool fakeValueActive;

		// Token: 0x02000025 RID: 37
		[Token(Token = "0x200003D")]
		[Serializable]
		public struct RawEncryptedVector3
		{
			// Token: 0x040000BA RID: 186
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400015D")]
			public int x;

			// Token: 0x040000BB RID: 187
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x400015E")]
			public int y;

			// Token: 0x040000BC RID: 188
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400015F")]
			public int z;
		}
	}
}
