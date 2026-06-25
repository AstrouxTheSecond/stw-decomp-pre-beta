using System;
using System.Configuration;
using Cpp2IlInjected;

namespace System.Net.Configuration
{
	/// <summary>Represents the default settings used to create connections to a remote computer. This class cannot be inherited.</summary>
	// Token: 0x02000269 RID: 617
	[Token(Token = "0x2000269")]
	public sealed class ServicePointManagerElement : ConfigurationElement
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Configuration.ServicePointManagerElement" /> class.</summary>
		// Token: 0x06000ED9 RID: 3801 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000ED9")]
		[Address(RVA = "0x84E3F0", Offset = "0x84D7F0", VA = "0x1084E3F0")]
		public ServicePointManagerElement()
		{
		}

		// Token: 0x1700030F RID: 783
		// (get) Token: 0x06000EDA RID: 3802 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700030F")]
		protected override ConfigurationPropertyCollection Properties
		{
			[Token(Token = "0x6000EDA")]
			[Address(RVA = "0x84E420", Offset = "0x84D820", VA = "0x1084E420", Slot = "4")]
			get
			{
				return null;
			}
		}
	}
}
