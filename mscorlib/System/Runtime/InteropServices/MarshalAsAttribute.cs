using System;
using Cpp2IlInjected;

namespace System.Runtime.InteropServices
{
	/// <summary>Indicates how to marshal the data between managed and unmanaged code.</summary>
	// Token: 0x02000533 RID: 1331
	[Token(Token = "0x2000533")]
	[AttributeUsage(AttributeTargets.Field | AttributeTargets.Parameter | AttributeTargets.ReturnValue)]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2C750", Offset = "0x2BB50")]
	[StructLayout(0)]
	public sealed class MarshalAsAttribute : Attribute
	{
		// Token: 0x06002749 RID: 10057 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002749")]
		[Address(RVA = "0x694E10", Offset = "0x694210", VA = "0x10694E10")]
		internal MarshalAsAttribute Copy()
		{
			return null;
		}

		/// <summary>Provides additional information to a custom marshaler.</summary>
		// Token: 0x04001730 RID: 5936
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001730")]
		public string MarshalCookie;

		/// <summary>Specifies the fully qualified name of a custom marshaler.</summary>
		// Token: 0x04001731 RID: 5937
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4001731")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
		public string MarshalType;

		/// <summary>Implements <see cref="F:System.Runtime.InteropServices.MarshalAsAttribute.MarshalType" /> as a type.</summary>
		// Token: 0x04001732 RID: 5938
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4001732")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
		public Type MarshalTypeRef;

		/// <summary>Indicates the user-defined element type of the <see cref="F:System.Runtime.InteropServices.UnmanagedType.SafeArray" />.</summary>
		// Token: 0x04001733 RID: 5939
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4001733")]
		public Type SafeArrayUserDefinedSubType;

		// Token: 0x04001734 RID: 5940
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4001734")]
		private UnmanagedType utype;

		/// <summary>Specifies the element type of the unmanaged <see cref="F:System.Runtime.InteropServices.UnmanagedType.LPArray" /> or <see cref="F:System.Runtime.InteropServices.UnmanagedType.ByValArray" />.</summary>
		// Token: 0x04001735 RID: 5941
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4001735")]
		public UnmanagedType ArraySubType;

		/// <summary>Indicates the element type of the <see cref="F:System.Runtime.InteropServices.UnmanagedType.SafeArray" />.</summary>
		// Token: 0x04001736 RID: 5942
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4001736")]
		public VarEnum SafeArraySubType;

		/// <summary>Indicates the number of elements in the fixed-length array or the number of characters (not bytes) in a string to import.</summary>
		// Token: 0x04001737 RID: 5943
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4001737")]
		public int SizeConst;

		/// <summary>Specifies the parameter index of the unmanaged <see langword="iid_is" /> attribute used by COM.</summary>
		// Token: 0x04001738 RID: 5944
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4001738")]
		public int IidParameterIndex;

		/// <summary>Indicates the zero-based parameter that contains the count of array elements, similar to <see langword="size_is" /> in COM.</summary>
		// Token: 0x04001739 RID: 5945
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4001739")]
		public short SizeParamIndex;
	}
}
