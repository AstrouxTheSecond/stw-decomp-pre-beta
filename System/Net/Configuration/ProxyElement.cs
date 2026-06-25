using System;
using System.Configuration;
using Cpp2IlInjected;

namespace System.Net.Configuration
{
	/// <summary>Identifies the configuration settings for Web proxy server. This class cannot be inherited.</summary>
	// Token: 0x02000263 RID: 611
	[Token(Token = "0x2000263")]
	public sealed class ProxyElement : ConfigurationElement
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Configuration.ProxyElement" /> class.</summary>
		// Token: 0x06000ECE RID: 3790 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000ECE")]
		[Address(RVA = "0x84D080", Offset = "0x84C480", VA = "0x1084D080")]
		public ProxyElement()
		{
		}

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x06000ECF RID: 3791 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700030A")]
		protected override ConfigurationPropertyCollection Properties
		{
			[Token(Token = "0x6000ECF")]
			[Address(RVA = "0x84D0B0", Offset = "0x84C4B0", VA = "0x1084D0B0", Slot = "4")]
			get
			{
				return null;
			}
		}
	}
}
