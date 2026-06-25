using System;
using Cpp2IlInjected;

namespace System.Runtime.InteropServices
{
	/// <summary>Specifies a default interface to expose to COM. This class cannot be inherited.</summary>
	// Token: 0x02000517 RID: 1303
	[Token(Token = "0x2000517")]
	[AttributeUsage(AttributeTargets.Class)]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x29000", Offset = "0x28400")]
	public sealed class ComDefaultInterfaceAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.InteropServices.ComDefaultInterfaceAttribute" /> class with the specified <see cref="T:System.Type" /> object as the default interface exposed to COM.</summary>
		/// <param name="defaultInterface">A <see cref="T:System.Type" /> value indicating the default interface to expose to COM.</param>
		// Token: 0x060026E0 RID: 9952 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60026E0")]
		[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
		public ComDefaultInterfaceAttribute(Type defaultInterface)
		{
		}

		// Token: 0x040016A3 RID: 5795
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40016A3")]
		internal Type _val;
	}
}
