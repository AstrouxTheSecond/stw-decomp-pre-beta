using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;

namespace System.Reflection
{
	/// <summary>Represents a clause in a structured exception-handling block.</summary>
	// Token: 0x0200023B RID: 571
	[Token(Token = "0x200023B")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[StructLayout(0)]
	public class ExceptionHandlingClause
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Reflection.ExceptionHandlingClause" /> class.</summary>
		// Token: 0x060013CB RID: 5067 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60013CB")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		protected ExceptionHandlingClause()
		{
		}

		/// <summary>A string representation of the exception-handling clause.</summary>
		/// <returns>A string that lists appropriate property values for the filter clause type.</returns>
		// Token: 0x060013CC RID: 5068 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60013CC")]
		[Address(RVA = "0xAFF4B0", Offset = "0xAFE8B0", VA = "0x10AFF4B0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x04000B03 RID: 2819
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000B03")]
		internal Type catch_type;

		// Token: 0x04000B04 RID: 2820
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000B04")]
		internal int filter_offset;

		// Token: 0x04000B05 RID: 2821
		[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000B05")]
		internal ExceptionHandlingClauseOptions flags;

		// Token: 0x04000B06 RID: 2822
		[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000B06")]
		internal int try_offset;

		// Token: 0x04000B07 RID: 2823
		[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000B07")]
		internal int try_length;

		// Token: 0x04000B08 RID: 2824
		[Cpp2IlInjected.FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000B08")]
		internal int handler_offset;

		// Token: 0x04000B09 RID: 2825
		[Cpp2IlInjected.FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000B09")]
		internal int handler_length;
	}
}
