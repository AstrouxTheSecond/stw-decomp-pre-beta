using System;
using Cpp2IlInjected;

namespace System.ComponentModel
{
	/// <summary>Specifies the class used to implement design-time services for a component.</summary>
	// Token: 0x020000D4 RID: 212
	[Token(Token = "0x20000D4")]
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Interface)]
	public sealed class DesignerAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.DesignerAttribute" /> class, using the name of the designer class and the base class for the designer.</summary>
		/// <param name="designerTypeName">The concatenation of the fully qualified name of the type that provides design-time services for the component this attribute is bound to, and the name of the assembly this type resides in.</param>
		/// <param name="designerBaseType">A <see cref="T:System.Type" /> that represents the base class to associate with the <paramref name="designerTypeName" />.</param>
		// Token: 0x060004A3 RID: 1187 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60004A3")]
		[Address(RVA = "0x79EEB0", Offset = "0x79E2B0", VA = "0x1079EEB0")]
		public DesignerAttribute(string designerTypeName, Type designerBaseType)
		{
		}

		/// <summary>Gets a unique ID for this attribute type.</summary>
		/// <returns>A unique ID for this attribute type.</returns>
		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x060004A4 RID: 1188 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000A3")]
		public override object TypeId
		{
			[Token(Token = "0x60004A4")]
			[Address(RVA = "0x79EF50", Offset = "0x79E350", VA = "0x1079EF50", Slot = "4")]
			get
			{
				return null;
			}
		}

		/// <summary>Returns whether the value of the given object is equal to the current <see cref="T:System.ComponentModel.DesignerAttribute" />.</summary>
		/// <param name="obj">The object to test the value equality of.</param>
		/// <returns>
		///   <see langword="true" /> if the value of the given object is equal to that of the current; otherwise, <see langword="false" />.</returns>
		// Token: 0x060004A5 RID: 1189 RVA: 0x00003E58 File Offset: 0x00002058
		[Token(Token = "0x60004A5")]
		[Address(RVA = "0x79EDE0", Offset = "0x79E1E0", VA = "0x1079EDE0", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x060004A6 RID: 1190 RVA: 0x00003E70 File Offset: 0x00002070
		[Token(Token = "0x60004A6")]
		[Address(RVA = "0x79EE60", Offset = "0x79E260", VA = "0x1079EE60", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x04000354 RID: 852
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000354")]
		private readonly string designerTypeName;

		// Token: 0x04000355 RID: 853
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000355")]
		private readonly string designerBaseTypeName;

		// Token: 0x04000356 RID: 854
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000356")]
		private string typeId;
	}
}
