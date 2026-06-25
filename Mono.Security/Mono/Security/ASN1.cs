using System;
using System.Collections;
using Cpp2IlInjected;

namespace Mono.Security
{
	// Token: 0x02000003 RID: 3
	[Token(Token = "0x2000003")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	public class ASN1
	{
		// Token: 0x06000002 RID: 2 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000002")]
		[Address(RVA = "0x898120", Offset = "0x897520", VA = "0x10898120")]
		public ASN1(byte tag)
		{
		}

		// Token: 0x06000003 RID: 3 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000003")]
		[Address(RVA = "0x73E020", Offset = "0x73D420", VA = "0x1073E020")]
		public ASN1(byte tag, byte[] data)
		{
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000004")]
		[Address(RVA = "0xBF8B50", Offset = "0xBF7F50", VA = "0x10BF8B50")]
		public ASN1(byte[] data)
		{
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000005 RID: 5 RVA: 0x00002058 File Offset: 0x00000258
		[Token(Token = "0x17000001")]
		public int Count
		{
			[Token(Token = "0x6000005")]
			[Address(RVA = "0x898150", Offset = "0x897550", VA = "0x10898150")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000006 RID: 6 RVA: 0x00002070 File Offset: 0x00000270
		[Token(Token = "0x17000002")]
		public byte Tag
		{
			[Token(Token = "0x6000006")]
			[Address(RVA = "0x1F1ED0", Offset = "0x1F12D0", VA = "0x101F1ED0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000007 RID: 7 RVA: 0x00002088 File Offset: 0x00000288
		[Token(Token = "0x17000003")]
		public int Length
		{
			[Token(Token = "0x6000007")]
			[Address(RVA = "0x8982C0", Offset = "0x8976C0", VA = "0x108982C0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000008 RID: 8 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000009 RID: 9 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000004")]
		public byte[] Value
		{
			[Token(Token = "0x6000008")]
			[Address(RVA = "0xBF8DD0", Offset = "0xBF81D0", VA = "0x10BF8DD0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000009")]
			[Address(RVA = "0xBF8E60", Offset = "0xBF8260", VA = "0x10BF8E60")]
			set
			{
			}
		}

		// Token: 0x0600000A RID: 10 RVA: 0x000020A0 File Offset: 0x000002A0
		[Token(Token = "0x600000A")]
		[Address(RVA = "0x8973B0", Offset = "0x8967B0", VA = "0x108973B0")]
		private bool CompareArray(byte[] array1, byte[] array2)
		{
			return default(bool);
		}

		// Token: 0x0600000B RID: 11 RVA: 0x000020B8 File Offset: 0x000002B8
		[Token(Token = "0x600000B")]
		[Address(RVA = "0x897430", Offset = "0x896830", VA = "0x10897430")]
		public bool CompareValue(byte[] value)
		{
			return default(bool);
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600000C")]
		[Address(RVA = "0xBF7FA0", Offset = "0xBF73A0", VA = "0x10BF7FA0")]
		public ASN1 Add(ASN1 asn1)
		{
			return null;
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600000D")]
		[Address(RVA = "0xBF83B0", Offset = "0xBF77B0", VA = "0x10BF83B0", Slot = "4")]
		public virtual byte[] GetBytes()
		{
			return null;
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600000E")]
		[Address(RVA = "0xBF8110", Offset = "0xBF7510", VA = "0x10BF8110")]
		protected void Decode(byte[] asn1, ref int anPos, int anLength)
		{
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600000F")]
		[Address(RVA = "0xBF8020", Offset = "0xBF7420", VA = "0x10BF8020")]
		protected void DecodeTLV(byte[] asn1, ref int pos, out byte tag, out int length, out byte[] content)
		{
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000010 RID: 16 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000005")]
		public ASN1 Item
		{
			[Token(Token = "0x6000010")]
			[Address(RVA = "0xBF8C90", Offset = "0xBF8090", VA = "0x10BF8C90")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000011")]
		[Address(RVA = "0xBF8280", Offset = "0xBF7680", VA = "0x10BF8280")]
		public ASN1 Element(int index, byte anTag)
		{
			return null;
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000012")]
		[Address(RVA = "0xBF8990", Offset = "0xBF7D90", VA = "0x10BF8990", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x04000001 RID: 1
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000001")]
		private byte m_nTag;

		// Token: 0x04000002 RID: 2
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000002")]
		private byte[] m_aValue;

		// Token: 0x04000003 RID: 3
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000003")]
		private ArrayList elist;
	}
}
