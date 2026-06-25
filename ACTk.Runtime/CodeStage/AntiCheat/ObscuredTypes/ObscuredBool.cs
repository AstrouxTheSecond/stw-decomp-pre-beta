using System;
using Cpp2IlInjected;
using UnityEngine;

namespace CodeStage.AntiCheat.ObscuredTypes
{
	// Token: 0x0200000D RID: 13
	[Token(Token = "0x200000B")]
	[Serializable]
	public struct ObscuredBool : IObscuredType, IEquatable<ObscuredBool>, IComparable<ObscuredBool>, IComparable<bool>, IComparable
	{
		// Token: 0x0600008E RID: 142 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x600008E")]
		[Address(RVA = "0x910A20", Offset = "0x90FE20", VA = "0x10910A20")]
		private ObscuredBool(bool value)
		{
		}

		// Token: 0x0600008F RID: 143 RVA: 0x00002594 File Offset: 0x00000794
		[Token(Token = "0x600008F")]
		[Address(RVA = "0x910600", Offset = "0x90FA00", VA = "0x10910600")]
		public static int Encrypt(bool value, byte key)
		{
			return 0;
		}

		// Token: 0x06000090 RID: 144 RVA: 0x000025AC File Offset: 0x000007AC
		[Token(Token = "0x6000090")]
		[Address(RVA = "0x910590", Offset = "0x90F990", VA = "0x10910590")]
		public static bool Decrypt(int value, byte key)
		{
			return default(bool);
		}

		// Token: 0x06000091 RID: 145 RVA: 0x000025C4 File Offset: 0x000007C4
		[Token(Token = "0x6000091")]
		[Address(RVA = "0x9107A0", Offset = "0x90FBA0", VA = "0x109107A0")]
		public static ObscuredBool FromEncrypted(int encrypted, byte key)
		{
			return default(ObscuredBool);
		}

		// Token: 0x06000092 RID: 146 RVA: 0x000025DC File Offset: 0x000007DC
		[Token(Token = "0x6000092")]
		[Address(RVA = "0x9107F0", Offset = "0x90FBF0", VA = "0x109107F0")]
		public static byte GenerateKey()
		{
			return 0;
		}

		// Token: 0x06000093 RID: 147 RVA: 0x000025F4 File Offset: 0x000007F4
		[Token(Token = "0x6000093")]
		[Address(RVA = "0x910860", Offset = "0x90FC60", VA = "0x10910860")]
		public int GetEncrypted(out byte key)
		{
			return 0;
		}

		// Token: 0x06000094 RID: 148 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000094")]
		[Address(RVA = "0x9109A0", Offset = "0x90FDA0", VA = "0x109109A0")]
		public void SetEncrypted(int encrypted, byte key)
		{
		}

		// Token: 0x06000095 RID: 149 RVA: 0x0000260C File Offset: 0x0000080C
		[Token(Token = "0x6000095")]
		[Address(RVA = "0x910800", Offset = "0x90FC00", VA = "0x10910800")]
		public bool GetDecrypted()
		{
			return default(bool);
		}

		// Token: 0x06000096 RID: 150 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x6000096")]
		[Address(RVA = "0x910960", Offset = "0x90FD60", VA = "0x10910960", Slot = "4")]
		public void RandomizeCryptoKey()
		{
		}

		// Token: 0x06000097 RID: 151 RVA: 0x00002624 File Offset: 0x00000824
		[Token(Token = "0x6000097")]
		[Address(RVA = "0x9108B0", Offset = "0x90FCB0", VA = "0x109108B0")]
		private bool InternalDecrypt()
		{
			return default(bool);
		}

		// Token: 0x06000098 RID: 152 RVA: 0x0000263C File Offset: 0x0000083C
		[Token(Token = "0x6000098")]
		[Address(RVA = "0x910A70", Offset = "0x90FE70", VA = "0x10910A70")]
		public static implicit operator ObscuredBool(bool value)
		{
			return default(ObscuredBool);
		}

		// Token: 0x06000099 RID: 153 RVA: 0x00002654 File Offset: 0x00000854
		[Token(Token = "0x6000099")]
		[Address(RVA = "0x910AD0", Offset = "0x90FED0", VA = "0x10910AD0")]
		public static implicit operator bool(ObscuredBool value)
		{
			return default(bool);
		}

