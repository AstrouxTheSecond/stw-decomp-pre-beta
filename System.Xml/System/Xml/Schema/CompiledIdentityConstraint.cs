using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x02000169 RID: 361
	[Token(Token = "0x2000169")]
	internal class CompiledIdentityConstraint
	{
		// Token: 0x17000414 RID: 1044
		// (get) Token: 0x06000F54 RID: 3924 RVA: 0x00007500 File Offset: 0x00005700
		[Token(Token = "0x17000414")]
		public CompiledIdentityConstraint.ConstraintRole Role
		{
			[Token(Token = "0x6000F54")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return CompiledIdentityConstraint.ConstraintRole.Unique;
			}
		}

		// Token: 0x17000415 RID: 1045
		// (get) Token: 0x06000F55 RID: 3925 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000415")]
		public Asttree Selector
		{
			[Token(Token = "0x6000F55")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000416 RID: 1046
		// (get) Token: 0x06000F56 RID: 3926 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000416")]
		public Asttree[] Fields
		{
			[Token(Token = "0x6000F56")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000F57 RID: 3927 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000F57")]
		[Address(RVA = "0x3BEF20", Offset = "0x3BE320", VA = "0x103BEF20")]
		private CompiledIdentityConstraint()
		{
		}

		// Token: 0x06000F58 RID: 3928 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000F58")]
		[Address(RVA = "0x3BEF90", Offset = "0x3BE390", VA = "0x103BEF90")]
		public CompiledIdentityConstraint(XmlSchemaIdentityConstraint constraint, XmlNamespaceManager nsmgr)
		{
		}

		// Token: 0x06000F59 RID: 3929 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000F59")]
		[Address(RVA = "0x3BEE80", Offset = "0x3BE280", VA = "0x103BEE80")]
		static CompiledIdentityConstraint()
		{
		}

		// Token: 0x040007D5 RID: 2005
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40007D5")]
		internal XmlQualifiedName name;

		// Token: 0x040007D6 RID: 2006
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40007D6")]
		private CompiledIdentityConstraint.ConstraintRole role;

		// Token: 0x040007D7 RID: 2007
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40007D7")]
		private Asttree selector;

		// Token: 0x040007D8 RID: 2008
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40007D8")]
		private Asttree[] fields;

		// Token: 0x040007D9 RID: 2009
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40007D9")]
		internal XmlQualifiedName refer;

		// Token: 0x040007DA RID: 2010
		[Token(Token = "0x40007DA")]
		public static readonly CompiledIdentityConstraint Empty;

		// Token: 0x0200016A RID: 362
		[Token(Token = "0x200016A")]
		public enum ConstraintRole
		{
			// Token: 0x040007DC RID: 2012
			[Token(Token = "0x40007DC")]
			Unique,
			// Token: 0x040007DD RID: 2013
			[Token(Token = "0x40007DD")]
			Key,
			// Token: 0x040007DE RID: 2014
			[Token(Token = "0x40007DE")]
			Keyref
		}
	}
}
