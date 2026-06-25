using System;
using Cpp2IlInjected;

namespace System.Xml.Linq
{
	// Token: 0x02000012 RID: 18
	[Token(Token = "0x2000012")]
	internal struct NamespaceResolver
	{
		// Token: 0x06000069 RID: 105 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000069")]
		[Address(RVA = "0x1047FE0", Offset = "0x10473E0", VA = "0x11047FE0")]
		public void PushScope()
		{
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600006A")]
		[Address(RVA = "0x1047F80", Offset = "0x1047380", VA = "0x11047F80")]
		public void PopScope()
		{
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600006B")]
		[Address(RVA = "0x1047E40", Offset = "0x1047240", VA = "0x11047E40")]
		public void Add(string prefix, XNamespace ns)
		{
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600006C")]
		[Address(RVA = "0x1047DB0", Offset = "0x10471B0", VA = "0x11047DB0")]
		public void AddFirst(string prefix, XNamespace ns)
		{
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600006D")]
		[Address(RVA = "0x1047EC0", Offset = "0x10472C0", VA = "0x11047EC0")]
		public string GetPrefixOfNamespace(XNamespace ns, bool allowDefaultNamespace)
		{
			return null;
		}

		// Token: 0x0400002B RID: 43
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400002B")]
		private int scope;

		// Token: 0x0400002C RID: 44
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x400002C")]
		private NamespaceResolver.NamespaceDeclaration declaration;

		// Token: 0x0400002D RID: 45
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400002D")]
		private NamespaceResolver.NamespaceDeclaration rover;

		// Token: 0x02000013 RID: 19
		[Token(Token = "0x2000013")]
		private class NamespaceDeclaration
		{
			// Token: 0x0600006E RID: 110 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600006E")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public NamespaceDeclaration()
			{
			}

			// Token: 0x0400002E RID: 46
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400002E")]
			public string prefix;

			// Token: 0x0400002F RID: 47
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x400002F")]
			public XNamespace ns;

			// Token: 0x04000030 RID: 48
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000030")]
			public int scope;

			// Token: 0x04000031 RID: 49
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x4000031")]
			public NamespaceResolver.NamespaceDeclaration prev;
		}
	}
}
