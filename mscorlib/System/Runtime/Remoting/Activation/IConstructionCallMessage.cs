using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Activation
{
	/// <summary>Represents the construction call request of an object.</summary>
	// Token: 0x020004A3 RID: 1187
	[Token(Token = "0x20004A3")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public interface IConstructionCallMessage : IMessage, IMethodCallMessage, IMethodMessage
	{
		/// <summary>Gets the type of the remote object to activate.</summary>
		/// <returns>The type of the remote object to activate.</returns>
		/// <exception cref="T:System.Security.SecurityException">The immediate caller does not have infrastructure permission.</exception>
		// Token: 0x17000513 RID: 1299
		// (get) Token: 0x060024F2 RID: 9458
		[Token(Token = "0x17000513")]
		Type ActivationType { [Token(Token = "0x60024F2")] [Address(Slot = "0")] get; }

		/// <summary>Gets the full type name of the remote type to activate.</summary>
		/// <returns>The full type name of the remote type to activate.</returns>
		/// <exception cref="T:System.Security.SecurityException">The immediate caller does not have infrastructure permission.</exception>
		// Token: 0x17000514 RID: 1300
		// (get) Token: 0x060024F3 RID: 9459
		[Token(Token = "0x17000514")]
		string ActivationTypeName { [Token(Token = "0x60024F3")] [Address(Slot = "1")] get; }

		/// <summary>Gets or sets the activator that activates the remote object.</summary>
		/// <returns>The activator that activates the remote object.</returns>
		/// <exception cref="T:System.Security.SecurityException">The immediate caller does not have infrastructure permission.</exception>
		// Token: 0x17000515 RID: 1301
		// (get) Token: 0x060024F4 RID: 9460
		// (set) Token: 0x060024F5 RID: 9461
		[Token(Token = "0x17000515")]
		IActivator Activator { [Token(Token = "0x60024F4")] [Address(Slot = "2")] get; [Token(Token = "0x60024F5")] [Address(Slot = "3")] set; }

		/// <summary>Gets the call site activation attributes.</summary>
		/// <returns>The call site activation attributes.</returns>
		/// <exception cref="T:System.Security.SecurityException">The immediate caller does not have infrastructure permission.</exception>
		// Token: 0x17000516 RID: 1302
		// (get) Token: 0x060024F6 RID: 9462
		[Token(Token = "0x17000516")]
		object[] CallSiteActivationAttributes { [Token(Token = "0x60024F6")] [Address(Slot = "4")] get; }

		/// <summary>Gets a list of context properties that define the context in which the object is to be created.</summary>
		/// <returns>A list of properties of the context in which to construct the object.</returns>
		/// <exception cref="T:System.Security.SecurityException">The immediate caller does not have infrastructure permission.</exception>
		// Token: 0x17000517 RID: 1303
		// (get) Token: 0x060024F7 RID: 9463
		[Token(Token = "0x17000517")]
		IList ContextProperties { [Token(Token = "0x60024F7")] [Address(Slot = "5")] get; }
	}
}
