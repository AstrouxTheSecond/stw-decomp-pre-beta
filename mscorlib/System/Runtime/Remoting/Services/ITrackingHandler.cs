using System;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Services
{
	/// <summary>Indicates that the implementing object must be notified of marshaling, unmarshaling, and disconnection of objects and proxies by the remoting infrastructure.</summary>
	// Token: 0x02000471 RID: 1137
	[Token(Token = "0x2000471")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public interface ITrackingHandler
	{
		/// <summary>Notifies the current instance that an object has been disconnected from its proxy.</summary>
		/// <param name="obj">The disconnected object.</param>
		// Token: 0x06002418 RID: 9240
		[Token(Token = "0x6002418")]
		[Address(Slot = "0")]
		void DisconnectedObject(object obj);

		/// <summary>Notifies the current instance that an object has been marshaled.</summary>
		/// <param name="obj">The object that has been marshaled.</param>
		/// <param name="or">The <see cref="T:System.Runtime.Remoting.ObjRef" /> that results from marshaling and represents the specified object.</param>
		// Token: 0x06002419 RID: 9241
		[Token(Token = "0x6002419")]
		[Address(Slot = "1")]
		void MarshaledObject(object obj, ObjRef or);

		/// <summary>Notifies the current instance that an object has been unmarshaled.</summary>
		/// <param name="obj">The unmarshaled object.</param>
		/// <param name="or">The <see cref="T:System.Runtime.Remoting.ObjRef" /> that represents the specified object.</param>
		// Token: 0x0600241A RID: 9242
		[Token(Token = "0x600241A")]
		[Address(Slot = "2")]
		void UnmarshaledObject(object obj, ObjRef or);
	}
}
