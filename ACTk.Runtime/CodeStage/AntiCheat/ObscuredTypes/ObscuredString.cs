using System;
using Cpp2IlInjected;
using UnityEngine;

namespace CodeStage.AntiCheat.ObscuredTypes
{
	// Token: 0x0200001C RID: 28
	[Token(Token = "0x2000016")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	[Serializable]
	public sealed class ObscuredString : IObscuredType, IComparable<ObscuredString>, IComparable<string>, IComparable
	{
		// Token: 0x06000201 RID: 513 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60001EB")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		private ObscuredString()
		{
		}

		// Token: 0x06000202 RID: 514 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60001EC")]
		[Address(RVA = "0xFCED10", Offset = "0xFCE110", VA = "0x10FCED10")]
		private ObscuredString(string value)
		{
		}

		// Token: 0x06000203 RID: 515 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001ED")]
		[Address(RVA = "0xFCE050", Offset = "0xFCD450", VA = "0x10FCE050")]
		public static char[] Encrypt(string value, string key)
		{
			return null;
		}

		// Token: 0x06000204 RID: 516 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001EE")]
		[Address(RVA = "0xFCE090", Offset = "0xFCD490", VA = "0x10FCE090")]
		public static char[] Encrypt(string value, char[] key)
		{
			return null;
		}

		// Token: 0x06000205 RID: 517 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001EF")]
		[Address(RVA = "0xFCE040", Offset = "0xFCD440", VA = "0x10FCE040")]
		public static char[] Encrypt(char[] value, char[] key)
		{
			return null;
		}

		// Token: 0x06000206 RID: 518 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001F0")]
		[Address(RVA = "0xFCDE20", Offset = "0xFCD220", VA = "0x10FCDE20")]
		public static string Decrypt(char[] value, string key)
		{
			return null;
		}

		// Token: 0x06000207 RID: 519 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001F1")]
		[Address(RVA = "0xFCDE60", Offset = "0xFCD260", VA = "0x10FCDE60")]
		public static string Decrypt(char[] value, char[] key)
		{
			return null;
		}

		// Token: 0x06000208 RID: 520 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001F2")]
		[Address(RVA = "0xFCE460", Offset = "0xFCD860", VA = "0x10FCE460")]
		public static ObscuredString FromEncrypted(char[] encrypted, char[] key)
		{
			return null;
		}

		// Token: 0x06000209 RID: 521 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001F3")]
		[Address(RVA = "0xFCE360", Offset = "0xFCD760", VA = "0x10FCE360")]
		[Obsolete]
		public static ObscuredString FromEncrypted(string encrypted, string key = "4441")
		{
			return null;
		}

		// Token: 0x0600020A RID: 522 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001F4")]
		[Address(RVA = "0xFCE4F0", Offset = "0xFCD8F0", VA = "0x10FCE4F0")]
		public static char[] GenerateKey()
		{
			return null;
		}

		// Token: 0x0600020B RID: 523 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60001F5")]
		[Address(RVA = "0xFCE560", Offset = "0xFCD960", VA = "0x10FCE560")]
		public static void GenerateKey(ref char[] arrayToFill)
		{
		}

		// Token: 0x0600020C RID: 524 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001F6")]
		[Address(RVA = "0xFCE540", Offset = "0xFCD940", VA = "0x10FCE540")]
		[Obsolete]
		public static char[] GenerateKey(char[] arrayToFill)
		{
			return null;
		}

		// Token: 0x0600020D RID: 525 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001F7")]
		[Address(RVA = "0xFCE940", Offset = "0xFCDD40", VA = "0x10FCE940")]
		internal static char[] InternalEncryptDecrypt(char[] value, char[] key)
		{
			return null;
		}

		// Token: 0x0600020E RID: 526 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001F8")]
		[Address(RVA = "0xFCDE90", Offset = "0xFCD290", VA = "0x10FCDE90")]
		internal static string EncryptDecryptObsolete(string value, string key)
		{
			return null;
		}

		// Token: 0x0600020F RID: 527 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001F9")]
		[Address(RVA = "0xFCE610", Offset = "0xFCDA10", VA = "0x10FCE610")]
		public char[] GetEncrypted(out char[] key)
		{
			return null;
		}

		// Token: 0x06000210 RID: 528 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60001FA")]
		[Address(RVA = "0xFCEBF0", Offset = "0xFCDFF0", VA = "0x10FCEBF0")]
		public void SetEncrypted(char[] encrypted, char[] key)
		{
		}

		// Token: 0x06000211 RID: 529 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60001FB")]
		[Address(RVA = "0xFCEB30", Offset = "0xFCDF30", VA = "0x10FCEB30")]
		[Obsolete]
		public void SetEncrypted(string encrypted, string key)
		{
		}

		// Token: 0x06000212 RID: 530 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001FC")]
		[Address(RVA = "0xFCE5F0", Offset = "0xFCD9F0", VA = "0x10FCE5F0")]
		public string GetDecrypted()
		{
			return null;
		}

		// Token: 0x06000213 RID: 531 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001FD")]
		[Address(RVA = "0xFCE5E0", Offset = "0xFCD9E0", VA = "0x10FCE5E0")]
		public char[] GetDecryptedToChars()
		{
			return null;
		}

		// Token: 0x06000214 RID: 532 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60001FE")]
		[Address(RVA = "0xFCEAF0", Offset = "0xFCDEF0", VA = "0x10FCEAF0", Slot = "4")]
		public void RandomizeCryptoKey()
		{
		}

		// Token: 0x06000215 RID: 533 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001FF")]
		[Address(RVA = "0xFCE5F0", Offset = "0xFCD9F0", VA = "0x10FCE5F0")]
		private string InternalDecryptToString()
		{
			return null;
		}

		// Token: 0x06000216 RID: 534 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000200")]
		[Address(RVA = "0xFCE730", Offset = "0xFCDB30", VA = "0x10FCE730")]
		private char[] InternalDecrypt()
		{
			return null;
		}

		// Token: 0x06000217 RID: 535 RVA: 0x00003E3C File Offset: 0x0000203C
		[Token(Token = "0x6000201")]
		[Address(RVA = "0xFCDCD0", Offset = "0xFCD0D0", VA = "0x10FCDCD0")]
		private bool CompareCharsToString(char[] chars, string s)
		{
			return default(bool);
		}

		// Token: 0x06000218 RID: 536 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000202")]
		[Address(RVA = "0xFCEA40", Offset = "0xFCDE40", VA = "0x10FCEA40")]
		internal void MigrateFromACTkV1()
		{
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000219 RID: 537 RVA: 0x00003E54 File Offset: 0x00002054
		[Token(Token = "0x1700000A")]
		public int Length
		{
			[Token(Token = "0x6000203")]
			[Address(RVA = "0x5F5690", Offset = "0x5F4A90", VA = "0x105F5690")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600021A RID: 538 RVA: 0x00003E6C File Offset: 0x0000206C
		[Token(Token = "0x1700000B")]
		public char Item
		{
			[Token(Token = "0x6000204")]
			[Address(RVA = "0xFCEDA0", Offset = "0xFCE1A0", VA = "0x10FCEDA0")]
			get
			{
				return '\0';
			}
		}

		// Token: 0x0600021B RID: 539 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000205")]
		[Address(RVA = "0xFCEE90", Offset = "0xFCE290", VA = "0x10FCEE90")]
		public static implicit operator ObscuredString(string value)
		{
			return null;
		}

		// Token: 0x0600021C RID: 540 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000206")]
		[Address(RVA = "0xFCEF50", Offset = "0xFCE350", VA = "0x10FCEF50")]
		public static implicit operator string(ObscuredString value)
		{
			return null;
		}

		// Token: 0x0600021D RID: 541 RVA: 0x00003E84 File Offset: 0x00002084
		[Token(Token = "0x6000207")]
		[Address(RVA = "0xFCEE30", Offset = "0xFCE230", VA = "0x10FCEE30")]
		public static bool operator ==(ObscuredString a, ObscuredString b)
		{
			return default(bool);
		}

		// Token: 0x0600021E RID: 542 RVA: 0x00003E9C File Offset: 0x0000209C
		[Token(Token = "0x6000208")]
		[Address(RVA = "0xFCEF80", Offset = "0xFCE380", VA = "0x10FCEF80")]
		public static bool operator !=(ObscuredString a, ObscuredString b)
		{
			return default(bool);
		}

		// Token: 0x0600021F RID: 543 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000209")]
		[Address(RVA = "0xFCEC80", Offset = "0xFCE080", VA = "0x10FCEC80")]
		public string Substring(int startIndex)
		{
			return null;
		}

		// Token: 0x06000220 RID: 544 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600020A")]
		[Address(RVA = "0xFCECD0", Offset = "0xFCE0D0", VA = "0x10FCECD0")]
		public string Substring(int startIndex, int length)
		{
			return null;
		}

		// Token: 0x06000221 RID: 545 RVA: 0x00003EB4 File Offset: 0x000020B4
		[Token(Token = "0x600020B")]
		[Address(RVA = "0xFCEC40", Offset = "0xFCE040", VA = "0x10FCEC40")]
		public bool StartsWith(string value, StringComparison comparisonType = StringComparison.CurrentCulture)
		{
			return default(bool);
		}

		// Token: 0x06000222 RID: 546 RVA: 0x00003ECC File Offset: 0x000020CC
		[Token(Token = "0x600020C")]
		[Address(RVA = "0xFCE0C0", Offset = "0xFCD4C0", VA = "0x10FCE0C0")]
		public bool EndsWith(string value, StringComparison comparisonType = StringComparison.CurrentCulture)
		{
			return default(bool);
		}

		// Token: 0x06000223 RID: 547 RVA: 0x00003EE4 File Offset: 0x000020E4
		[Token(Token = "0x600020D")]
		[Address(RVA = "0xFCE680", Offset = "0xFCDA80", VA = "0x10FCE680", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x06000224 RID: 548 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600020E")]
		[Address(RVA = "0xFCE5F0", Offset = "0xFCD9F0", VA = "0x10FCE5F0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x06000225 RID: 549 RVA: 0x00003EFC File Offset: 0x000020FC
		[Token(Token = "0x600020F")]
		[Address(RVA = "0xFCE240", Offset = "0xFCD640", VA = "0x10FCE240", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		// Token: 0x06000226 RID: 550 RVA: 0x00003F14 File Offset: 0x00002114
		[Token(Token = "0x6000210")]
		[Address(RVA = "0xFCE100", Offset = "0xFCD500", VA = "0x10FCE100")]
		public bool Equals(ObscuredString value)
		{
			return default(bool);
		}

		// Token: 0x06000227 RID: 551 RVA: 0x00003F2C File Offset: 0x0000212C
		[Token(Token = "0x6000211")]
		[Address(RVA = "0xFCE1F0", Offset = "0xFCD5F0", VA = "0x10FCE1F0")]
		public bool Equals(ObscuredString value, StringComparison comparisonType)
		{
			return default(bool);
		}

		// Token: 0x06000228 RID: 552 RVA: 0x00003F44 File Offset: 0x00002144
		[Token(Token = "0x6000212")]
		[Address(RVA = "0xFCDD80", Offset = "0xFCD180", VA = "0x10FCDD80", Slot = "5")]
		public int CompareTo(ObscuredString other)
		{
			return 0;
		}

		// Token: 0x06000229 RID: 553 RVA: 0x00003F5C File Offset: 0x0000215C
		[Token(Token = "0x6000213")]
		[Address(RVA = "0xFCDDE0", Offset = "0xFCD1E0", VA = "0x10FCDDE0", Slot = "6")]
		public int CompareTo(string other)
		{
			return 0;
		}

		// Token: 0x0600022A RID: 554 RVA: 0x00003F74 File Offset: 0x00002174
		[Token(Token = "0x6000214")]
		[Address(RVA = "0xFCDD40", Offset = "0xFCD140", VA = "0x10FCDD40", Slot = "7")]
		public int CompareTo(object obj)
		{
			return 0;
		}

		// Token: 0x0600022B RID: 555 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000215")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		[Obsolete]
		public static void SetNewCryptoKey(string newKey)
		{
		}

		// Token: 0x0600022C RID: 556 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000216")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		[Obsolete]
		public void ApplyNewCryptoKey()
		{
		}

		// Token: 0x0600022D RID: 557 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000217")]
		[Address(RVA = "0xFCDFE0", Offset = "0xFCD3E0", VA = "0x10FCDFE0")]
		[Obsolete]
		public static string EncryptDecrypt(string value)
		{
			return null;
		}

		// Token: 0x0600022E RID: 558 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000218")]
		[Address(RVA = "0xFCE030", Offset = "0xFCD430", VA = "0x10FCE030")]
		[Obsolete]
		public static string EncryptDecrypt(string value, string key)
		{
			return null;
		}

		// Token: 0x0600022F RID: 559 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000219")]
		[Address(RVA = "0xFCE630", Offset = "0xFCDA30", VA = "0x10FCE630")]
		[Obsolete]
		public string GetEncrypted()
		{
			return null;
		}

		// Token: 0x06000230 RID: 560 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x600021A")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		[Obsolete]
		public void SetEncrypted(string encrypted)
		{
		}

		// Token: 0x06000231 RID: 561 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600021B")]
		[Address(RVA = "0xFCE6C0", Offset = "0xFCDAC0", VA = "0x10FCE6C0")]
		internal static string GetStringObsolete(byte[] bytes)
		{
			return null;
		}

		// Token: 0x06000232 RID: 562 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600021C")]
		[Address(RVA = "0xFCE570", Offset = "0xFCD970", VA = "0x10FCE570")]
		internal static byte[] GetBytesObsolete(string str)
		{
			return null;
		}

		// Token: 0x06000233 RID: 563 RVA: 0x00003F8C File Offset: 0x0000218C
		[Token(Token = "0x600021D")]
		[Address(RVA = "0xFCDC60", Offset = "0xFCD060", VA = "0x10FCDC60")]
		private static bool ArraysEquals(char[] a1, char[] a2)
		{
			return default(bool);
		}

		// Token: 0x0400008E RID: 142
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400006B")]
		[SerializeField]
		private string currentCryptoKey;

		// Token: 0x0400008F RID: 143
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400006C")]
		[SerializeField]
		private byte[] hiddenValue;

		// Token: 0x04000090 RID: 144
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400006D")]
		[SerializeField]
		private char[] cryptoKey;

		// Token: 0x04000091 RID: 145
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400006E")]
		[SerializeField]
		private char[] hiddenChars;

		// Token: 0x04000092 RID: 146
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400006F")]
		[SerializeField]
		private bool inited;

		// Token: 0x04000093 RID: 147
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000070")]
		[SerializeField]
		private string fakeValue;

		// Token: 0x04000094 RID: 148
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000071")]
		[SerializeField]
		private bool fakeValueActive;
	}
}
