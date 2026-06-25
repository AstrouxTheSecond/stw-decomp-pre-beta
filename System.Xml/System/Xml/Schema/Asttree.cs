using System;
using System.Collections;
using Cpp2IlInjected;
using MS.Internal.Xml.XPath;

namespace System.Xml.Schema
{
	// Token: 0x02000163 RID: 355
	[Token(Token = "0x2000163")]
	internal class Asttree
	{
		// Token: 0x170003FF RID: 1023
		// (get) Token: 0x06000EFE RID: 3838 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170003FF")]
		internal ArrayList SubtreeArray
		{
			[Token(Token = "0x6000EFE")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000EFF RID: 3839 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000EFF")]
		[Address(RVA = "0x3BAE80", Offset = "0x3BA280", VA = "0x103BAE80")]
		public Asttree(string xPath, bool isField, XmlNamespaceManager nsmgr)
		{
		}

		// Token: 0x06000F00 RID: 3840 RVA: 0x000072F0 File Offset: 0x000054F0
		[Token(Token = "0x6000F00")]
		[Address(RVA = "0x3BAD60", Offset = "0x3BA160", VA = "0x103BAD60")]
		private static bool IsNameTest(Axis ast)
		{
			return default(bool);
		}

		// Token: 0x06000F01 RID: 3841 RVA: 0x00007308 File Offset: 0x00005508
		[Token(Token = "0x6000F01")]
		[Address(RVA = "0x3BAD00", Offset = "0x3BA100", VA = "0x103BAD00")]
		internal static bool IsAttribute(Axis ast)
		{
			return default(bool);
		}

		// Token: 0x06000F02 RID: 3842 RVA: 0x00007320 File Offset: 0x00005520
		[Token(Token = "0x6000F02")]
		[Address(RVA = "0x3BAD30", Offset = "0x3BA130", VA = "0x103BAD30")]
		private static bool IsDescendantOrSelf(Axis ast)
		{
			return default(bool);
		}

		// Token: 0x06000F03 RID: 3843 RVA: 0x00007338 File Offset: 0x00005538
		[Token(Token = "0x6000F03")]
		[Address(RVA = "0x3BAD90", Offset = "0x3BA190", VA = "0x103BAD90")]
		internal static bool IsSelf(Axis ast)
		{
			return default(bool);
		}

		// Token: 0x06000F04 RID: 3844 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000F04")]
		[Address(RVA = "0x3BA620", Offset = "0x3B9A20", VA = "0x103BA620")]
		public void CompileXPath(string xPath, bool isField, XmlNamespaceManager nsmgr)
		{
		}

		// Token: 0x06000F05 RID: 3845 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000F05")]
		[Address(RVA = "0x3BADC0", Offset = "0x3BA1C0", VA = "0x103BADC0")]
		private void SetURN(Axis axis, XmlNamespaceManager nsmgr)
		{
		}

		// Token: 0x040007B6 RID: 1974
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40007B6")]
		private ArrayList fAxisArray;

		// Token: 0x040007B7 RID: 1975
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40007B7")]
		private string xpathexpr;

		// Token: 0x040007B8 RID: 1976
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40007B8")]
		private bool isField;

		// Token: 0x040007B9 RID: 1977
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40007B9")]
		private XmlNamespaceManager nsmgr;
	}
}
