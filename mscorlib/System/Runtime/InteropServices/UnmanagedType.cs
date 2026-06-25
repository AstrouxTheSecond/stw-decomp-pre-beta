using System;
using Cpp2IlInjected;

namespace System.Runtime.InteropServices
{
	/// <summary>Identifies how to marshal parameters or fields to unmanaged code.</summary>
	// Token: 0x0200051C RID: 1308
	[Token(Token = "0x200051C")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public enum UnmanagedType
	{
		/// <summary>A 4-byte Boolean value (<see langword="true" /> != 0, <see langword="false" /> = 0). This is the Win32 BOOL type.</summary>
		// Token: 0x040016D8 RID: 5848
		[Token(Token = "0x40016D8")]
		Bool = 2,
		/// <summary>A 1-byte signed integer. You can use this member to transform a Boolean value into a 1-byte, C-style <see langword="bool" /> (<see langword="true" /> = 1, <see langword="false" /> = 0).</summary>
		// Token: 0x040016D9 RID: 5849
		[Token(Token = "0x40016D9")]
		I1,
		/// <summary>A 1-byte unsigned integer.</summary>
		// Token: 0x040016DA RID: 5850
		[Token(Token = "0x40016DA")]
		U1,
		/// <summary>A 2-byte signed integer.</summary>
		// Token: 0x040016DB RID: 5851
		[Token(Token = "0x40016DB")]
		I2,
		/// <summary>A 2-byte unsigned integer.</summary>
		// Token: 0x040016DC RID: 5852
		[Token(Token = "0x40016DC")]
		U2,
		/// <summary>A 4-byte signed integer.</summary>
		// Token: 0x040016DD RID: 5853
		[Token(Token = "0x40016DD")]
		I4,
		/// <summary>A 4-byte unsigned integer.</summary>
		// Token: 0x040016DE RID: 5854
		[Token(Token = "0x40016DE")]
		U4,
		/// <summary>An 8-byte signed integer.</summary>
		// Token: 0x040016DF RID: 5855
		[Token(Token = "0x40016DF")]
		I8,
		/// <summary>An 8-byte unsigned integer.</summary>
		// Token: 0x040016E0 RID: 5856
		[Token(Token = "0x40016E0")]
		U8,
		/// <summary>A 4-byte floating-point number.</summary>
		// Token: 0x040016E1 RID: 5857
		[Token(Token = "0x40016E1")]
		R4,
		/// <summary>An 8-byte floating-point number.</summary>
		// Token: 0x040016E2 RID: 5858
		[Token(Token = "0x40016E2")]
		R8,
		/// <summary>A currency type. Used on a <see cref="T:System.Decimal" /> to marshal the decimal value as a COM currency type instead of as a <see langword="Decimal" />.</summary>
		// Token: 0x040016E3 RID: 5859
		[Token(Token = "0x40016E3")]
		Currency = 15,
		/// <summary>A Unicode character string that is a length-prefixed double byte. You can use this member, which is the default string in COM, on the <see cref="T:System.String" /> data type.</summary>
		// Token: 0x040016E4 RID: 5860
		[Token(Token = "0x40016E4")]
		BStr = 19,
		/// <summary>A single byte, null-terminated ANSI character string. You can use this member on the <see cref="T:System.String" /> and <see cref="T:System.Text.StringBuilder" /> data types.</summary>
		// Token: 0x040016E5 RID: 5861
		[Token(Token = "0x40016E5")]
		LPStr,
		/// <summary>A 2-byte, null-terminated Unicode character string.</summary>
		// Token: 0x040016E6 RID: 5862
		[Token(Token = "0x40016E6")]
		LPWStr,
		/// <summary>A platform-dependent character string: ANSI on Windows 98, and Unicode on Windows NT and Windows XP. This value is supported only for platform invoke and not for COM interop, because exporting a string of type <see langword="LPTStr" /> is not supported.</summary>
		// Token: 0x040016E7 RID: 5863
		[Token(Token = "0x40016E7")]
		LPTStr,
		/// <summary>Used for in-line, fixed-length character arrays that appear within a structure. The character type used with <see cref="F:System.Runtime.InteropServices.UnmanagedType.ByValTStr" /> is determined by the <see cref="T:System.Runtime.InteropServices.CharSet" /> argument of the <see cref="T:System.Runtime.InteropServices.StructLayoutAttribute" /> attribute applied to the containing structure. Always use the <see cref="F:System.Runtime.InteropServices.MarshalAsAttribute.SizeConst" /> field to indicate the size of the array.</summary>
		// Token: 0x040016E8 RID: 5864
		[Token(Token = "0x40016E8")]
		ByValTStr,
		/// <summary>A COM <see langword="IUnknown" /> pointer. You can use this member on the <see cref="T:System.Object" /> data type.</summary>
		// Token: 0x040016E9 RID: 5865
		[Token(Token = "0x40016E9")]
		IUnknown = 25,
		/// <summary>A COM <see langword="IDispatch" /> pointer (<see langword="Object" /> in Microsoft Visual Basic 6.0).</summary>
		// Token: 0x040016EA RID: 5866
		[Token(Token = "0x40016EA")]
		IDispatch,
		/// <summary>A VARIANT, which is used to marshal managed formatted classes and value types.</summary>
		// Token: 0x040016EB RID: 5867
		[Token(Token = "0x40016EB")]
		Struct,
		/// <summary>A COM interface pointer. The <see cref="T:System.Guid" /> of the interface is obtained from the class metadata. Use this member to specify the exact interface type or the default interface type if you apply it to a class. This member produces the same behavior as <see cref="F:System.Runtime.InteropServices.UnmanagedType.IUnknown" /> when you apply it to the <see cref="T:System.Object" /> data type.</summary>
		// Token: 0x040016EC RID: 5868
		[Token(Token = "0x40016EC")]
		Interface,
		/// <summary>A <see langword="SafeArray" />, which is a self-describing array that carries the type, rank, and bounds of the associated array data. You can use this member with the <see cref="F:System.Runtime.InteropServices.MarshalAsAttribute.SafeArraySubType" /> field to override the default element type.</summary>
		// Token: 0x040016ED RID: 5869
		[Token(Token = "0x40016ED")]
		SafeArray,
		/// <summary>When the <see cref="P:System.Runtime.InteropServices.MarshalAsAttribute.Value" /> property is set to <see langword="ByValArray" />, the <see cref="F:System.Runtime.InteropServices.MarshalAsAttribute.SizeConst" /> field must be set to indicate the number of elements in the array. The <see cref="F:System.Runtime.InteropServices.MarshalAsAttribute.ArraySubType" /> field can optionally contain the <see cref="T:System.Runtime.InteropServices.UnmanagedType" /> of the array elements when it is necessary to differentiate among string types. You can use this <see cref="T:System.Runtime.InteropServices.UnmanagedType" /> only on an array that whose elements appear as fields in a structure.</summary>
		// Token: 0x040016EE RID: 5870
		[Token(Token = "0x40016EE")]
		ByValArray,
		/// <summary>A platform-dependent, signed integer: 4 bytes on 32-bit Windows, 8 bytes on 64-bit Windows.</summary>
		// Token: 0x040016EF RID: 5871
		[Token(Token = "0x40016EF")]
		SysInt,
		/// <summary>A platform-dependent, unsigned integer: 4 bytes on 32-bit Windows, 8 bytes on 64-bit Windows.</summary>
		// Token: 0x040016F0 RID: 5872
		[Token(Token = "0x40016F0")]
		SysUInt,
		/// <summary>A value that enables Visual Basic to change a string in unmanaged code and have the results reflected in managed code. This value is only supported for platform invoke.</summary>
		// Token: 0x040016F1 RID: 5873
		[Token(Token = "0x40016F1")]
		VBByRefStr = 34,
		/// <summary>An ANSI character string that is a length-prefixed single byte. You can use this member on the <see cref="T:System.String" /> data type.</summary>
		// Token: 0x040016F2 RID: 5874
		[Token(Token = "0x40016F2")]
		AnsiBStr,
		/// <summary>A length-prefixed, platform-dependent <see langword="char" /> string: ANSI on Windows 98, Unicode on Windows NT. You rarely use this BSTR-like member.</summary>
		// Token: 0x040016F3 RID: 5875
		[Token(Token = "0x40016F3")]
		TBStr,
		/// <summary>A 2-byte, OLE-defined VARIANT_BOOL type (<see langword="true" /> = -1, <see langword="false" /> = 0).</summary>
		// Token: 0x040016F4 RID: 5876
		[Token(Token = "0x40016F4")]
		VariantBool,
		/// <summary>An integer that can be used as a C-style function pointer. You can use this member on a <see cref="T:System.Delegate" /> data type or on a type that inherits from a <see cref="T:System.Delegate" />.</summary>
		// Token: 0x040016F5 RID: 5877
		[Token(Token = "0x40016F5")]
		FunctionPtr,
		/// <summary>A dynamic type that determines the type of an object at run time and marshals the object as that type. This member is valid for platform invoke methods only.</summary>
		// Token: 0x040016F6 RID: 5878
		[Token(Token = "0x40016F6")]
		AsAny = 40,
		/// <summary>A pointer to the first element of a C-style array. When marshaling from managed to unmanaged code, the length of the array is determined by the length of the managed array. When marshaling from unmanaged to managed code, the length of the array is determined from the <see cref="F:System.Runtime.InteropServices.MarshalAsAttribute.SizeConst" /> and <see cref="F:System.Runtime.InteropServices.MarshalAsAttribute.SizeParamIndex" /> fields, optionally followed by the unmanaged type of the elements within the array when it is necessary to differentiate among string types.</summary>
		// Token: 0x040016F7 RID: 5879
		[Token(Token = "0x40016F7")]
		LPArray = 42,
		/// <summary>A pointer to a C-style structure that you use to marshal managed formatted classes. This member is valid for platform invoke methods only.</summary>
		// Token: 0x040016F8 RID: 5880
		[Token(Token = "0x40016F8")]
		LPStruct,
		/// <summary>Specifies the custom marshaler class when used with the <see cref="F:System.Runtime.InteropServices.MarshalAsAttribute.MarshalType" /> or <see cref="F:System.Runtime.InteropServices.MarshalAsAttribute.MarshalTypeRef" /> field. The <see cref="F:System.Runtime.InteropServices.MarshalAsAttribute.MarshalCookie" /> field can be used to pass additional information to the custom marshaler. You can use this member on any reference type. This member is valid for parameters and return values only. It cannot be used on fields.</summary>
		// Token: 0x040016F9 RID: 5881
		[Token(Token = "0x40016F9")]
		CustomMarshaler,
		/// <summary>A native type that is associated with an <see cref="F:System.Runtime.InteropServices.UnmanagedType.I4" /> or an <see cref="F:System.Runtime.InteropServices.UnmanagedType.U4" /> and that causes the parameter to be exported as an HRESULT in the exported type library.</summary>
		// Token: 0x040016FA RID: 5882
		[Token(Token = "0x40016FA")]
		Error,
		/// <summary>A Windows Runtime interface pointer. You can use this member on the <see cref="T:System.Object" /> data type.</summary>
		// Token: 0x040016FB RID: 5883
		[Token(Token = "0x40016FB")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2A10", Offset = "0x1E10")]
		IInspectable,
		/// <summary>A Windows Runtime string. You can use this member on the <see cref="T:System.String" /> data type.</summary>
		// Token: 0x040016FC RID: 5884
		[Token(Token = "0x40016FC")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2A10", Offset = "0x1E10")]
		HString,
		/// <summary>A pointer to a UTF-8 encoded string.</summary>
		// Token: 0x040016FD RID: 5885
		[Token(Token = "0x40016FD")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2A10", Offset = "0x1E10")]
		LPUTF8Str
	}
}
