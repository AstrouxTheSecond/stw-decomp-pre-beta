using System;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Messaging
{
	/// <summary>Defines the method call return message interface.</summary>
	// Token: 0x020004C9 RID: 1225
	[Token(Token = "0x20004C9")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public interface IMethodReturnMessage : IMethodMessage, IMessage
	{
		/// <summary>Gets the exception thrown during the method call.</summary>
		/// <returns>The exception object for the method call, or <see langword="null" /> if the method did not throw an exception.</returns>
		/// <exception cref="T:System.Security.SecurityException">The immediate caller makes the call through a reference to the interface and does not have infrastructure permission.</exception>
		// Token: 0x17000557 RID: 1367
		// (get) Token: 0x060025A6 RID: 9638
		[Token(Token = "0x17000557")]
		Exception Exception { [Token(Token = "0x60025A6")] [Address(Slot = "0")] get; }

		/// <summary>Returns the specified argument marked as a <see langword="ref" /> or an <see langword="out" /> parameter.</summary>
		/// <returns>The specified argument marked as a <see langword="ref" /> or an <see langword="out" /> parameter.</returns>
		/// <exception cref="T:System.Security.SecurityException">The immediate caller makes the call through a reference to the interface and does not have infrastructure permission.</exception>
		// Token: 0x17000558 RID: 1368
		// (get) Token: 0x060025A7 RID: 9639
		[Token(Token = "0x17000558")]
		object[] OutArgs { [Token(Token = "0x60025A7")] [Address(Slot = "1")] get; }

		/// <summary>Gets the return value of the method call.</summary>
		/// <returns>The return value of the method call.</returns>
		/// <exception cref="T:System.Security.SecurityException">The immediate caller makes the call through a reference to the interface and does not have infrastructure permission.</exception>
		// Token: 0x17000559 RID: 1369
		// (get) Token: 0x060025A8 RID: 9640
		[Token(Token = "0x17000559")]
		object ReturnValue { [Token(Token = "0x60025A8")] [Address(Slot = "2")] get; }
	}
}
