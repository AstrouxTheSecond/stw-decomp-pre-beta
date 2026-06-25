using System;
using Cpp2IlInjected;

namespace System.Net.NetworkInformation
{
	// Token: 0x02000213 RID: 531
	[Token(Token = "0x2000213")]
	internal sealed class UnixNoLibCIPGlobalProperties : UnixIPGlobalProperties
	{
		// Token: 0x17000287 RID: 647
		// (get) Token: 0x06000CCA RID: 3274 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000287")]
		public override string DomainName
		{
			[Token(Token = "0x6000CCA")]
			[Address(RVA = "0x7522E0", Offset = "0x7516E0", VA = "0x107522E0", Slot = "4")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000CCB RID: 3275 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000CCB")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public UnixNoLibCIPGlobalProperties()
		{
		}
	}
}
