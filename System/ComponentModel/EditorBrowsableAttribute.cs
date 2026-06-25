using System;
using Cpp2IlInjected;

namespace System.ComponentModel
{
	/// <summary>Specifies that a property or method is viewable in an editor. This class cannot be inherited.</summary>
	// Token: 0x020000DA RID: 218
	[Token(Token = "0x20000DA")]
	public sealed class EditorBrowsableAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.EditorBrowsableAttribute" /> class with an <see cref="T:System.ComponentModel.EditorBrowsableState" />.</summary>
		/// <param name="state">The <see cref="T:System.ComponentModel.EditorBrowsableState" /> to set <see cref="P:System.ComponentModel.EditorBrowsableAttribute.State" /> to.</param>
		// Token: 0x060004C3 RID: 1219 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60004C3")]
		[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
		public EditorBrowsableAttribute(EditorBrowsableState state)
		{
		}

		/// <summary>Returns whether the value of the given object is equal to the current <see cref="T:System.ComponentModel.EditorBrowsableAttribute" />.</summary>
		/// <param name="obj">The object to test the value equality of.</param>
		/// <returns>
		///   <see langword="true" /> if the value of the given object is equal to that of the current; otherwise, <see langword="false" />.</returns>
		// Token: 0x060004C4 RID: 1220 RVA: 0x00003F90 File Offset: 0x00002190
		[Token(Token = "0x60004C4")]
		[Address(RVA = "0x79F7B0", Offset = "0x79EBB0", VA = "0x1079F7B0", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x060004C5 RID: 1221 RVA: 0x00003FA8 File Offset: 0x000021A8
		[Token(Token = "0x60004C5")]
		[Address(RVA = "0x79E430", Offset = "0x79D830", VA = "0x1079E430", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x04000368 RID: 872
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000368")]
		private EditorBrowsableState browsableState;
	}
}
