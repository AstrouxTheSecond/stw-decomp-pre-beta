using System;
using Cpp2IlInjected;

namespace System.Runtime.Serialization
{
	/// <summary>Indicates that the current interface implementer is a reference to another object.</summary>
	// Token: 0x020003F3 RID: 1011
	[Token(Token = "0x20003F3")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public interface IObjectReference
	{
		/// <summary>Returns the real object that should be deserialized, rather than the object that the serialized stream specifies.</summary>
		/// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> from which the current object is deserialized.</param>
		/// <returns>The actual object that is put into the graph.</returns>
		/// <exception cref="T:System.Security.SecurityException">The caller does not have the required permission. The call will not work on a medium trusted server.</exception>
		// Token: 0x060020E7 RID: 8423
		[Token(Token = "0x60020E7")]
		[Address(Slot = "0")]
		object GetRealObject(StreamingContext context);
	}
}
