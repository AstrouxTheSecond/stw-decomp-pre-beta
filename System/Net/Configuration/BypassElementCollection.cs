using System;
using System.Configuration;
using Cpp2IlInjected;

namespace System.Net.Configuration
{
	/// <summary>Represents a container for the addresses of resources that bypass the proxy server. This class cannot be inherited.</summary>
	// Token: 0x0200025E RID: 606
	[Token(Token = "0x200025E")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x17AE0", Offset = "0x16EE0")]
	[ConfigurationCollection(typeof(BypassElement))]
	public sealed class BypassElementCollection : ConfigurationElementCollection
	{
		/// <summary>Initializes an empty instance of the <see cref="T:System.Net.Configuration.BypassElementCollection" /> class.</summary>
		// Token: 0x06000EC7 RID: 3783 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000EC7")]
		[Address(RVA = "0x842FF0", Offset = "0x8423F0", VA = "0x10842FF0")]
		public BypassElementCollection()
		{
		}
	}
}
