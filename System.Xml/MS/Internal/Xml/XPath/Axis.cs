using System;
using System.Xml.XPath;
using Cpp2IlInjected;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x02000007 RID: 7
	[Token(Token = "0x2000007")]
	internal class Axis : AstNode
	{
		// Token: 0x06000008 RID: 8 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000008")]
		[Address(RVA = "0x645C40", Offset = "0x645040", VA = "0x10645C40")]
		public Axis(Axis.AxisType axisType, AstNode input, string prefix, string name, XPathNodeType nodetype)
		{
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000009")]
		[Address(RVA = "0x645CA0", Offset = "0x6450A0", VA = "0x10645CA0")]
		public Axis(Axis.AxisType axisType, AstNode input)
		{
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600000A RID: 10 RVA: 0x00002058 File Offset: 0x00000258
		[Token(Token = "0x17000003")]
		public override AstNode.AstType Type
		{
			[Token(Token = "0x600000A")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "4")]
			get
			{
				return AstNode.AstType.Axis;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600000B RID: 11 RVA: 0x00002070 File Offset: 0x00000270
		[Token(Token = "0x17000004")]
		public override XPathResultType ReturnType
		{
			[Token(Token = "0x600000B")]
			[Address(RVA = "0x212720", Offset = "0x211B20", VA = "0x10212720", Slot = "5")]
			get
			{
				return XPathResultType.Number;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600000C RID: 12 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600000D RID: 13 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000005")]
		public AstNode Input
		{
			[Token(Token = "0x600000C")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return null;
			}
			[Token(Token = "0x600000D")]
			[Address(RVA = "0x1AC430", Offset = "0x1AB830", VA = "0x101AC430")]
			set
			{
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600000E RID: 14 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000006")]
		public string Prefix
		{
			[Token(Token = "0x600000E")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600000F RID: 15 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000007")]
		public string Name
		{
			[Token(Token = "0x600000F")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000010 RID: 16 RVA: 0x00002088 File Offset: 0x00000288
		[Token(Token = "0x17000008")]
		public XPathNodeType NodeType
		{
			[Token(Token = "0x6000010")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
			get
			{
				return XPathNodeType.Root;
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000011 RID: 17 RVA: 0x000020A0 File Offset: 0x000002A0
		[Token(Token = "0x17000009")]
		public Axis.AxisType TypeOfAxis
		{
			[Token(Token = "0x6000011")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return Axis.AxisType.Ancestor;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000012 RID: 18 RVA: 0x000020B8 File Offset: 0x000002B8
		[Token(Token = "0x1700000A")]
		public bool AbbrAxis
		{
			[Token(Token = "0x6000012")]
			[Address(RVA = "0x3922C0", Offset = "0x3916C0", VA = "0x103922C0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000013 RID: 19 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000014 RID: 20 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700000B")]
		public string Urn
		{
			[Token(Token = "0x6000013")]
			[Address(RVA = "0x1A9270", Offset = "0x1A8670", VA = "0x101A9270")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000014")]
			[Address(RVA = "0x1AC420", Offset = "0x1AB820", VA = "0x101AC420")]
			set
			{
			}
		}

		// Token: 0x0400000B RID: 11
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400000B")]
		private Axis.AxisType axisType;

		// Token: 0x0400000C RID: 12
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400000C")]
		private AstNode input;

		// Token: 0x0400000D RID: 13
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400000D")]
		private string prefix;

		// Token: 0x0400000E RID: 14
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400000E")]
		private string name;

		// Token: 0x0400000F RID: 15
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400000F")]
		private XPathNodeType nodeType;

		// Token: 0x04000010 RID: 16
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000010")]
		protected bool abbrAxis;

		// Token: 0x04000011 RID: 17
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000011")]
		private string urn;

		// Token: 0x02000008 RID: 8
		[Token(Token = "0x2000008")]
		public enum AxisType
		{
			// Token: 0x04000013 RID: 19
			[Token(Token = "0x4000013")]
			Ancestor,
			// Token: 0x04000014 RID: 20
			[Token(Token = "0x4000014")]
			AncestorOrSelf,
			// Token: 0x04000015 RID: 21
			[Token(Token = "0x4000015")]
			Attribute,
			// Token: 0x04000016 RID: 22
			[Token(Token = "0x4000016")]
			Child,
			// Token: 0x04000017 RID: 23
			[Token(Token = "0x4000017")]
			Descendant,
			// Token: 0x04000018 RID: 24
			[Token(Token = "0x4000018")]
			DescendantOrSelf,
			// Token: 0x04000019 RID: 25
			[Token(Token = "0x4000019")]
			Following,
			// Token: 0x0400001A RID: 26
			[Token(Token = "0x400001A")]
			FollowingSibling,
			// Token: 0x0400001B RID: 27
			[Token(Token = "0x400001B")]
			Namespace,
			// Token: 0x0400001C RID: 28
			[Token(Token = "0x400001C")]
			Parent,
			// Token: 0x0400001D RID: 29
			[Token(Token = "0x400001D")]
			Preceding,
			// Token: 0x0400001E RID: 30
			[Token(Token = "0x400001E")]
			PrecedingSibling,
			// Token: 0x0400001F RID: 31
			[Token(Token = "0x400001F")]
			Self,
			// Token: 0x04000020 RID: 32
			[Token(Token = "0x4000020")]
			None
		}
	}
}
