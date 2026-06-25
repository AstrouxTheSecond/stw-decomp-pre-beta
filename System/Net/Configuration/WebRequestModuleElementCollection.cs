using System;
using System.Configuration;
using Cpp2IlInjected;

namespace System.Net.Configuration
{
	/// <summary>Represents a container for Web request module configuration elements. This class cannot be inherited.</summary>
	// Token: 0x0200026D RID: 621
	[Token(Token = "0x200026D")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x17D90", Offset = "0x17190")]
	[ConfigurationCollection(typeof(WebRequestModuleElement))]
	public sealed class WebRequestModuleElementCollection : ConfigurationElementCollection
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Configuration.WebRequestModuleElementCollection" /> class.</summary>
		// Token: 0x06000EE1 RID: 3809 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000EE1")]
		[Address(RVA = "0x856DA0", Offset = "0x8561A0", VA = "0x10856DA0")]
		public WebRequestModuleElementCollection()
		{
		}
	}
}
