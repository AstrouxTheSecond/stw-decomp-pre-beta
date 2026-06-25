using System;
using System.Runtime.Remoting.Messaging;
using Cpp2IlInjected;

namespace System.Runtime.Remoting
{
	/// <summary>Provides envoy information.</summary>
	// Token: 0x02000457 RID: 1111
	[Token(Token = "0x2000457")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public interface IEnvoyInfo
	{
		/// <summary>Gets or sets the list of envoys that were contributed by the server context and object chains when the object was marshaled.</summary>
		/// <returns>A chain of envoy sinks.</returns>
		// Token: 0x170004C0 RID: 1216
		// (get) Token: 0x0600234D RID: 9037
		[Token(Token = "0x170004C0")]
		IMessageSink EnvoySinks { [Token(Token = "0x600234D")] [Address(Slot = "0")] get; }
	}
}
