using System;
using System.Configuration;
using Cpp2IlInjected;

namespace System.Net.Configuration
{
	/// <summary>Represents the configuration section for Web request modules. This class cannot be inherited.</summary>
	// Token: 0x0200026C RID: 620
	[Token(Token = "0x200026C")]
	public sealed class WebRequestModulesSection : ConfigurationSection
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Configuration.WebRequestModulesSection" /> class.</summary>
		// Token: 0x06000EDF RID: 3807 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000EDF")]
		[Address(RVA = "0x856DD0", Offset = "0x8561D0", VA = "0x10856DD0")]
		public WebRequestModulesSection()
		{
		}

		// Token: 0x17000312 RID: 786
		// (get) Token: 0x06000EE0 RID: 3808 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000312")]
		protected override ConfigurationPropertyCollection Properties
		{
			[Token(Token = "0x6000EE0")]
			[Address(RVA = "0x856E00", Offset = "0x856200", VA = "0x10856E00", Slot = "4")]
			get
			{
				return null;
			}
		}
	}
}
