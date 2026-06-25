using System;
using System.Reflection;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Messaging
{
	/// <summary>Defines the method message interface.</summary>
	// Token: 0x020004C8 RID: 1224
	[Token(Token = "0x20004C8")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public interface IMethodMessage : IMessage
	{
		/// <summary>Gets the number of arguments passed to the method.</summary>
		/// <returns>The number of arguments passed to the method.</returns>
		/// <exception cref="T:System.Security.SecurityException">The immediate caller makes the call through a reference to the interface and does not have infrastructure permission.</exception>
		// Token: 0x1700054F RID: 1359
		// (get) Token: 0x0600259D RID: 9629
		[Token(Token = "0x1700054F")]
		int ArgCount { [Token(Token = "0x600259D")] [Address(Slot = "0")] get; }

		/// <summary>Gets an array of arguments passed to the method.</summary>
		/// <returns>An <see cref="T:System.Object" /> array containing the arguments passed to the method.</returns>
		/// <exception cref="T:System.Security.SecurityException">The immediate caller makes the call through a reference to the interface and does not have infrastructure permission.</exception>
		// Token: 0x17000550 RID: 1360
		// (get) Token: 0x0600259E RID: 9630
		[Token(Token = "0x17000550")]
		object[] Args { [Token(Token = "0x600259E")] [Address(Slot = "1")] get; }

		/// <summary>Gets the <see cref="T:System.Runtime.Remoting.Messaging.LogicalCallContext" /> for the current method call.</summary>
		/// <returns>Gets the <see cref="T:System.Runtime.Remoting.Messaging.LogicalCallContext" /> for the current method call.</returns>
		/// <exception cref="T:System.Security.SecurityException">The immediate caller makes the call through a reference to the interface and does not have infrastructure permission.</exception>
		// Token: 0x17000551 RID: 1361
		// (get) Token: 0x0600259F RID: 9631
		[Token(Token = "0x17000551")]
		LogicalCallContext LogicalCallContext { [Token(Token = "0x600259F")] [Address(Slot = "2")] get; }

		/// <summary>Gets the <see cref="T:System.Reflection.MethodBase" /> of the called method.</summary>
		/// <returns>The <see cref="T:System.Reflection.MethodBase" /> of the called method.</returns>
		/// <exception cref="T:System.Security.SecurityException">The immediate caller makes the call through a reference to the interface and does not have infrastructure permission.</exception>
		// Token: 0x17000552 RID: 1362
		// (get) Token: 0x060025A0 RID: 9632
		[Token(Token = "0x17000552")]
		MethodBase MethodBase { [Token(Token = "0x60025A0")] [Address(Slot = "3")] get; }

		/// <summary>Gets the name of the invoked method.</summary>
		/// <returns>The name of the invoked method.</returns>
		/// <exception cref="T:System.Security.SecurityException">The immediate caller makes the call through a reference to the interface and does not have infrastructure permission.</exception>
		// Token: 0x17000553 RID: 1363
		// (get) Token: 0x060025A1 RID: 9633
		[Token(Token = "0x17000553")]
		string MethodName { [Token(Token = "0x60025A1")] [Address(Slot = "4")] get; }

		/// <summary>Gets an object containing the method signature.</summary>
		/// <returns>An object containing the method signature.</returns>
		/// <exception cref="T:System.Security.SecurityException">The immediate caller makes the call through a reference to the interface and does not have infrastructure permission.</exception>
		// Token: 0x17000554 RID: 1364
		// (get) Token: 0x060025A2 RID: 9634
		[Token(Token = "0x17000554")]
		object MethodSignature { [Token(Token = "0x60025A2")] [Address(Slot = "5")] get; }

		/// <summary>Gets the full <see cref="T:System.Type" /> name of the specific object that the call is destined for.</summary>
		/// <returns>The full <see cref="T:System.Type" /> name of the specific object that the call is destined for.</returns>
		/// <exception cref="T:System.Security.SecurityException">The immediate caller makes the call through a reference to the interface and does not have infrastructure permission.</exception>
		// Token: 0x17000555 RID: 1365
		// (get) Token: 0x060025A3 RID: 9635
		[Token(Token = "0x17000555")]
		string TypeName { [Token(Token = "0x60025A3")] [Address(Slot = "6")] get; }

		/// <summary>Gets the URI of the specific object that the call is destined for.</summary>
		/// <returns>The URI of the remote object that contains the invoked method.</returns>
		/// <exception cref="T:System.Security.SecurityException">The immediate caller makes the call through a reference to the interface and does not have infrastructure permission.</exception>
		// Token: 0x17000556 RID: 1366
		// (get) Token: 0x060025A4 RID: 9636
		[Token(Token = "0x17000556")]
		string Uri { [Token(Token = "0x60025A4")] [Address(Slot = "7")] get; }

		/// <summary>Gets a specific argument as an <see cref="T:System.Object" />.</summary>
		/// <param name="argNum">The number of the requested argument.</param>
		/// <returns>The argument passed to the method.</returns>
		/// <exception cref="T:System.Security.SecurityException">The immediate caller makes the call through a reference to the interface and does not have infrastructure permission.</exception>
		// Token: 0x060025A5 RID: 9637
		[Token(Token = "0x60025A5")]
		[Address(Slot = "8")]
		object GetArg(int argNum);
	}
}
