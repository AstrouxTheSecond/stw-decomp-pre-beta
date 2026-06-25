using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x0200016F RID: 367
	[Token(Token = "0x200016F")]
	internal class TypedObject
	{
		// Token: 0x1700041A RID: 1050
		// (get) Token: 0x06000F65 RID: 3941 RVA: 0x00007590 File Offset: 0x00005790
		[Token(Token = "0x1700041A")]
		public int Dim
		{
			[Token(Token = "0x6000F65")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700041B RID: 1051
		// (get) Token: 0x06000F66 RID: 3942 RVA: 0x000075A8 File Offset: 0x000057A8
		[Token(Token = "0x1700041B")]
		public bool IsList
		{
			[Token(Token = "0x6000F66")]
			[Address(RVA = "0x3922C0", Offset = "0x3916C0", VA = "0x103922C0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700041C RID: 1052
		// (get) Token: 0x06000F67 RID: 3943 RVA: 0x000075C0 File Offset: 0x000057C0
		[Token(Token = "0x1700041C")]
		public bool IsDecimal
		{
			[Token(Token = "0x6000F67")]
			[Address(RVA = "0x3A7520", Offset = "0x3A6920", VA = "0x103A7520")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700041D RID: 1053
		// (get) Token: 0x06000F68 RID: 3944 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700041D")]
		public decimal[] Dvalue
		{
			[Token(Token = "0x6000F68")]
			[Address(RVA = "0x3A7500", Offset = "0x3A6900", VA = "0x103A7500")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700041E RID: 1054
		// (get) Token: 0x06000F69 RID: 3945 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700041E")]
		public object Value
		{
			[Token(Token = "0x6000F69")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700041F RID: 1055
		// (get) Token: 0x06000F6A RID: 3946 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700041F")]
		public XmlSchemaDatatype Type
		{
			[Token(Token = "0x6000F6A")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000F6B RID: 3947 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000F6B")]
		[Address(RVA = "0x3A7400", Offset = "0x3A6800", VA = "0x103A7400")]
		public TypedObject(object obj, string svalue, XmlSchemaDatatype xsdtype)
		{
		}

		// Token: 0x06000F6C RID: 3948 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F6C")]
		[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x06000F6D RID: 3949 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000F6D")]
		[Address(RVA = "0x3A71C0", Offset = "0x3A65C0", VA = "0x103A71C0")]
		public void SetDecimal()
		{
		}

		// Token: 0x06000F6E RID: 3950 RVA: 0x000075D8 File Offset: 0x000057D8
		[Token(Token = "0x6000F6E")]
		[Address(RVA = "0x3A70C0", Offset = "0x3A64C0", VA = "0x103A70C0")]
		private bool ListDValueEquals(TypedObject other)
		{
			return default(bool);
		}

		// Token: 0x06000F6F RID: 3951 RVA: 0x000075F0 File Offset: 0x000057F0
		[Token(Token = "0x6000F6F")]
		[Address(RVA = "0x3A6D70", Offset = "0x3A6170", VA = "0x103A6D70")]
		public bool Equals(TypedObject other)
		{
			return default(bool);
		}

		// Token: 0x040007EE RID: 2030
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40007EE")]
		private TypedObject.DecimalStruct dstruct;

		// Token: 0x040007EF RID: 2031
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40007EF")]
		private object ovalue;

		// Token: 0x040007F0 RID: 2032
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40007F0")]
		private string svalue;

		// Token: 0x040007F1 RID: 2033
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40007F1")]
		private XmlSchemaDatatype xsdtype;

		// Token: 0x040007F2 RID: 2034
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40007F2")]
		private int dim;

		// Token: 0x040007F3 RID: 2035
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40007F3")]
		private bool isList;

		// Token: 0x02000170 RID: 368
		[Token(Token = "0x2000170")]
		private class DecimalStruct
		{
			// Token: 0x17000420 RID: 1056
			// (get) Token: 0x06000F70 RID: 3952 RVA: 0x00007608 File Offset: 0x00005808
			// (set) Token: 0x06000F71 RID: 3953 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x17000420")]
			public bool IsDecimal
			{
				[Token(Token = "0x6000F70")]
				[Address(RVA = "0x1F1ED0", Offset = "0x1F12D0", VA = "0x101F1ED0")]
				get
				{
					return default(bool);
				}
				[Token(Token = "0x6000F71")]
				[Address(RVA = "0x394360", Offset = "0x393760", VA = "0x10394360")]
				set
				{
				}
			}

			// Token: 0x17000421 RID: 1057
			// (get) Token: 0x06000F72 RID: 3954 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x17000421")]
			public decimal[] Dvalue
			{
				[Token(Token = "0x6000F72")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
				get
				{
					return null;
				}
			}

			// Token: 0x06000F73 RID: 3955 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000F73")]
			[Address(RVA = "0x3942C0", Offset = "0x3936C0", VA = "0x103942C0")]
			public DecimalStruct()
			{
			}

			// Token: 0x06000F74 RID: 3956 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000F74")]
			[Address(RVA = "0x394310", Offset = "0x393710", VA = "0x10394310")]
			public DecimalStruct(int dim)
			{
			}

			// Token: 0x040007F4 RID: 2036
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40007F4")]
			private bool isDecimal;

			// Token: 0x040007F5 RID: 2037
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x40007F5")]
			private decimal[] dvalue;
		}
	}
}
