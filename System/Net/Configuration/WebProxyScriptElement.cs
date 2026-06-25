using System;
using System.Configuration;
using Cpp2IlInjected;

namespace System.Net.Configuration
{
	/// <summary>Represents information used to configure Web proxy scripts. This class cannot be inherited.</summary>
	// Token: 0x0200026B RID: 619
	[Token(Token = "0x200026B")]
	public sealed class WebProxyScriptElement : ConfigurationElement
	{
		/// <summary>Initializes an instance of the <see cref="T:System.Net.Configuration.WebProxyScriptElement" /> class.</summary>
		// Token: 0x06000EDD RID: 3805 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000EDD")]
		[Address(RVA = "0x856D40", Offset = "0x856140", VA = "0x10856D40")]
		public WebProxyScriptElement()
		{
		}

		// Token: 0x17000311 RID: 785
		// (get) Token: 0x06000EDE RID: 3806 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000311")]
		protected override ConfigurationPropertyCollection Properties
		{
			[Token(Token = "0x6000EDE")]
			[Address(RVA = "0x856D70", Offset = "0x856170", VA = "0x10856D70", Slot = "4")]
			get
			{
				return null;
			}
		}
	}
}
