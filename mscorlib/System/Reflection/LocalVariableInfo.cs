using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;

namespace System.Reflection
{
	/// <summary>Discovers the attributes of a local variable and provides access to local variable metadata.</summary>
	// Token: 0x0200023D RID: 573
	[Token(Token = "0x200023D")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[StructLayout(0)]
	public class LocalVariableInfo
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Reflection.LocalVariableInfo" /> class.</summary>
		// Token: 0x060013E7 RID: 5095 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60013E7")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		protected LocalVariableInfo()
		{
		}

		/// <summary>Returns a user-readable string that describes the local variable.</summary>
		/// <returns>A string that displays information about the local variable, including the type name, index, and pinned status.</returns>
		// Token: 0x060013E8 RID: 5096 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60013E8")]
		[Address(RVA = "0xB00950", Offset = "0xAFFD50", VA = "0x10B00950", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x04000B0A RID: 2826
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000B0A")]
		internal Type type;

		// Token: 0x04000B0B RID: 2827
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000B0B")]
		internal bool is_pinned;

		// Token: 0x04000B0C RID: 2828
		[Cpp2IlInjected.FieldOffset(Offset = "0xE")]
		[Token(Token = "0x4000B0C")]
		internal ushort position;
	}
}
