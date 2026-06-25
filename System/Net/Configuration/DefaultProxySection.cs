using System;
using System.Configuration;
using Cpp2IlInjected;

namespace System.Net.Configuration
{
	/// <summary>Represents the configuration section for Web proxy server usage. This class cannot be inherited.</summary>
	// Token: 0x02000262 RID: 610
	[Token(Token = "0x2000262")]
	public sealed class DefaultProxySection : ConfigurationSection
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Configuration.DefaultProxySection" /> class.</summary>
		// Token: 0x06000ECB RID: 3787 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000ECB")]
		[Address(RVA = "0x8461D0", Offset = "0x8455D0", VA = "0x108461D0")]
		public DefaultProxySection()
		{
		}

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x06000ECC RID: 3788 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000309")]
		protected override ConfigurationPropertyCollection Properties
		{
			[Token(Token = "0x6000ECC")]
			[Address(RVA = "0x846200", Offset = "0x845600", VA = "0x10846200", Slot = "4")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000ECD RID: 3789 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000ECD")]
		[Address(RVA = "0x8461A0", Offset = "0x8455A0", VA = "0x108461A0", Slot = "6")]
		protected override void Reset(ConfigurationElement parentElement)
		{
		}
	}
}
