using System;
using System.Configuration;
using Cpp2IlInjected;

namespace System.Net.Configuration
{
	/// <summary>Represents a container for connection management configuration elements. This class cannot be inherited.</summary>
	// Token: 0x02000260 RID: 608
	[Token(Token = "0x2000260")]
	[ConfigurationCollection(typeof(ConnectionManagementElement))]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x17C70", Offset = "0x17070")]
	public sealed class ConnectionManagementElementCollection : ConfigurationElementCollection
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Configuration.ConnectionManagementElementCollection" /> class.</summary>
		// Token: 0x06000EC8 RID: 3784 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000EC8")]
		[Address(RVA = "0x843770", Offset = "0x842B70", VA = "0x10843770")]
		public ConnectionManagementElementCollection()
		{
		}
	}
}
