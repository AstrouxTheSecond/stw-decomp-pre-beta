using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x02000162 RID: 354
	[Token(Token = "0x2000162")]
	internal class ForwardAxis
	{
		// Token: 0x170003FA RID: 1018
		// (get) Token: 0x06000EF8 RID: 3832 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170003FA")]
		internal DoubleLinkAxis RootNode
		{
			[Token(Token = "0x6000EF8")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return null;
			}
		}

		// Token: 0x170003FB RID: 1019
		// (get) Token: 0x06000EF9 RID: 3833 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170003FB")]
		internal DoubleLinkAxis TopNode
		{
			[Token(Token = "0x6000EF9")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		// Token: 0x170003FC RID: 1020
		// (get) Token: 0x06000EFA RID: 3834 RVA: 0x000072A8 File Offset: 0x000054A8
		[Token(Token = "0x170003FC")]
		internal bool IsAttribute
		{
			[Token(Token = "0x6000EFA")]
			[Address(RVA = "0x1C96A0", Offset = "0x1C8AA0", VA = "0x101C96A0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170003FD RID: 1021
		// (get) Token: 0x06000EFB RID: 3835 RVA: 0x000072C0 File Offset: 0x000054C0
		[Token(Token = "0x170003FD")]
		internal bool IsDss
		{
			[Token(Token = "0x6000EFB")]
			[Address(RVA = "0x1C96B0", Offset = "0x1C8AB0", VA = "0x101C96B0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170003FE RID: 1022
		// (get) Token: 0x06000EFC RID: 3836 RVA: 0x000072D8 File Offset: 0x000054D8
		[Token(Token = "0x170003FE")]
		internal bool IsSelfAxis
		{
			[Token(Token = "0x6000EFC")]
			[Address(RVA = "0x1C96C0", Offset = "0x1C8AC0", VA = "0x101C96C0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000EFD RID: 3837 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000EFD")]
		[Address(RVA = "0x1C95E0", Offset = "0x1C89E0", VA = "0x101C95E0")]
		public ForwardAxis(DoubleLinkAxis axis, bool isdesorself)
		{
		}

		// Token: 0x040007B1 RID: 1969
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40007B1")]
		private DoubleLinkAxis topNode;

		// Token: 0x040007B2 RID: 1970
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40007B2")]
		private DoubleLinkAxis rootNode;

		// Token: 0x040007B3 RID: 1971
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40007B3")]
		private bool isAttribute;

		// Token: 0x040007B4 RID: 1972
		[FieldOffset(Offset = "0x11")]
		[Token(Token = "0x40007B4")]
		private bool isDss;

		// Token: 0x040007B5 RID: 1973
		[FieldOffset(Offset = "0x12")]
		[Token(Token = "0x40007B5")]
		private bool isSelfAxis;
	}
}
