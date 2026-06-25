using System;
using Cpp2IlInjected;

namespace System.Runtime.InteropServices
{
	/// <summary>Represents the types of handles the <see cref="T:System.Runtime.InteropServices.GCHandle" /> class can allocate.</summary>
	// Token: 0x02000531 RID: 1329
	[Token(Token = "0x2000531")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public enum GCHandleType
	{
		/// <summary>This handle type is used to track an object, but allow it to be collected. When an object is collected, the contents of the <see cref="T:System.Runtime.InteropServices.GCHandle" /> are zeroed. <see langword="Weak" /> references are zeroed before the finalizer runs, so even if the finalizer resurrects the object, the <see langword="Weak" /> reference is still zeroed.</summary>
		// Token: 0x0400172A RID: 5930
		[Token(Token = "0x400172A")]
		Weak,
		/// <summary>This handle type is similar to <see cref="F:System.Runtime.InteropServices.GCHandleType.Weak" />, but the handle is not zeroed if the object is resurrected during finalization.</summary>
		// Token: 0x0400172B RID: 5931
		[Token(Token = "0x400172B")]
		WeakTrackResurrection,
		/// <summary>This handle type represents an opaque handle, meaning you cannot resolve the address of the pinned object through the handle. You can use this type to track an object and prevent its collection by the garbage collector. This enumeration member is useful when an unmanaged client holds the only reference, which is undetectable from the garbage collector, to a managed object.</summary>
		// Token: 0x0400172C RID: 5932
		[Token(Token = "0x400172C")]
		Normal,
		/// <summary>This handle type is similar to <see cref="F:System.Runtime.InteropServices.GCHandleType.Normal" />, but allows the address of the pinned object to be taken. This prevents the garbage collector from moving the object and hence undermines the efficiency of the garbage collector. Use the <see cref="M:System.Runtime.InteropServices.GCHandle.Free" /> method to free the allocated handle as soon as possible.</summary>
		// Token: 0x0400172D RID: 5933
		[Token(Token = "0x400172D")]
		Pinned
	}
}
