using System;
using System.Collections;
using Cpp2IlInjected;

namespace Mono.Security
{
	// Token: 0x0200002E RID: 46
	[Token(Token = "0x200002E")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	internal class ASN1
	{
		// Token: 0x060000D3 RID: 211 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000D3")]
		[Address(RVA = "0x898120", Offset = "0x897520", VA = "0x10898120")]
		public ASN1(byte tag)
		{
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000D4")]
		[Address(RVA = "0x73E020", Offset = "0x73D420", VA = "0x1073E020")]
		public ASN1(byte tag, byte[] data)
		{
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000D5")]
		[Address(RVA = "0x897FE0", Offset = "0x8973E0", VA = "0x10897FE0")]
		public ASN1(byte[] data)
		{
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x060000D6 RID: 214 RVA: 0x00002868 File Offset: 0x00000A68
		[Token(Token = "0x17000013")]
		public int Count
		{
			[Token(Token = "0x60000D6")]
			[Address(RVA = "0x898150", Offset = "0x897550", VA = "0x10898150")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x060000D7 RID: 215 RVA: 0x00002880 File Offset: 0x00000A80
		[Token(Token = "0x17000014")]
		public byte Tag
		{
			[Token(Token = "0x60000D7")]
			[Address(RVA = "0x1F1ED0", Offset = "0x1F12D0", VA = "0x101F1ED0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x060000D8 RID: 216 RVA: 0x00002898 File Offset: 0x00000A98
		[Token(Token = "0x17000015")]
		public int Length
		{
			[Token(Token = "0x60000D8")]
			[Address(RVA = "0x8982C0", Offset = "0x8976C0", VA = "0x108982C0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x060000D9 RID: 217 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x060000DA RID: 218 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000016")]
		public byte[] Value
		{
			[Token(Token = "0x60000D9")]
			[Address(RVA = "0x8982E0", Offset = "0x8976E0", VA = "0x108982E0")]
			get
			{
				return null;
			}
			[Token(Token = "0x60000DA")]
			[Address(RVA = "0x898370", Offset = "0x897770", VA = "0x10898370")]
			set
			{
			}
		}

		// Token: 0x060000DB RID: 219 RVA: 0x000028B0 File Offset: 0x00000AB0
		[Token(Token = "0x60000DB")]
		[Address(RVA = "0x8973B0", Offset = "0x8967B0", VA = "0x108973B0")]
		private bool CompareArray(byte[] array1, byte[] array2)
		{
			return default(bool);
		}

		// Token: 0x060000DC RID: 220 RVA: 0x000028C8 File Offset: 0x00000AC8
		[Token(Token = "0x60000DC")]
		[Address(RVA = "0x897430", Offset = "0x896830", VA = "0x10897430")]
		public bool CompareValue(byte[] value)
		{
			return default(bool);
		}

		// Token: 0x060000DD RID: 221 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60000DD")]
		[Address(RVA = "0x897330", Offset = "0x896730", VA = "0x10897330")]
		public ASN1 Add(ASN1 asn1)
		{
			return null;
		}

		// Token: 0x060000DE RID: 222 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60000DE")]
		[Address(RVA = "0x897840", Offset = "0x896C40", VA = "0x10897840", Slot = "4")]
		public virtual byte[] GetBytes()
		{
			return null;
		}

		// Token: 0x060000DF RID: 223 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000DF")]
		[Address(RVA = "0x8975A0", Offset = "0x8969A0", VA = "0x108975A0")]
		protected void Decode(byte[] asn1, ref int anPos, int anLength)
		{
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000E0")]
		[Address(RVA = "0x8974B0", Offset = "0x8968B0", VA = "0x108974B0")]
		protected void DecodeTLV(byte[] asn1, ref int pos, out byte tag, out int length, out byte[] content)
		{
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x060000E1 RID: 225 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000017")]
		public ASN1 Item
		{
			[Token(Token = "0x60000E1")]
			[Address(RVA = "0x898180", Offset = "0x897580", VA = "0x10898180")]
			get
			{
				return null;
			}
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60000E2")]
		[Address(RVA = "0x897710", Offset = "0x896B10", VA = "0x10897710")]
		public ASN1 Element(int index, byte anTag)
		{
			return null;
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60000E3")]
		[Address(RVA = "0x897E20", Offset = "0x897220", VA = "0x10897E20", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x040000BA RID: 186
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000BA")]
		private byte m_nTag;

		// Token: 0x040000BB RID: 187
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40000BB")]
		private byte[] m_aValue;

		// Token: 0x040000BC RID: 188
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000BC")]
		private ArrayList elist;
	}
}
