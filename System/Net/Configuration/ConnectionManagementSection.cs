using System;
using System.Configuration;
using Cpp2IlInjected;

namespace System.Net.Configuration
{
	/// <summary>Represents the configuration section for connection management. This class cannot be inherited.</summary>
	// Token: 0x02000261 RID: 609
	[Token(Token = "0x2000261")]
	public sealed class ConnectionManagementSection : ConfigurationSection
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Configuration.ConnectionManagementSection" /> class.</summary>
		// Token: 0x06000EC9 RID: 3785 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000EC9")]
		[Address(RVA = "0x8437A0", Offset = "0x842BA0", VA = "0x108437A0")]
		public ConnectionManagementSection()
		{
		}

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x06000ECA RID: 3786 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000308")]
		protected override ConfigurationPropertyCollection Properties
		{
			[Token(Token = "0x6000ECA")]
			[Address(RVA = "0x8437D0", Offset = "0x842BD0", VA = "0x108437D0", Slot = "4")]
			get
			{
				return null;
			}
		}
	}
}
