using System;
using Cpp2IlInjected;

namespace System.Reflection
{
	/// <summary>Specifies flags for method attributes. These flags are defined in the corhdr.h file.</summary>
	// Token: 0x0200021E RID: 542
	[Token(Token = "0x200021E")]
	[Flags]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x6A70", Offset = "0x5E70")]
	[Serializable]
	public enum MethodAttributes
	{
		/// <summary>Retrieves accessibility information.</summary>
		// Token: 0x04000A70 RID: 2672
		[Token(Token = "0x4000A70")]
		MemberAccessMask = 7,
		/// <summary>Indicates that the member cannot be referenced.</summary>
		// Token: 0x04000A71 RID: 2673
		[Token(Token = "0x4000A71")]
		PrivateScope = 0,
		/// <summary>Indicates that the method is accessible only to the current class.</summary>
		// Token: 0x04000A72 RID: 2674
		[Token(Token = "0x4000A72")]
		Private = 1,
		/// <summary>Indicates that the method is accessible to members of this type and its derived types that are in this assembly only.</summary>
		// Token: 0x04000A73 RID: 2675
		[Token(Token = "0x4000A73")]
		FamANDAssem = 2,
		/// <summary>Indicates that the method is accessible to any class of this assembly.</summary>
		// Token: 0x04000A74 RID: 2676
		[Token(Token = "0x4000A74")]
		Assembly = 3,
		/// <summary>Indicates that the method is accessible only to members of this class and its derived classes.</summary>
		// Token: 0x04000A75 RID: 2677
		[Token(Token = "0x4000A75")]
		Family = 4,
		/// <summary>Indicates that the method is accessible to derived classes anywhere, as well as to any class in the assembly.</summary>
		// Token: 0x04000A76 RID: 2678
		[Token(Token = "0x4000A76")]
		FamORAssem = 5,
		/// <summary>Indicates that the method is accessible to any object for which this object is in scope.</summary>
		// Token: 0x04000A77 RID: 2679
		[Token(Token = "0x4000A77")]
		Public = 6,
		/// <summary>Indicates that the method is defined on the type; otherwise, it is defined per instance.</summary>
		// Token: 0x04000A78 RID: 2680
		[Token(Token = "0x4000A78")]
		Static = 16,
		/// <summary>Indicates that the method cannot be overridden.</summary>
		// Token: 0x04000A79 RID: 2681
		[Token(Token = "0x4000A79")]
		Final = 32,
		/// <summary>Indicates that the method is virtual.</summary>
		// Token: 0x04000A7A RID: 2682
		[Token(Token = "0x4000A7A")]
		Virtual = 64,
		/// <summary>Indicates that the method hides by name and signature; otherwise, by name only.</summary>
		// Token: 0x04000A7B RID: 2683
		[Token(Token = "0x4000A7B")]
		HideBySig = 128,
		/// <summary>Indicates that the method can only be overridden when it is also accessible.</summary>
		// Token: 0x04000A7C RID: 2684
		[Token(Token = "0x4000A7C")]
		CheckAccessOnOverride = 512,
		/// <summary>Retrieves vtable attributes.</summary>
		// Token: 0x04000A7D RID: 2685
		[Token(Token = "0x4000A7D")]
		VtableLayoutMask = 256,
		/// <summary>Indicates that the method will reuse an existing slot in the vtable. This is the default behavior.</summary>
		// Token: 0x04000A7E RID: 2686
		[Token(Token = "0x4000A7E")]
		ReuseSlot = 0,
		/// <summary>Indicates that the method always gets a new slot in the vtable.</summary>
		// Token: 0x04000A7F RID: 2687
		[Token(Token = "0x4000A7F")]
		NewSlot = 256,
		/// <summary>Indicates that the class does not provide an implementation of this method.</summary>
		// Token: 0x04000A80 RID: 2688
		[Token(Token = "0x4000A80")]
		Abstract = 1024,
		/// <summary>Indicates that the method is special. The name describes how this method is special.</summary>
		// Token: 0x04000A81 RID: 2689
		[Token(Token = "0x4000A81")]
		SpecialName = 2048,
		/// <summary>Indicates that the method implementation is forwarded through PInvoke (Platform Invocation Services).</summary>
		// Token: 0x04000A82 RID: 2690
		[Token(Token = "0x4000A82")]
		PinvokeImpl = 8192,
		/// <summary>Indicates that the managed method is exported by thunk to unmanaged code.</summary>
		// Token: 0x04000A83 RID: 2691
		[Token(Token = "0x4000A83")]
		UnmanagedExport = 8,
		/// <summary>Indicates that the common language runtime checks the name encoding.</summary>
		// Token: 0x04000A84 RID: 2692
		[Token(Token = "0x4000A84")]
		RTSpecialName = 4096,
		/// <summary>Indicates a reserved flag for runtime use only.</summary>
		// Token: 0x04000A85 RID: 2693
		[Token(Token = "0x4000A85")]
		ReservedMask = 53248,
		/// <summary>Indicates that the method has security associated with it. Reserved flag for runtime use only.</summary>
		// Token: 0x04000A86 RID: 2694
		[Token(Token = "0x4000A86")]
		HasSecurity = 16384,
		/// <summary>Indicates that the method calls another method containing security code. Reserved flag for runtime use only.</summary>
		// Token: 0x04000A87 RID: 2695
		[Token(Token = "0x4000A87")]
		RequireSecObject = 32768
	}
}
