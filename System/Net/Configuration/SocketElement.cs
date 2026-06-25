using System;
using System.Configuration;
using Cpp2IlInjected;

namespace System.Net.Configuration
{
	/// <summary>Represents information used to configure <see cref="T:System.Net.Sockets.Socket" /> objects. This class cannot be inherited.</summary>
	// Token: 0x0200026A RID: 618
	[Token(Token = "0x200026A")]
	public sealed class SocketElement : ConfigurationElement
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Configuration.SocketElement" /> class.</summary>
		// Token: 0x06000EDB RID: 3803 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000EDB")]
		[Address(RVA = "0x84E720", Offset = "0x84DB20", VA = "0x1084E720")]
		public SocketElement()
		{
		}

		// Token: 0x17000310 RID: 784
		// (get) Token: 0x06000EDC RID: 3804 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000310")]
		protected override ConfigurationPropertyCollection Properties
		{
			[Token(Token = "0x6000EDC")]
			[Address(RVA = "0x84E750", Offset = "0x84DB50", VA = "0x1084E750", Slot = "4")]
			get
			{
				return null;
			}
		}
	}
}
