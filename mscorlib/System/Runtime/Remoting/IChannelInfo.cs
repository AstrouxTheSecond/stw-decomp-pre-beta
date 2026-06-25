using System;
using Cpp2IlInjected;

namespace System.Runtime.Remoting
{
	/// <summary>Provides custom channel information that is carried along with the <see cref="T:System.Runtime.Remoting.ObjRef" />.</summary>
	// Token: 0x02000456 RID: 1110
	[Token(Token = "0x2000456")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public interface IChannelInfo
	{
		/// <summary>Gets or sets the channel data for each channel.</summary>
		/// <returns>The channel data for each channel.</returns>
		/// <exception cref="T:System.Security.SecurityException">The immediate caller makes the call through a reference to the interface and does not have infrastructure permission.</exception>
		// Token: 0x170004BF RID: 1215
		// (get) Token: 0x0600234C RID: 9036
		[Token(Token = "0x170004BF")]
		object[] ChannelData { [Token(Token = "0x600234C")] [Address(Slot = "0")] get; }
	}
}
