using System;
using System.Configuration;
using Cpp2IlInjected;

namespace System.Net.Configuration
{
	/// <summary>Determines whether Internet Protocol version 6 is enabled on the local computer. This class cannot be inherited.</summary>
	// Token: 0x02000265 RID: 613
	[Token(Token = "0x2000265")]
	public sealed class Ipv6Element : ConfigurationElement
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Configuration.Ipv6Element" /> class.</summary>
		// Token: 0x06000ED2 RID: 3794 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000ED2")]
		[Address(RVA = "0x84BFD0", Offset = "0x84B3D0", VA = "0x1084BFD0")]
		public Ipv6Element()
		{
		}

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x06000ED3 RID: 3795 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700030C")]
		protected override ConfigurationPropertyCollection Properties
		{
			[Token(Token = "0x6000ED3")]
			[Address(RVA = "0x84C000", Offset = "0x84B400", VA = "0x1084C000", Slot = "4")]
			get
			{
				return null;
			}
		}
	}
}
