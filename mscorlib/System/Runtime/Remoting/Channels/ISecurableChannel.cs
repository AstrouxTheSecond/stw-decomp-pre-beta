using System;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Channels
{
	/// <summary>The <see cref="T:System.Runtime.Remoting.Channels.ISecurableChannel" /> contains one property, <see cref="P:System.Runtime.Remoting.Channels.ISecurableChannel.IsSecured" />, which gets or sets a Boolean value that indicates whether the current channel is secure.</summary>
	// Token: 0x0200049B RID: 1179
	[Token(Token = "0x200049B")]
	public interface ISecurableChannel
	{
		/// <summary>Gets or sets a Boolean value that indicates whether the current channel is secure.</summary>
		/// <returns>A Boolean value that indicates whether the current channel is secure.</returns>
		// Token: 0x1700050A RID: 1290
		// (set) Token: 0x060024DA RID: 9434
		[Token(Token = "0x1700050A")]
		bool IsSecured { [Token(Token = "0x60024DA")] [Address(Slot = "0")] set; }
	}
}
