using System;
using Cpp2IlInjected;

namespace System.ComponentModel
{
	/// <summary>Provides a simple default implementation of the <see cref="T:System.ComponentModel.ICustomTypeDescriptor" /> interface.</summary>
	// Token: 0x020000CA RID: 202
	[Token(Token = "0x20000CA")]
	public abstract class CustomTypeDescriptor : ICustomTypeDescriptor
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.CustomTypeDescriptor" /> class.</summary>
		// Token: 0x0600046F RID: 1135 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600046F")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		protected CustomTypeDescriptor()
		{
		}

		/// <summary>Returns a collection of custom attributes for the type represented by this type descriptor.</summary>
		/// <returns>An <see cref="T:System.ComponentModel.AttributeCollection" /> containing the attributes for the type. The default is <see cref="F:System.ComponentModel.AttributeCollection.Empty" />.</returns>
		// Token: 0x06000470 RID: 1136 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000470")]
		[Address(RVA = "0x79DB70", Offset = "0x79CF70", VA = "0x1079DB70", Slot = "9")]
		public virtual AttributeCollection GetAttributes()
		{
			return null;
		}

		/// <summary>Returns a type converter for the type represented by this type descriptor.</summary>
		/// <returns>A <see cref="T:System.ComponentModel.TypeConverter" /> for the type represented by this type descriptor. The default is a newly created <see cref="T:System.ComponentModel.TypeConverter" />.</returns>
		// Token: 0x06000471 RID: 1137 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000471")]
		[Address(RVA = "0x79DC30", Offset = "0x79D030", VA = "0x1079DC30", Slot = "10")]
		public virtual TypeConverter GetConverter()
		{
			return null;
		}

		/// <summary>Returns a collection of property descriptors for the object represented by this type descriptor.</summary>
		/// <returns>A <see cref="T:System.ComponentModel.PropertyDescriptorCollection" /> containing the property descriptions for the object represented by this type descriptor. The default is <see cref="F:System.ComponentModel.PropertyDescriptorCollection.Empty" />.</returns>
		// Token: 0x06000472 RID: 1138 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000472")]
		[Address(RVA = "0x79DCE0", Offset = "0x79D0E0", VA = "0x1079DCE0", Slot = "11")]
		public virtual PropertyDescriptorCollection GetProperties()
		{
			return null;
		}

		/// <summary>Returns a filtered collection of property descriptors for the object represented by this type descriptor.</summary>
		/// <param name="attributes">An array of attributes to use as a filter. This can be <see langword="null" />.</param>
		/// <returns>A <see cref="T:System.ComponentModel.PropertyDescriptorCollection" /> containing the property descriptions for the object represented by this type descriptor. The default is <see cref="F:System.ComponentModel.PropertyDescriptorCollection.Empty" />.</returns>
		// Token: 0x06000473 RID: 1139 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000473")]
		[Address(RVA = "0x79DDA0", Offset = "0x79D1A0", VA = "0x1079DDA0", Slot = "12")]
		public virtual PropertyDescriptorCollection GetProperties(Attribute[] attributes)
		{
			return null;
		}

		/// <summary>Returns an object that contains the property described by the specified property descriptor.</summary>
		/// <param name="pd">The property descriptor for which to retrieve the owning object.</param>
		/// <returns>An <see cref="T:System.Object" /> that owns the given property specified by the type descriptor. The default is <see langword="null" />.</returns>
		// Token: 0x06000474 RID: 1140 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000474")]
		[Address(RVA = "0x79DE60", Offset = "0x79D260", VA = "0x1079DE60", Slot = "13")]
		public virtual object GetPropertyOwner(PropertyDescriptor pd)
		{
			return null;
		}

		// Token: 0x04000345 RID: 837
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000345")]
		private ICustomTypeDescriptor _parent;
	}
}
