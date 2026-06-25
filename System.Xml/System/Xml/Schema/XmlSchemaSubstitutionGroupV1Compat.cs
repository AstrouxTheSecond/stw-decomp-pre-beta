using System;
using System.Xml.Serialization;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x0200025D RID: 605
	[Token(Token = "0x200025D")]
	internal class XmlSchemaSubstitutionGroupV1Compat : XmlSchemaSubstitutionGroup
	{
		// Token: 0x1700069B RID: 1691
		// (get) Token: 0x0600174A RID: 5962 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700069B")]
		[XmlIgnore]
		internal XmlSchemaChoice Choice
		{
			[Token(Token = "0x600174A")]
			[Address(RVA = "0x1F0220", Offset = "0x1EF620", VA = "0x101F0220")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600174B RID: 5963 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600174B")]
		[Address(RVA = "0x27A1D0", Offset = "0x2795D0", VA = "0x1027A1D0")]
		public XmlSchemaSubstitutionGroupV1Compat()
		{
		}

		// Token: 0x04000C97 RID: 3223
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000C97")]
		private XmlSchemaChoice choice;
	}
}
