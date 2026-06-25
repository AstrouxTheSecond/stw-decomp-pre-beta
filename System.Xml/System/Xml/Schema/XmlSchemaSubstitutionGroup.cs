using System;
using System.Collections;
using System.Xml.Serialization;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x0200025C RID: 604
	[Token(Token = "0x200025C")]
	internal class XmlSchemaSubstitutionGroup : XmlSchemaObject
	{
		// Token: 0x17000699 RID: 1689
		// (get) Token: 0x06001746 RID: 5958 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000699")]
		[XmlIgnore]
		internal ArrayList Members
		{
			[Token(Token = "0x6001746")]
			[Address(RVA = "0x1A9270", Offset = "0x1A8670", VA = "0x101A9270")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700069A RID: 1690
		// (get) Token: 0x06001747 RID: 5959 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06001748 RID: 5960 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700069A")]
		[XmlIgnore]
		internal XmlQualifiedName Examplar
		{
			[Token(Token = "0x6001747")]
			[Address(RVA = "0x1A90D0", Offset = "0x1A84D0", VA = "0x101A90D0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001748")]
			[Address(RVA = "0x1A9160", Offset = "0x1A8560", VA = "0x101A9160")]
			set
			{
			}
		}

		// Token: 0x06001749 RID: 5961 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001749")]
		[Address(RVA = "0x27A290", Offset = "0x279690", VA = "0x1027A290")]
		public XmlSchemaSubstitutionGroup()
		{
		}

		// Token: 0x04000C95 RID: 3221
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000C95")]
		private ArrayList membersList;

		// Token: 0x04000C96 RID: 3222
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000C96")]
		private XmlQualifiedName examplar;
	}
}
