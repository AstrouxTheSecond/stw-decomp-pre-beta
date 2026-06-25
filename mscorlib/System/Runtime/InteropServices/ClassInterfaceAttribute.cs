using System;
using Cpp2IlInjected;

namespace System.Runtime.InteropServices
{
	/// <summary>Indicates the type of class interface to be generated for a class exposed to COM, if an interface is generated at all.</summary>
	// Token: 0x02000519 RID: 1305
	[Token(Token = "0x2000519")]
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class)]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x29080", Offset = "0x28480")]
	public sealed class ClassInterfaceAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.InteropServices.ClassInterfaceAttribute" /> class with the specified <see cref="T:System.Runtime.InteropServices.ClassInterfaceType" /> enumeration member.</summary>
		/// <param name="classInterfaceType">One of the <see cref="T:System.Runtime.InteropServices.ClassInterfaceType" /> values that describes the type of interface that is generated for a class.</param>
		// Token: 0x060026E1 RID: 9953 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60026E1")]
		[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
		public ClassInterfaceAttribute(ClassInterfaceType classInterfaceType)
		{
		}

		// Token: 0x040016A8 RID: 5800
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40016A8")]
		internal ClassInterfaceType _val;
	}
}
