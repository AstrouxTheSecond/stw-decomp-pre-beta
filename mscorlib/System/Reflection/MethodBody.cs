using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;

namespace System.Reflection
{
	/// <summary>Provides access to the metadata and MSIL for the body of a method.</summary>
	// Token: 0x0200023E RID: 574
	[Token(Token = "0x200023E")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[StructLayout(0)]
	public class MethodBody
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Reflection.MethodBody" /> class.</summary>
		// Token: 0x060013E9 RID: 5097 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60013E9")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		protected MethodBody()
		{
		}

		/// <summary>Returns the MSIL for the method body, as an array of bytes.</summary>
		/// <returns>An array of type <see cref="T:System.Byte" /> that contains the MSIL for the method body.</returns>
		// Token: 0x060013EA RID: 5098 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60013EA")]
		[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0", Slot = "4")]
		public virtual byte[] GetILAsByteArray()
		{
			return null;
		}

		// Token: 0x04000B0D RID: 2829
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000B0D")]
		private ExceptionHandlingClause[] clauses;

		// Token: 0x04000B0E RID: 2830
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000B0E")]
		private LocalVariableInfo[] locals;

		// Token: 0x04000B0F RID: 2831
		[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000B0F")]
		private byte[] il;

		// Token: 0x04000B10 RID: 2832
		[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000B10")]
		private bool init_locals;

		// Token: 0x04000B11 RID: 2833
		[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000B11")]
		private int sig_token;

		// Token: 0x04000B12 RID: 2834
		[Cpp2IlInjected.FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000B12")]
		private int max_stack;
	}
}
