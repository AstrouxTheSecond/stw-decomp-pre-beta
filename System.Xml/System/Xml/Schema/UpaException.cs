using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x02000172 RID: 370
	[Token(Token = "0x2000172")]
	internal class UpaException : Exception
	{
		// Token: 0x06000F7E RID: 3966 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000F7E")]
		[Address(RVA = "0x3A75F0", Offset = "0x3A69F0", VA = "0x103A75F0")]
		public UpaException(object particle1, object particle2)
		{
		}

		// Token: 0x17000425 RID: 1061
		// (get) Token: 0x06000F7F RID: 3967 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000425")]
		public object Particle1
		{
			[Token(Token = "0x6000F7F")]
			[Address(RVA = "0x1DD2D0", Offset = "0x1DC6D0", VA = "0x101DD2D0")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000426 RID: 1062
		// (get) Token: 0x06000F80 RID: 3968 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000426")]
		public object Particle2
		{
			[Token(Token = "0x6000F80")]
			[Address(RVA = "0x1DD2E0", Offset = "0x1DC6E0", VA = "0x101DD2E0")]
			get
			{
				return null;
			}
		}

		// Token: 0x040007FB RID: 2043
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x40007FB")]
		private object particle1;

		// Token: 0x040007FC RID: 2044
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x40007FC")]
		private object particle2;
	}
}
