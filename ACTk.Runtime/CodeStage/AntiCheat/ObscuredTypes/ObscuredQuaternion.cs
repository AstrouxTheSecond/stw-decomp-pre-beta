using System;
using Cpp2IlInjected;
using UnityEngine;

namespace CodeStage.AntiCheat.ObscuredTypes
{
	// Token: 0x02000018 RID: 24
	[Token(Token = "0x2000013")]
	[Serializable]
	public struct ObscuredQuaternion : IObscuredType
	{
		// Token: 0x060001A8 RID: 424 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000192")]
		[Address(RVA = "0x915930", Offset = "0x914D30", VA = "0x10915930")]
		private ObscuredQuaternion(Quaternion value)
		{
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000193")]
		[Address(RVA = "0x915A00", Offset = "0x914E00", VA = "0x10915A00")]
		public ObscuredQuaternion(float x, float y, float z, float w)
		{
		}

		// Token: 0x060001AA RID: 426 RVA: 0x000038B4 File Offset: 0x00001AB4
		[Token(Token = "0x6000194")]
		[Address(RVA = "0x915160", Offset = "0x914560", VA = "0x10915160")]
		public static ObscuredQuaternion.RawEncryptedQuaternion Encrypt(Quaternion value, int key)
		{
			return default(ObscuredQuaternion.RawEncryptedQuaternion);
		}

		// Token: 0x060001AB RID: 427 RVA: 0x000038CC File Offset: 0x00001ACC
		[Token(Token = "0x6000195")]
		[Address(RVA = "0x915250", Offset = "0x914650", VA = "0x10915250")]
		public static ObscuredQuaternion.RawEncryptedQuaternion Encrypt(float x, float y, float z, float w, int key)
		{
			return default(ObscuredQuaternion.RawEncryptedQuaternion);
		}

		// Token: 0x060001AC RID: 428 RVA: 0x000038E4 File Offset: 0x00001AE4
		[Token(Token = "0x6000196")]
		[Address(RVA = "0x915020", Offset = "0x914420", VA = "0x10915020")]
		public static Quaternion Decrypt(ObscuredQuaternion.RawEncryptedQuaternion value, int key)
		{
			return default(Quaternion);
		}

		// Token: 0x060001AD RID: 429 RVA: 0x000038FC File Offset: 0x00001AFC
		[Token(Token = "0x6000197")]
		[Address(RVA = "0x915300", Offset = "0x914700", VA = "0x10915300")]
		public static ObscuredQuaternion FromEncrypted(ObscuredQuaternion.RawEncryptedQuaternion encrypted, int key)
		{
			return default(ObscuredQuaternion);
		}

		// Token: 0x060001AE RID: 430 RVA: 0x00003914 File Offset: 0x00001B14
		[Token(Token = "0x6000198")]
		[Address(RVA = "0x913850", Offset = "0x912C50", VA = "0x10913850")]
		public static int GenerateKey()
		{
			return 0;
		}

		// Token: 0x060001AF RID: 431 RVA: 0x0000392C File Offset: 0x00001B2C
		[Token(Token = "0x6000199")]
		[Address(RVA = "0x914EB0", Offset = "0x9142B0", VA = "0x10914EB0")]
		private static bool CompareQuaternionsWithTolerance(Quaternion q1, Quaternion q2)
		{
			return default(bool);
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x00003944 File Offset: 0x00001B44
		[Token(Token = "0x600019A")]
		[Address(RVA = "0x915400", Offset = "0x914800", VA = "0x10915400")]
		public ObscuredQuaternion.RawEncryptedQuaternion GetEncrypted(out int key)
		{
			return default(ObscuredQuaternion.RawEncryptedQuaternion);
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x600019B")]
		[Address(RVA = "0x915810", Offset = "0x914C10", VA = "0x10915810")]
		public void SetEncrypted(ObscuredQuaternion.RawEncryptedQuaternion encrypted, int key)
		{
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x0000395C File Offset: 0x00001B5C
		[Token(Token = "0x600019C")]
		[Address(RVA = "0x915380", Offset = "0x914780", VA = "0x10915380")]
		public Quaternion GetDecrypted()
		{
			return default(Quaternion);
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x600019D")]
		[Address(RVA = "0x915780", Offset = "0x914B80", VA = "0x10915780", Slot = "4")]
		public void RandomizeCryptoKey()
		{
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x00003974 File Offset: 0x00001B74
		[Token(Token = "0x600019E")]
		[Address(RVA = "0x915450", Offset = "0x914850", VA = "0x10915450")]
		private Quaternion InternalDecrypt()
		{
			return default(Quaternion);
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x0000398C File Offset: 0x00001B8C
		[Token(Token = "0x600019F")]
		[Address(RVA = "0x915BC0", Offset = "0x914FC0", VA = "0x10915BC0")]
		public static implicit operator ObscuredQuaternion(Quaternion value)
		{
			return default(ObscuredQuaternion);
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x000039A4 File Offset: 0x00001BA4
		[Token(Token = "0x60001A0")]
		[Address(RVA = "0x915B90", Offset = "0x914F90", VA = "0x10915B90")]
		public static implicit operator Quaternion(ObscuredQuaternion value)
		{
			return default(Quaternion);
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x000039BC File Offset: 0x00001BBC
		[Token(Token = "0x60001A1")]
		[Address(RVA = "0x915420", Offset = "0x914820", VA = "0x10915420", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001A2")]
		[Address(RVA = "0x915860", Offset = "0x914C60", VA = "0x10915860", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001A3")]
		[Address(RVA = "0x915890", Offset = "0x914C90", VA = "0x10915890")]
		public string ToString(string format)
		{
			return null;
		}

		// Token: 0x060001BA RID: 442 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60001A4")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		[Obsolete]
		public static void SetNewCryptoKey(int newKey)
		{
		}

		// Token: 0x060001BB RID: 443 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60001A5")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		[Obsolete]
		public void ApplyNewCryptoKey()
		{
		}

		// Token: 0x060001BC RID: 444 RVA: 0x000039D4 File Offset: 0x00001BD4
		[Token(Token = "0x60001A6")]
		[Address(RVA = "0x915110", Offset = "0x914510", VA = "0x10915110")]
		[Obsolete]
		public static ObscuredQuaternion.RawEncryptedQuaternion Encrypt(Quaternion value)
		{
			return default(ObscuredQuaternion.RawEncryptedQuaternion);
		}

		// Token: 0x060001BD RID: 445 RVA: 0x000039EC File Offset: 0x00001BEC
		[Token(Token = "0x60001A7")]
		[Address(RVA = "0x9150C0", Offset = "0x9144C0", VA = "0x109150C0")]
		[Obsolete]
		public static Quaternion Decrypt(ObscuredQuaternion.RawEncryptedQuaternion value)
		{
			return default(Quaternion);
		}

		// Token: 0x060001BE RID: 446 RVA: 0x00003A04 File Offset: 0x00001C04
		[Token(Token = "0x60001A8")]
		[Address(RVA = "0x9153B0", Offset = "0x9147B0", VA = "0x109153B0")]
		[Obsolete]
		public ObscuredQuaternion.RawEncryptedQuaternion GetEncrypted()
		{
			return default(ObscuredQuaternion.RawEncryptedQuaternion);
		}

		// Token: 0x060001BF RID: 447 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60001A9")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		[Obsolete]
		public void SetEncrypted(ObscuredQuaternion.RawEncryptedQuaternion encrypted)
		{
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x0000212A File Offset: 0x0000032A
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60001AA")]
		[Address(RVA = "0x9158C0", Offset = "0x914CC0", VA = "0x109158C0")]
		static ObscuredQuaternion()
		{
		}

		// Token: 0x0400007A RID: 122
		[Token(Token = "0x400005B")]
		private static readonly Quaternion Identity;

		// Token: 0x0400007B RID: 123
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400005C")]
		[SerializeField]
		private int currentCryptoKey;

		// Token: 0x0400007C RID: 124
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x400005D")]
		[SerializeField]
		private ObscuredQuaternion.RawEncryptedQuaternion hiddenValue;

		// Token: 0x0400007D RID: 125
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400005E")]
		[SerializeField]
		private bool inited;

		// Token: 0x0400007E RID: 126
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400005F")]
		[SerializeField]
		private Quaternion fakeValue;

		// Token: 0x0400007F RID: 127
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000060")]
		[SerializeField]
		private bool fakeValueActive;

		// Token: 0x02000019 RID: 25
		[Token(Token = "0x200003A")]
		[Serializable]
		public struct RawEncryptedQuaternion
		{
			// Token: 0x04000080 RID: 128
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000155")]
			public int x;

			// Token: 0x04000081 RID: 129
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x4000156")]
			public int y;

			// Token: 0x04000082 RID: 130
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000157")]
			public int z;

			// Token: 0x04000083 RID: 131
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000158")]
			public int w;
		}
	}
}
