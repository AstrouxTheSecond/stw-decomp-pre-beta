using System;
using Cpp2IlInjected;

namespace System.Reflection
{
	/// <summary>Specifies type attributes.</summary>
	// Token: 0x0200022C RID: 556
	[Token(Token = "0x200022C")]
	[Flags]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x6E50", Offset = "0x6250")]
	[Serializable]
	public enum TypeAttributes
	{
		/// <summary>Specifies type visibility information.</summary>
		// Token: 0x04000ABA RID: 2746
		[Token(Token = "0x4000ABA")]
		VisibilityMask = 7,
		/// <summary>Specifies that the class is not public.</summary>
		// Token: 0x04000ABB RID: 2747
		[Token(Token = "0x4000ABB")]
		NotPublic = 0,
		/// <summary>Specifies that the class is public.</summary>
		// Token: 0x04000ABC RID: 2748
		[Token(Token = "0x4000ABC")]
		Public = 1,
		/// <summary>Specifies that the class is nested with public visibility.</summary>
		// Token: 0x04000ABD RID: 2749
		[Token(Token = "0x4000ABD")]
		NestedPublic = 2,
		/// <summary>Specifies that the class is nested with private visibility.</summary>
		// Token: 0x04000ABE RID: 2750
		[Token(Token = "0x4000ABE")]
		NestedPrivate = 3,
		/// <summary>Specifies that the class is nested with family visibility, and is thus accessible only by methods within its own type and any derived types.</summary>
		// Token: 0x04000ABF RID: 2751
		[Token(Token = "0x4000ABF")]
		NestedFamily = 4,
		/// <summary>Specifies that the class is nested with assembly visibility, and is thus accessible only by methods within its assembly.</summary>
		// Token: 0x04000AC0 RID: 2752
		[Token(Token = "0x4000AC0")]
		NestedAssembly = 5,
		/// <summary>Specifies that the class is nested with assembly and family visibility, and is thus accessible only by methods lying in the intersection of its family and assembly.</summary>
		// Token: 0x04000AC1 RID: 2753
		[Token(Token = "0x4000AC1")]
		NestedFamANDAssem = 6,
		/// <summary>Specifies that the class is nested with family or assembly visibility, and is thus accessible only by methods lying in the union of its family and assembly.</summary>
		// Token: 0x04000AC2 RID: 2754
		[Token(Token = "0x4000AC2")]
		NestedFamORAssem = 7,
		/// <summary>Specifies class layout information.</summary>
		// Token: 0x04000AC3 RID: 2755
		[Token(Token = "0x4000AC3")]
		LayoutMask = 24,
		/// <summary>Specifies that class fields are automatically laid out by the common language runtime.</summary>
		// Token: 0x04000AC4 RID: 2756
		[Token(Token = "0x4000AC4")]
		AutoLayout = 0,
		/// <summary>Specifies that class fields are laid out sequentially, in the order that the fields were emitted to the metadata.</summary>
		// Token: 0x04000AC5 RID: 2757
		[Token(Token = "0x4000AC5")]
		SequentialLayout = 8,
		/// <summary>Specifies that class fields are laid out at the specified offsets.</summary>
		// Token: 0x04000AC6 RID: 2758
		[Token(Token = "0x4000AC6")]
		ExplicitLayout = 16,
		/// <summary>Specifies class semantics information; the current class is contextful (else agile).</summary>
		// Token: 0x04000AC7 RID: 2759
		[Token(Token = "0x4000AC7")]
		ClassSemanticsMask = 32,
		/// <summary>Specifies that the type is a class.</summary>
		// Token: 0x04000AC8 RID: 2760
		[Token(Token = "0x4000AC8")]
		Class = 0,
		/// <summary>Specifies that the type is an interface.</summary>
		// Token: 0x04000AC9 RID: 2761
		[Token(Token = "0x4000AC9")]
		Interface = 32,
		/// <summary>Specifies that the type is abstract.</summary>
		// Token: 0x04000ACA RID: 2762
		[Token(Token = "0x4000ACA")]
		Abstract = 128,
		/// <summary>Specifies that the class is concrete and cannot be extended.</summary>
		// Token: 0x04000ACB RID: 2763
		[Token(Token = "0x4000ACB")]
		Sealed = 256,
		/// <summary>Specifies that the class is special in a way denoted by the name.</summary>
		// Token: 0x04000ACC RID: 2764
		[Token(Token = "0x4000ACC")]
		SpecialName = 1024,
		/// <summary>Specifies that the class or interface is imported from another module.</summary>
		// Token: 0x04000ACD RID: 2765
		[Token(Token = "0x4000ACD")]
		Import = 4096,
		/// <summary>Specifies that the class can be serialized.</summary>
		// Token: 0x04000ACE RID: 2766
		[Token(Token = "0x4000ACE")]
		Serializable = 8192,
		/// <summary>Specifies a Windows Runtime type.</summary>
		// Token: 0x04000ACF RID: 2767
		[Token(Token = "0x4000ACF")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2A10", Offset = "0x1E10")]
		WindowsRuntime = 16384,
		/// <summary>Used to retrieve string information for native interoperability.</summary>
		// Token: 0x04000AD0 RID: 2768
		[Token(Token = "0x4000AD0")]
		StringFormatMask = 196608,
		/// <summary>LPTSTR is interpreted as ANSI.</summary>
		// Token: 0x04000AD1 RID: 2769
		[Token(Token = "0x4000AD1")]
		AnsiClass = 0,
		/// <summary>LPTSTR is interpreted as UNICODE.</summary>
		// Token: 0x04000AD2 RID: 2770
		[Token(Token = "0x4000AD2")]
		UnicodeClass = 65536,
		/// <summary>LPTSTR is interpreted automatically.</summary>
		// Token: 0x04000AD3 RID: 2771
		[Token(Token = "0x4000AD3")]
		AutoClass = 131072,
		/// <summary>LPSTR is interpreted by some implementation-specific means, which includes the possibility of throwing a <see cref="T:System.NotSupportedException" />. Not used in the Microsoft implementation of the .NET Framework.</summary>
		// Token: 0x04000AD4 RID: 2772
		[Token(Token = "0x4000AD4")]
		CustomFormatClass = 196608,
		/// <summary>Used to retrieve non-standard encoding information for native interop. The meaning of the values of these 2 bits is unspecified. Not used in the Microsoft implementation of the .NET Framework.</summary>
		// Token: 0x04000AD5 RID: 2773
		[Token(Token = "0x4000AD5")]
		CustomFormatMask = 12582912,
		/// <summary>Specifies that calling static methods of the type does not force the system to initialize the type.</summary>
		// Token: 0x04000AD6 RID: 2774
		[Token(Token = "0x4000AD6")]
		BeforeFieldInit = 1048576,
		/// <summary>Attributes reserved for runtime use.</summary>
		// Token: 0x04000AD7 RID: 2775
		[Token(Token = "0x4000AD7")]
		ReservedMask = 264192,
		/// <summary>Runtime should check name encoding.</summary>
		// Token: 0x04000AD8 RID: 2776
		[Token(Token = "0x4000AD8")]
		RTSpecialName = 2048,
		/// <summary>Type has security associate with it.</summary>
		// Token: 0x04000AD9 RID: 2777
		[Token(Token = "0x4000AD9")]
		HasSecurity = 262144
	}
}
