using System;
using Cpp2IlInjected;

namespace System.Runtime.InteropServices
{
	/// <summary>Indicates how to marshal the array elements when an array is marshaled from managed to unmanaged code as a <see cref="F:System.Runtime.InteropServices.UnmanagedType.SafeArray" />.</summary>
	// Token: 0x0200051B RID: 1307
	[Token(Token = "0x200051B")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public enum VarEnum
	{
		/// <summary>Indicates that a value was not specified.</summary>
		// Token: 0x040016AB RID: 5803
		[Token(Token = "0x40016AB")]
		VT_EMPTY,
		/// <summary>Indicates a null value, similar to a null value in SQL.</summary>
		// Token: 0x040016AC RID: 5804
		[Token(Token = "0x40016AC")]
		VT_NULL,
		/// <summary>Indicates a <see langword="short" /> integer.</summary>
		// Token: 0x040016AD RID: 5805
		[Token(Token = "0x40016AD")]
		VT_I2,
		/// <summary>Indicates a <see langword="long" /> integer.</summary>
		// Token: 0x040016AE RID: 5806
		[Token(Token = "0x40016AE")]
		VT_I4,
		/// <summary>Indicates a <see langword="float" /> value.</summary>
		// Token: 0x040016AF RID: 5807
		[Token(Token = "0x40016AF")]
		VT_R4,
		/// <summary>Indicates a <see langword="double" /> value.</summary>
		// Token: 0x040016B0 RID: 5808
		[Token(Token = "0x40016B0")]
		VT_R8,
		/// <summary>Indicates a currency value.</summary>
		// Token: 0x040016B1 RID: 5809
		[Token(Token = "0x40016B1")]
		VT_CY,
		/// <summary>Indicates a DATE value.</summary>
		// Token: 0x040016B2 RID: 5810
		[Token(Token = "0x40016B2")]
		VT_DATE,
		/// <summary>Indicates a BSTR string.</summary>
		// Token: 0x040016B3 RID: 5811
		[Token(Token = "0x40016B3")]
		VT_BSTR,
		/// <summary>Indicates an <see langword="IDispatch" /> pointer.</summary>
		// Token: 0x040016B4 RID: 5812
		[Token(Token = "0x40016B4")]
		VT_DISPATCH,
		/// <summary>Indicates an SCODE.</summary>
		// Token: 0x040016B5 RID: 5813
		[Token(Token = "0x40016B5")]
		VT_ERROR,
		/// <summary>Indicates a Boolean value.</summary>
		// Token: 0x040016B6 RID: 5814
		[Token(Token = "0x40016B6")]
		VT_BOOL,
		/// <summary>Indicates a VARIANT <see langword="far" /> pointer.</summary>
		// Token: 0x040016B7 RID: 5815
		[Token(Token = "0x40016B7")]
		VT_VARIANT,
		/// <summary>Indicates an <see langword="IUnknown" /> pointer.</summary>
		// Token: 0x040016B8 RID: 5816
		[Token(Token = "0x40016B8")]
		VT_UNKNOWN,
		/// <summary>Indicates a <see langword="decimal" /> value.</summary>
		// Token: 0x040016B9 RID: 5817
		[Token(Token = "0x40016B9")]
		VT_DECIMAL,
		/// <summary>Indicates a <see langword="char" /> value.</summary>
		// Token: 0x040016BA RID: 5818
		[Token(Token = "0x40016BA")]
		VT_I1 = 16,
		/// <summary>Indicates a <see langword="byte" />.</summary>
		// Token: 0x040016BB RID: 5819
		[Token(Token = "0x40016BB")]
		VT_UI1,
		/// <summary>Indicates an <see langword="unsigned" /><see langword="short" />.</summary>
		// Token: 0x040016BC RID: 5820
		[Token(Token = "0x40016BC")]
		VT_UI2,
		/// <summary>Indicates an <see langword="unsigned" /><see langword="long" />.</summary>
		// Token: 0x040016BD RID: 5821
		[Token(Token = "0x40016BD")]
		VT_UI4,
		/// <summary>Indicates a 64-bit integer.</summary>
		// Token: 0x040016BE RID: 5822
		[Token(Token = "0x40016BE")]
		VT_I8,
		/// <summary>Indicates an 64-bit unsigned integer.</summary>
		// Token: 0x040016BF RID: 5823
		[Token(Token = "0x40016BF")]
		VT_UI8,
		/// <summary>Indicates an integer value.</summary>
		// Token: 0x040016C0 RID: 5824
		[Token(Token = "0x40016C0")]
		VT_INT,
		/// <summary>Indicates an <see langword="unsigned" /> integer value.</summary>
		// Token: 0x040016C1 RID: 5825
		[Token(Token = "0x40016C1")]
		VT_UINT,
		/// <summary>Indicates a C style <see langword="void" />.</summary>
		// Token: 0x040016C2 RID: 5826
		[Token(Token = "0x40016C2")]
		VT_VOID,
		/// <summary>Indicates an HRESULT.</summary>
		// Token: 0x040016C3 RID: 5827
		[Token(Token = "0x40016C3")]
		VT_HRESULT,
		/// <summary>Indicates a pointer type.</summary>
		// Token: 0x040016C4 RID: 5828
		[Token(Token = "0x40016C4")]
		VT_PTR,
		/// <summary>Indicates a SAFEARRAY. Not valid in a VARIANT.</summary>
		// Token: 0x040016C5 RID: 5829
		[Token(Token = "0x40016C5")]
		VT_SAFEARRAY,
		/// <summary>Indicates a C style array.</summary>
		// Token: 0x040016C6 RID: 5830
		[Token(Token = "0x40016C6")]
		VT_CARRAY,
		/// <summary>Indicates a user defined type.</summary>
		// Token: 0x040016C7 RID: 5831
		[Token(Token = "0x40016C7")]
		VT_USERDEFINED,
		/// <summary>Indicates a null-terminated string.</summary>
		// Token: 0x040016C8 RID: 5832
		[Token(Token = "0x40016C8")]
		VT_LPSTR,
		/// <summary>Indicates a wide string terminated by <see langword="null" />.</summary>
		// Token: 0x040016C9 RID: 5833
		[Token(Token = "0x40016C9")]
		VT_LPWSTR,
		/// <summary>Indicates a user defined type.</summary>
		// Token: 0x040016CA RID: 5834
		[Token(Token = "0x40016CA")]
		VT_RECORD = 36,
		/// <summary>Indicates a FILETIME value.</summary>
		// Token: 0x040016CB RID: 5835
		[Token(Token = "0x40016CB")]
		VT_FILETIME = 64,
		/// <summary>Indicates length prefixed bytes.</summary>
		// Token: 0x040016CC RID: 5836
		[Token(Token = "0x40016CC")]
		VT_BLOB,
		/// <summary>Indicates that the name of a stream follows.</summary>
		// Token: 0x040016CD RID: 5837
		[Token(Token = "0x40016CD")]
		VT_STREAM,
		/// <summary>Indicates that the name of a storage follows.</summary>
		// Token: 0x040016CE RID: 5838
		[Token(Token = "0x40016CE")]
		VT_STORAGE,
		/// <summary>Indicates that a stream contains an object.</summary>
		// Token: 0x040016CF RID: 5839
		[Token(Token = "0x40016CF")]
		VT_STREAMED_OBJECT,
		/// <summary>Indicates that a storage contains an object.</summary>
		// Token: 0x040016D0 RID: 5840
		[Token(Token = "0x40016D0")]
		VT_STORED_OBJECT,
		/// <summary>Indicates that a blob contains an object.</summary>
		// Token: 0x040016D1 RID: 5841
		[Token(Token = "0x40016D1")]
		VT_BLOB_OBJECT,
		/// <summary>Indicates the clipboard format.</summary>
		// Token: 0x040016D2 RID: 5842
		[Token(Token = "0x40016D2")]
		VT_CF,
		/// <summary>Indicates a class ID.</summary>
		// Token: 0x040016D3 RID: 5843
		[Token(Token = "0x40016D3")]
		VT_CLSID,
		/// <summary>Indicates a simple, counted array.</summary>
		// Token: 0x040016D4 RID: 5844
		[Token(Token = "0x40016D4")]
		VT_VECTOR = 4096,
		/// <summary>Indicates a <see langword="SAFEARRAY" /> pointer.</summary>
		// Token: 0x040016D5 RID: 5845
		[Token(Token = "0x40016D5")]
		VT_ARRAY = 8192,
		/// <summary>Indicates that a value is a reference.</summary>
		// Token: 0x040016D6 RID: 5846
		[Token(Token = "0x40016D6")]
		VT_BYREF = 16384
	}
}
