using System;
using Cpp2IlInjected;

namespace System.ComponentModel
{
	/// <summary>Specifies that the designer for a class belongs to a certain category.</summary>
	// Token: 0x020000D5 RID: 213
	[Token(Token = "0x20000D5")]
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class DesignerCategoryAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.DesignerCategoryAttribute" /> class with an empty string ("").</summary>
		// Token: 0x060004A7 RID: 1191 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60004A7")]
		[Address(RVA = "0x79F1A0", Offset = "0x79E5A0", VA = "0x1079F1A0")]
		public DesignerCategoryAttribute()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.DesignerCategoryAttribute" /> class with the given category name.</summary>
		/// <param name="category">The name of the category.</param>
		// Token: 0x060004A8 RID: 1192 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60004A8")]
		[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
		public DesignerCategoryAttribute(string category)
		{
		}

		/// <summary>Gets the name of the category.</summary>
		/// <returns>The name of the category.</returns>
		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x060004A9 RID: 1193 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000A4")]
		public string Category
		{
			[Token(Token = "0x60004A9")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets a unique identifier for this attribute.</summary>
		/// <returns>An <see cref="T:System.Object" /> that is a unique identifier for the attribute.</returns>
		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x060004AA RID: 1194 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000A5")]
		public override object TypeId
		{
			[Token(Token = "0x60004AA")]
			[Address(RVA = "0x79F1E0", Offset = "0x79E5E0", VA = "0x1079F1E0", Slot = "4")]
			get
			{
				return null;
			}
		}

		/// <summary>Returns whether the value of the given object is equal to the current <see cref="T:System.ComponentModel.DesignOnlyAttribute" />.</summary>
		/// <param name="obj">The object to test the value equality of.</param>
		/// <returns>
		///   <see langword="true" /> if the value of the given object is equal to that of the current; otherwise, <see langword="false" />.</returns>
		// Token: 0x060004AB RID: 1195 RVA: 0x00003E88 File Offset: 0x00002088
		[Token(Token = "0x60004AB")]
		[Address(RVA = "0x79EFD0", Offset = "0x79E3D0", VA = "0x1079EFD0", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x060004AC RID: 1196 RVA: 0x00003EA0 File Offset: 0x000020A0
		[Token(Token = "0x60004AC")]
		[Address(RVA = "0x34A0A0", Offset = "0x3494A0", VA = "0x1034A0A0", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>Determines if this attribute is the default.</summary>
		/// <returns>
		///   <see langword="true" /> if the attribute is the default value for this attribute class; otherwise, <see langword="false" />.</returns>
		// Token: 0x060004AD RID: 1197 RVA: 0x00003EB8 File Offset: 0x000020B8
		[Token(Token = "0x60004AD")]
		[Address(RVA = "0x79F030", Offset = "0x79E430", VA = "0x1079F030", Slot = "6")]
		public override bool IsDefaultAttribute()
		{
			return default(bool);
		}

		// Token: 0x060004AE RID: 1198 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60004AE")]
		[Address(RVA = "0x79F0A0", Offset = "0x79E4A0", VA = "0x1079F0A0")]
		static DesignerCategoryAttribute()
		{
		}

		// Token: 0x04000357 RID: 855
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000357")]
		private string category;

		// Token: 0x04000358 RID: 856
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000358")]
		private string typeId;

		/// <summary>Specifies that a component marked with this category use a component designer. This field is read-only.</summary>
		// Token: 0x04000359 RID: 857
		[Token(Token = "0x4000359")]
		public static readonly DesignerCategoryAttribute Component;

		/// <summary>Specifies that a component marked with this category cannot use a visual designer. This <see langword="static" /> field is read-only.</summary>
		// Token: 0x0400035A RID: 858
		[Token(Token = "0x400035A")]
		public static readonly DesignerCategoryAttribute Default;

		/// <summary>Specifies that a component marked with this category use a form designer. This <see langword="static" /> field is read-only.</summary>
		// Token: 0x0400035B RID: 859
		[Token(Token = "0x400035B")]
		public static readonly DesignerCategoryAttribute Form;

		/// <summary>Specifies that a component marked with this category use a generic designer. This <see langword="static" /> field is read-only.</summary>
		// Token: 0x0400035C RID: 860
		[Token(Token = "0x400035C")]
		public static readonly DesignerCategoryAttribute Generic;
	}
}
