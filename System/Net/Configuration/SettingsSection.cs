using System;
using System.Configuration;
using Cpp2IlInjected;

namespace System.Net.Configuration
{
	/// <summary>Represents the configuration section for sockets, IPv6, response headers, and service points. This class cannot be inherited.</summary>
	// Token: 0x02000267 RID: 615
	[Token(Token = "0x2000267")]
	public sealed class SettingsSection : ConfigurationSection
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Configuration.ConnectionManagementSection" /> class.</summary>
		// Token: 0x06000ED5 RID: 3797 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000ED5")]
		[Address(RVA = "0x84E520", Offset = "0x84D920", VA = "0x1084E520")]
		public SettingsSection()
		{
		}

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x06000ED6 RID: 3798 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700030D")]
		protected override ConfigurationPropertyCollection Properties
		{
			[Token(Token = "0x6000ED6")]
			[Address(RVA = "0x84E550", Offset = "0x84D950", VA = "0x1084E550", Slot = "4")]
			get
			{
				return null;
			}
		}
	}
}
