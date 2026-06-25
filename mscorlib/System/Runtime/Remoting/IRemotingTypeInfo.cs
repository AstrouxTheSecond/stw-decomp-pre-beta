using System;
using Cpp2IlInjected;

namespace System.Runtime.Remoting
{
	/// <summary>Provides type information for an object.</summary>
	// Token: 0x02000458 RID: 1112
	[Token(Token = "0x2000458")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public interface IRemotingTypeInfo
	{
		/// <summary>Gets or sets the fully qualified type name of the server object in a <see cref="T:System.Runtime.Remoting.ObjRef" />.</summary>
		/// <returns>The fully qualified type name of the server object in a <see cref="T:System.Runtime.Remoting.ObjRef" />.</returns>
		/// <exception cref="T:System.Security.SecurityException">The immediate caller makes the call through a reference to the interface and does not have infrastructure permission.</exception>
		// Token: 0x170004C1 RID: 1217
		// (get) Token: 0x0600234E RID: 9038
		[Token(Token = "0x170004C1")]
		string TypeName { [Token(Token = "0x600234E")] [Address(Slot = "0")] get; }

		/// <summary>Checks whether the proxy that represents the specified object type can be cast to the type represented by the <see cref="T:System.Runtime.Remoting.IRemotingTypeInfo" /> interface.</summary>
		/// <param name="fromType">The type to cast to.</param>
		/// <param name="o">The object for which to check casting.</param>
		/// <returns>
		///   <see langword="true" /> if cast will succeed; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.Security.SecurityException">The immediate caller makes the call through a reference to the interface and does not have infrastructure permission.</exception>
		// Token: 0x0600234F RID: 9039
		[Token(Token = "0x600234F")]
		[Address(Slot = "1")]
		bool CanCastTo(Type fromType, object o);
	}
}
