using System;
using Cpp2IlInjected;

namespace System.ComponentModel
{
	/// <summary>Provides an interface that supplies dynamic custom type information for an object.</summary>
	// Token: 0x020000E9 RID: 233
	[Token(Token = "0x20000E9")]
	public interface ICustomTypeDescriptor
	{
		/// <summary>Returns a collection of custom attributes for this instance of a component.</summary>
		/// <returns>An <see cref="T:System.ComponentModel.AttributeCollection" /> containing the attributes for this object.</returns>
		// Token: 0x06000501 RID: 1281
		[Token(Token = "0x6000501")]
		[Address(Slot = "0")]
		AttributeCollection GetAttributes();

		/// <summary>Returns a type converter for this instance of a component.</summary>
		/// <returns>A <see cref="T:System.ComponentModel.TypeConverter" /> that is the converter for this object, or <see langword="null" /> if there is no <see cref="T:System.ComponentModel.TypeConverter" /> for this object.</returns>
		// Token: 0x06000502 RID: 1282
		[Token(Token = "0x6000502")]
		[Address(Slot = "1")]
		TypeConverter GetConverter();

		/// <summary>Returns the properties for this instance of a component.</summary>
		/// <returns>A <see cref="T:System.ComponentModel.PropertyDescriptorCollection" /> that represents the properties for this component instance.</returns>
		// Token: 0x06000503 RID: 1283
		[Token(Token = "0x6000503")]
		[Address(Slot = "2")]
		PropertyDescriptorCollection GetProperties();

		/// <summary>Returns the properties for this instance of a component using the attribute array as a filter.</summary>
		/// <param name="attributes">An array of type <see cref="T:System.Attribute" /> that is used as a filter.</param>
		/// <returns>A <see cref="T:System.ComponentModel.PropertyDescriptorCollection" /> that represents the filtered properties for this component instance.</returns>
		// Token: 0x06000504 RID: 1284
		[Token(Token = "0x6000504")]
		[Address(Slot = "3")]
		PropertyDescriptorCollection GetProperties(Attribute[] attributes);

		/// <summary>Returns an object that contains the property described by the specified property descriptor.</summary>
		/// <param name="pd">A <see cref="T:System.ComponentModel.PropertyDescriptor" /> that represents the property whose owner is to be found.</param>
		/// <returns>An <see cref="T:System.Object" /> that represents the owner of the specified property.</returns>
		// Token: 0x06000505 RID: 1285
		[Token(Token = "0x6000505")]
		[Address(Slot = "4")]
		object GetPropertyOwner(PropertyDescriptor pd);
	}
}
