using System;
using Cpp2IlInjected;

namespace System.Net.NetworkInformation
{
	// Token: 0x02000211 RID: 529
	[Token(Token = "0x2000211")]
	internal abstract class CommonUnixIPGlobalProperties : IPGlobalProperties
	{
		// Token: 0x06000CC6 RID: 3270
		[Token(Token = "0x6000CC6")]
		[Address(RVA = "0x73C830", Offset = "0x73BC30", VA = "0x1073C830")]
		private static extern int getdomainname(byte[] name, int len);

		// Token: 0x17000286 RID: 646
		// (get) Token: 0x06000CC7 RID: 3271 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000286")]
		public override string DomainName
		{
			[Token(Token = "0x6000CC7")]
			[Address(RVA = "0x73C680", Offset = "0x73BA80", VA = "0x1073C680", Slot = "4")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000CC8 RID: 3272 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000CC8")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		protected CommonUnixIPGlobalProperties()
		{
		}
	}
}
