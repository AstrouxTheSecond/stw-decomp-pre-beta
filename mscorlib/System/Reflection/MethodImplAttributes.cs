using System;
using Cpp2IlInjected;

namespace System.Reflection
{
	/// <summary>Specifies flags for the attributes of a method implementation.</summary>
	// Token: 0x02000221 RID: 545
	[Token(Token = "0x2000221")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public enum MethodImplAttributes
	{
		/// <summary>Specifies flags about code type.</summary>
		// Token: 0x04000A8E RID: 2702
		[Token(Token = "0x4000A8E")]
		CodeTypeMask = 3,
		/// <summary>Specifies that the method implementation is in Microsoft intermediate language (MSIL).</summary>
		// Token: 0x04000A8F RID: 2703
		[Token(Token = "0x4000A8F")]
		IL = 0,
		/// <summary>Specifies that the method implementation is native.</summary>
		// Token: 0x04000A90 RID: 2704
		[Token(Token = "0x4000A90")]
		Native,
		/// <summary>Specifies that the method implementation is in Optimized Intermediate Language (OPTIL).</summary>
		// Token: 0x04000A91 RID: 2705
		[Token(Token = "0x4000A91")]
		OPTIL,
		/// <summary>Specifies that the method implementation is provided by the runtime.</summary>
		// Token: 0x04000A92 RID: 2706
		[Token(Token = "0x4000A92")]
		Runtime,
		/// <summary>Specifies whether the method is implemented in managed or unmanaged code.</summary>
		// Token: 0x04000A93 RID: 2707
		[Token(Token = "0x4000A93")]
		ManagedMask,
		/// <summary>Specifies that the method is implemented in unmanaged code.</summary>
		// Token: 0x04000A94 RID: 2708
		[Token(Token = "0x4000A94")]
		Unmanaged = 4,
		/// <summary>Specifies that the method is implemented in managed code.</summary>
		// Token: 0x04000A95 RID: 2709
		[Token(Token = "0x4000A95")]
		Managed = 0,
		/// <summary>Specifies that the method is not defined.</summary>
		// Token: 0x04000A96 RID: 2710
		[Token(Token = "0x4000A96")]
		ForwardRef = 16,
		/// <summary>Specifies that the method signature is exported exactly as declared.</summary>
		// Token: 0x04000A97 RID: 2711
		[Token(Token = "0x4000A97")]
		PreserveSig = 128,
		/// <summary>Specifies an internal call.</summary>
		// Token: 0x04000A98 RID: 2712
		[Token(Token = "0x4000A98")]
		InternalCall = 4096,
		/// <summary>Specifies that the method is single-threaded through the body. Static methods (<see langword="Shared" /> in Visual Basic) lock on the type, whereas instance methods lock on the instance. You can also use the C# lock statement or the Visual Basic SyncLock statement for this purpose.</summary>
		// Token: 0x04000A99 RID: 2713
		[Token(Token = "0x4000A99")]
		Synchronized = 32,
		/// <summary>Specifies that the method cannot be inlined.</summary>
		// Token: 0x04000A9A RID: 2714
		[Token(Token = "0x4000A9A")]
		NoInlining = 8,
		/// <summary>Specifies that the method should be inlined wherever possible.</summary>
		// Token: 0x04000A9B RID: 2715
		[Token(Token = "0x4000A9B")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2A10", Offset = "0x1E10")]
		AggressiveInlining = 256,
		/// <summary>Specifies that the method is not optimized by the just-in-time (JIT) compiler or by native code generation (see Ngen.exe) when debugging possible code generation problems.</summary>
		// Token: 0x04000A9C RID: 2716
		[Token(Token = "0x4000A9C")]
		NoOptimization = 64,
		/// <summary>Specifies a range check value.</summary>
		// Token: 0x04000A9D RID: 2717
		[Token(Token = "0x4000A9D")]
		MaxMethodImplVal = 65535
	}
}
