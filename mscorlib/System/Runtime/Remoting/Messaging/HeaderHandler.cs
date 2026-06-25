using System;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Messaging
{
	/// <summary>Represents the method that will handle processing of headers on the stream during deserialization.</summary>
	/// <param name="headers">The headers of the event.</param>
	/// <returns>A <see cref="T:System.Object" /> that conveys information about a remote function call.</returns>
	// Token: 0x020004C2 RID: 1218
	// (Invoke) Token: 0x06002593 RID: 9619
	[Token(Token = "0x20004C2")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public delegate object HeaderHandler(Header[] headers);
}
