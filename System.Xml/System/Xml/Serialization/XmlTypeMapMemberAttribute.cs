using System;
using System.Xml.Schema;
using Cpp2IlInjected;

namespace System.Xml.Serialization
{
	// Token: 0x02000150 RID: 336
	[Token(Token = "0x2000150")]
	internal class XmlTypeMapMemberAttribute : XmlTypeMapMember
	{
		// Token: 0x06000E82 RID: 3714 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000E82")]
		[Address(RVA = "0x3928D0", Offset = "0x391CD0", VA = "0x103928D0")]
		public XmlTypeMapMemberAttribute()
		{
		}

		// Token: 0x170003C9 RID: 969
		// (get) Token: 0x06000E83 RID: 3715 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000E84 RID: 3716 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170003C9")]
		public string AttributeName
		{
			[Token(Token = "0x6000E83")]
			[Address(RVA = "0x1EC130", Offset = "0x1EB530", VA = "0x101EC130")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000E84")]
			[Address(RVA = "0x2799B0", Offset = "0x278DB0", VA = "0x102799B0")]
			set
			{
			}
		}

		// Token: 0x170003CA RID: 970
		// (get) Token: 0x06000E85 RID: 3717 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000E86 RID: 3718 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170003CA")]
		public string Namespace
		{
			[Token(Token = "0x6000E85")]
			[Address(RVA = "0x1CE980", Offset = "0x1CDD80", VA = "0x101CE980")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000E86")]
			[Address(RVA = "0x1AC4C0", Offset = "0x1AB8C0", VA = "0x101AC4C0")]
			set
			{
			}
		}

		// Token: 0x170003CB RID: 971
		// (set) Token: 0x06000E87 RID: 3719 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170003CB")]
		public XmlSchemaForm Form
		{
			[Token(Token = "0x6000E87")]
			[Address(RVA = "0x279A50", Offset = "0x278E50", VA = "0x10279A50")]
			set
			{
			}
		}

		// Token: 0x170003CC RID: 972
		// (get) Token: 0x06000E88 RID: 3720 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000E89 RID: 3721 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170003CC")]
		public XmlTypeMapping MappedType
		{
			[Token(Token = "0x6000E88")]
			[Address(RVA = "0x1F1F00", Offset = "0x1F1300", VA = "0x101F1F00")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000E89")]
			[Address(RVA = "0x1CE990", Offset = "0x1CDD90", VA = "0x101CE990")]
			set
			{
			}
		}

		// Token: 0x04000775 RID: 1909
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000775")]
		private string _attributeName;

		// Token: 0x04000776 RID: 1910
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000776")]
		private string _namespace;

		// Token: 0x04000777 RID: 1911
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000777")]
		private XmlSchemaForm _form;

		// Token: 0x04000778 RID: 1912
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000778")]
		private XmlTypeMapping _mappedType;
	}
}
