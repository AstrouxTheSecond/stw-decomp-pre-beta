using System;
using Cpp2IlInjected;

namespace System.Runtime.InteropServices
{
	/// <summary>Indicates the physical position of fields within the unmanaged representation of a class or structure.</summary>
	// Token: 0x02000526 RID: 1318
	[Token(Token = "0x2000526")]
	[AttributeUsage(AttributeTargets.Field)]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x29530", Offset = "0x28930")]
	public sealed class FieldOffsetAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.InteropServices.FieldOffsetAttribute" /> class with the offset in the structure to the beginning of the field.</summary>
		/// <param name="offset">The offset in bytes from the beginning of the structure to the beginning of the field.</param>
		// Token: 0x060026EF RID: 9967 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60026EF")]
		[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
		public FieldOffsetAttribute(int offset)
		{
		}

		// Token: 0x04001711 RID: 5905
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001711")]
		internal int _val;
	}
}
