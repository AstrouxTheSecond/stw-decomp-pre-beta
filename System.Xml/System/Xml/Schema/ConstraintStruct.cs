using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x0200016B RID: 363
	[Token(Token = "0x200016B")]
	internal sealed class ConstraintStruct
	{
		// Token: 0x17000417 RID: 1047
		// (get) Token: 0x06000F5A RID: 3930 RVA: 0x00007518 File Offset: 0x00005718
		[Token(Token = "0x17000417")]
		internal int TableDim
		{
			[Token(Token = "0x6000F5A")]
			[Address(RVA = "0x1A9B00", Offset = "0x1A8F00", VA = "0x101A9B00")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000F5B RID: 3931 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000F5B")]
		[Address(RVA = "0x815710", Offset = "0x814B10", VA = "0x10815710")]
		internal ConstraintStruct(CompiledIdentityConstraint constraint)
		{
		}

		// Token: 0x040007DF RID: 2015
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40007DF")]
		internal CompiledIdentityConstraint constraint;

		// Token: 0x040007E0 RID: 2016
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40007E0")]
		internal SelectorActiveAxis axisSelector;

		// Token: 0x040007E1 RID: 2017
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40007E1")]
		internal ArrayList axisFields;

		// Token: 0x040007E2 RID: 2018
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40007E2")]
		internal Hashtable qualifiedTable;

		// Token: 0x040007E3 RID: 2019
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40007E3")]
		internal Hashtable keyrefTable;

		// Token: 0x040007E4 RID: 2020
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40007E4")]
		private int tableDim;
	}
}
