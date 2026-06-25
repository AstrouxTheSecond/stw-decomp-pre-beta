using System;
using System.Runtime.Remoting.Contexts;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Proxies
{
	/// <summary>Indicates that an object type requires a custom proxy.</summary>
	// Token: 0x02000473 RID: 1139
	[Token(Token = "0x2000473")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x25A90", Offset = "0x24E90")]
	public class ProxyAttribute : Attribute
	{
		/// <summary>Creates either an uninitialized <see cref="T:System.MarshalByRefObject" /> or a transparent proxy, depending on whether the specified type can exist in the current context.</summary>
		/// <param name="serverType">The object type to create an instance of.</param>
		/// <returns>An uninitialized <see cref="T:System.MarshalByRefObject" /> or a transparent proxy.</returns>
		// Token: 0x0600241F RID: 9247 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600241F")]
		[Address(RVA = "0x5F86E0", Offset = "0x5F7AE0", VA = "0x105F86E0", Slot = "7")]
		public virtual MarshalByRefObject CreateInstance(Type serverType)
		{
			return null;
		}

		/// <summary>Creates an instance of a remoting proxy for a remote object described by the specified <see cref="T:System.Runtime.Remoting.ObjRef" />, and located on the server.</summary>
		/// <param name="objRef">The object reference to the remote object for which to create a proxy.</param>
		/// <param name="serverType">The type of the server where the remote object is located.</param>
		/// <param name="serverObject">The server object.</param>
		/// <param name="serverContext">The context in which the server object is located.</param>
		/// <returns>The new instance of remoting proxy for the remote object that is described in the specified <see cref="T:System.Runtime.Remoting.ObjRef" />.</returns>
		// Token: 0x06002420 RID: 9248 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002420")]
		[Address(RVA = "0x5F87D0", Offset = "0x5F7BD0", VA = "0x105F87D0", Slot = "8")]
		public virtual RealProxy CreateProxy(ObjRef objRef, Type serverType, object serverObject, Context serverContext)
		{
			return null;
		}
	}
}
