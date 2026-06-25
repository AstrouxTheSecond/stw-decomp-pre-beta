using System;
using Cpp2IlInjected;

namespace System.Runtime.InteropServices
{
	/// <summary>Indicates whether a managed interface is dual, dispatch-only, or <see langword="IUnknown" /> -only when exposed to COM.</summary>
	// Token: 0x02000516 RID: 1302
	[Token(Token = "0x2000516")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x28F80", Offset = "0x28380")]
	[AttributeUsage(AttributeTargets.Interface)]
	public sealed class InterfaceTypeAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.InteropServices.InterfaceTypeAttribute" /> class with the specified <see cref="T:System.Runtime.InteropServices.ComInterfaceType" /> enumeration member.</summary>
		/// <param name="interfaceType">One of the <see cref="T:System.Runtime.InteropServices.ComInterfaceType" /> values that describes how the interface should be exposed to COM clients.</param>
		// Token: 0x060026DF RID: 9951 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60026DF")]
		[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
		public InterfaceTypeAttribute(ComInterfaceType interfaceType)
		{
		}

		// Token: 0x040016A2 RID: 5794
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40016A2")]
		internal ComInterfaceType _val;
	}
}
