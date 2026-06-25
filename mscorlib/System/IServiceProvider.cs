using System;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Defines a mechanism for retrieving a service object; that is, an object that provides custom support to other objects.</summary>
	// Token: 0x0200010E RID: 270
	[Token(Token = "0x200010E")]
	public interface IServiceProvider
	{
		/// <summary>Gets the service object of the specified type.</summary>
		/// <param name="serviceType">An object that specifies the type of service object to get.</param>
		/// <returns>A service object of type <paramref name="serviceType" />.  
		///  -or-  
		///  <see langword="null" /> if there is no service object of type <paramref name="serviceType" />.</returns>
		// Token: 0x06000978 RID: 2424
		[Token(Token = "0x6000978")]
		[Address(Slot = "0")]
		object GetService(Type serviceType);
	}
}
