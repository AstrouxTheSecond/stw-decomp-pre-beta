using System;
using Cpp2IlInjected;
using MS.Internal.Xml.XPath;

namespace System.Xml.Schema
{
	// Token: 0x02000161 RID: 353
	[Token(Token = "0x2000161")]
	internal class DoubleLinkAxis : Axis
	{
		// Token: 0x170003F9 RID: 1017
		// (get) Token: 0x06000EF4 RID: 3828 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000EF5 RID: 3829 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170003F9")]
		internal Axis Next
		{
			[Token(Token = "0x6000EF4")]
			[Address(RVA = "0x1A90D0", Offset = "0x1A84D0", VA = "0x101A90D0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000EF5")]
			[Address(RVA = "0x1A9160", Offset = "0x1A8560", VA = "0x101A9160")]
			set
			{
			}
		}

		// Token: 0x06000EF6 RID: 3830 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000EF6")]
		[Address(RVA = "0x8269A0", Offset = "0x825DA0", VA = "0x108269A0")]
		internal DoubleLinkAxis(Axis axis, DoubleLinkAxis inputaxis)
		{
		}

		// Token: 0x06000EF7 RID: 3831 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EF7")]
		[Address(RVA = "0x8268E0", Offset = "0x825CE0", VA = "0x108268E0")]
		internal static DoubleLinkAxis ConvertTree(Axis axis)
		{
			return null;
		}

		// Token: 0x040007B0 RID: 1968
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40007B0")]
		internal Axis next;
	}
}
