using System;
using Cpp2IlInjected;

namespace System.ComponentModel
{
	/// <summary>Specifies the type of persistence to use when serializing a property on a component at design time.</summary>
	// Token: 0x020000D7 RID: 215
	[Token(Token = "0x20000D7")]
	public sealed class DesignerSerializationVisibilityAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.DesignerSerializationVisibilityAttribute" /> class using the specified <see cref="T:System.ComponentModel.DesignerSerializationVisibility" /> value.</summary>
		/// <param name="visibility">One of the <see cref="T:System.ComponentModel.DesignerSerializationVisibility" /> values.</param>
		// Token: 0x060004AF RID: 1199 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60004AF")]
		[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
		public DesignerSerializationVisibilityAttribute(DesignerSerializationVisibility visibility)
		{
		}

		/// <summary>Gets a value indicating the basic serialization mode a serializer should use when determining whether and how to persist the value of a property.</summary>
		/// <returns>One of the <see cref="T:System.ComponentModel.DesignerSerializationVisibility" /> values. The default is <see cref="F:System.ComponentModel.DesignerSerializationVisibility.Visible" />.</returns>
		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x060004B0 RID: 1200 RVA: 0x00003ED0 File Offset: 0x000020D0
		[Token(Token = "0x170000A6")]
		public DesignerSerializationVisibility Visibility
		{
			[Token(Token = "0x60004B0")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return DesignerSerializationVisibility.Hidden;
			}
		}

		/// <summary>Indicates whether this instance and a specified object are equal.</summary>
		/// <param name="obj">Another object to compare to.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="obj" /> is equal to this instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x060004B1 RID: 1201 RVA: 0x00003EE8 File Offset: 0x000020E8
		[Token(Token = "0x60004B1")]
		[Address(RVA = "0x79F230", Offset = "0x79E630", VA = "0x1079F230", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		/// <summary>Returns the hash code for this object.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x060004B2 RID: 1202 RVA: 0x00003F00 File Offset: 0x00002100
		[Token(Token = "0x60004B2")]
		[Address(RVA = "0x79E430", Offset = "0x79D830", VA = "0x1079E430", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>Gets a value indicating whether the current value of the attribute is the default value for the attribute.</summary>
		/// <returns>
		///   <see langword="true" /> if the attribute is set to the default value; otherwise, <see langword="false" />.</returns>
		// Token: 0x060004B3 RID: 1203 RVA: 0x00003F18 File Offset: 0x00002118
		[Token(Token = "0x60004B3")]
		[Address(RVA = "0x79F290", Offset = "0x79E690", VA = "0x1079F290", Slot = "6")]
		public override bool IsDefaultAttribute()
		{
			return default(bool);
		}

		// Token: 0x060004B4 RID: 1204 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60004B4")]
		[Address(RVA = "0x79F300", Offset = "0x79E700", VA = "0x1079F300")]
		static DesignerSerializationVisibilityAttribute()
		{
		}

		/// <summary>Specifies that a serializer should serialize the contents of the property, rather than the property itself. This field is read-only.</summary>
		// Token: 0x04000361 RID: 865
		[Token(Token = "0x4000361")]
		public static readonly DesignerSerializationVisibilityAttribute Content;

		/// <summary>Specifies that a serializer should not serialize the value of the property. This <see langword="static" /> field is read-only.</summary>
		// Token: 0x04000362 RID: 866
		[Token(Token = "0x4000362")]
		public static readonly DesignerSerializationVisibilityAttribute Hidden;

		/// <summary>Specifies that a serializer should be allowed to serialize the value of the property. This <see langword="static" /> field is read-only.</summary>
		// Token: 0x04000363 RID: 867
		[Token(Token = "0x4000363")]
		public static readonly DesignerSerializationVisibilityAttribute Visible;

		/// <summary>Specifies the default value, which is <see cref="F:System.ComponentModel.DesignerSerializationVisibilityAttribute.Visible" />, that is, a visual designer uses default rules to generate the value of a property. This <see langword="static" /> field is read-only.</summary>
		// Token: 0x04000364 RID: 868
		[Token(Token = "0x4000364")]
		public static readonly DesignerSerializationVisibilityAttribute Default;

		// Token: 0x04000365 RID: 869
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000365")]
		private DesignerSerializationVisibility visibility;
	}
}