		// Token: 0x0600009A RID: 154 RVA: 0x0000266C File Offset: 0x0000086C
		[Token(Token = "0x600009A")]
		[Address(RVA = "0x910880", Offset = "0x90FC80", VA = "0x10910880", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600009B")]
		[Address(RVA = "0x9109F0", Offset = "0x90FDF0", VA = "0x109109F0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00002684 File Offset: 0x00000884
		[Token(Token = "0x600009C")]
		[Address(RVA = "0x910620", Offset = "0x90FA20", VA = "0x10910620", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		// Token: 0x0600009D RID: 157 RVA: 0x0000269C File Offset: 0x0000089C
		[Token(Token = "0x600009D")]
		[Address(RVA = "0x9106F0", Offset = "0x90FAF0", VA = "0x109106F0", Slot = "5")]
		public bool Equals(ObscuredBool obj)
		{
			return default(bool);
		}

		// Token: 0x0600009E RID: 158 RVA: 0x000026B4 File Offset: 0x000008B4
		[Token(Token = "0x600009E")]
		[Address(RVA = "0x9104D0", Offset = "0x90F8D0", VA = "0x109104D0", Slot = "6")]
		public int CompareTo(ObscuredBool other)
		{
			return 0;
		}

		// Token: 0x0600009F RID: 159 RVA: 0x000026CC File Offset: 0x000008CC
		[Token(Token = "0x600009F")]
		[Address(RVA = "0x9104A0", Offset = "0x90F8A0", VA = "0x109104A0", Slot = "7")]
		public int CompareTo(bool other)
		{
			return 0;
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x000026E4 File Offset: 0x000008E4
		[Token(Token = "0x60000A0")]
		[Address(RVA = "0x910510", Offset = "0x90F910", VA = "0x10910510", Slot = "8")]
		public int CompareTo(object obj)
		{
			return 0;
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60000A1")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		[Obsolete]
		public static void SetNewCryptoKey(byte newKey)
		{
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60000A2")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		[Obsolete]
		public void ApplyNewCryptoKey()
		{
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x000026FC File Offset: 0x000008FC
		[Token(Token = "0x60000A3")]
		[Address(RVA = "0x9105B0", Offset = "0x90F9B0", VA = "0x109105B0")]
		[Obsolete]
		public static int Encrypt(bool value)
		{
			return 0;
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x00002714 File Offset: 0x00000914
		[Token(Token = "0x60000A4")]
		[Address(RVA = "0x910540", Offset = "0x90F940", VA = "0x10910540")]
		[Obsolete]
		public static bool Decrypt(int value)
		{
			return default(bool);
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x0000272C File Offset: 0x0000092C
		[Token(Token = "0x60000A5")]
		[Address(RVA = "0x910750", Offset = "0x90FB50", VA = "0x10910750")]
		[Obsolete]
		public static ObscuredBool FromEncrypted(int encrypted)
		{
			return default(ObscuredBool);
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x00002744 File Offset: 0x00000944
		[Token(Token = "0x60000A6")]
		[Address(RVA = "0x910810", Offset = "0x90FC10", VA = "0x10910810")]
		[Obsolete]
		public int GetEncrypted()
		{
			return 0;
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x0000212A File Offset: 0x0000032A
		[Token(Token = "0x60000A7")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		[Obsolete]
		public void SetEncrypted(int encrypted)
		{
		}

		// Token: 0x04000046 RID: 70
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000031")]
		[SerializeField]
		private byte currentCryptoKey;

		// Token: 0x04000047 RID: 71
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000032")]
		[SerializeField]
		private int hiddenValue;

		// Token: 0x04000048 RID: 72
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000033")]
		[SerializeField]
		private bool inited;

		// Token: 0x04000049 RID: 73
		[FieldOffset(Offset = "0x9")]
		[Token(Token = "0x4000034")]
		[SerializeField]
		private bool fakeValue;

		// Token: 0x0400004A RID: 74
		[FieldOffset(Offset = "0xA")]
		[Token(Token = "0x4000035")]
		[SerializeField]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x41D00", Offset = "0x41100")]
		private bool fakeValueActive;
	}
}
