using System;
using Cpp2IlInjected;

namespace System.Runtime.InteropServices
{
	/// <summary>Provides custom wrappers for handling method calls.</summary>
	// Token: 0x0200052D RID: 1325
	[Token(Token = "0x200052D")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public interface ICustomMarshaler
	{
		/// <summary>Converts the unmanaged data to managed data.</summary>
		/// <param name="pNativeData">A pointer to the unmanaged data to be wrapped.</param>
		/// <returns>An object that represents the managed view of the COM data.</returns>
		// Token: 0x060026F9 RID: 9977
		[Token(Token = "0x60026F9")]
		[Address(Slot = "0")]
		object MarshalNativeToManaged(IntPtr pNativeData);

		/// <summary>Converts the managed data to unmanaged data.</summary>
		/// <param name="ManagedObj">The managed object to be converted.</param>
		/// <returns>A pointer to the COM view of the managed object.</returns>
		// Token: 0x060026FA RID: 9978
		[Token(Token = "0x60026FA")]
		[Address(Slot = "1")]
		IntPtr MarshalManagedToNative(object ManagedObj);

		/// <summary>Performs necessary cleanup of the unmanaged data when it is no longer needed.</summary>
		/// <param name="pNativeData">A pointer to the unmanaged data to be destroyed.</param>
		// Token: 0x060026FB RID: 9979
		[Token(Token = "0x60026FB")]
		[Address(Slot = "2")]
		void CleanUpNativeData(IntPtr pNativeData);

		/// <summary>Performs necessary cleanup of the managed data when it is no longer needed.</summary>
		/// <param name="ManagedObj">The managed object to be destroyed.</param>
		// Token: 0x060026FC RID: 9980
		[Token(Token = "0x60026FC")]
		[Address(Slot = "3")]
		void CleanUpManagedData(object ManagedObj);

		/// <summary>Returns the size of the native data to be marshaled.</summary>
		/// <returns>The size, in bytes, of the native data.</returns>
		// Token: 0x060026FD RID: 9981
		[Token(Token = "0x60026FD")]
		[Address(Slot = "4")]
		int GetNativeDataSize();
	}
}
