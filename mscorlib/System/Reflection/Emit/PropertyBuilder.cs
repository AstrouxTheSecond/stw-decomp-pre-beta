using System;
using System.Globalization;
using Cpp2IlInjected;

namespace System.Reflection.Emit
{
	/// <summary>Defines the properties for a type.</summary>
	// Token: 0x02000267 RID: 615
	[Token(Token = "0x2000267")]
	public abstract class PropertyBuilder : PropertyInfo
	{
		/// <summary>Gets the attributes for this property.</summary>
		/// <returns>Attributes of this property.</returns>
		// Token: 0x1700027E RID: 638
		// (get) Token: 0x06001571 RID: 5489 RVA: 0x0000F498 File Offset: 0x0000D698
		[Token(Token = "0x1700027E")]
		public override PropertyAttributes Attributes
		{
			[Token(Token = "0x6001571")]
			[Address(RVA = "0xB0AC40", Offset = "0xB0A040", VA = "0x10B0AC40", Slot = "17")]
			get
			{
				return PropertyAttributes.None;
			}
		}

		/// <summary>Gets a value indicating whether the property can be read.</summary>
		/// <returns>
		///   <see langword="true" /> if this property can be read; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700027F RID: 639
		// (get) Token: 0x06001572 RID: 5490 RVA: 0x0000F4B0 File Offset: 0x0000D6B0
		[Token(Token = "0x1700027F")]
		public override bool CanRead
		{
			[Token(Token = "0x6001572")]
			[Address(RVA = "0xB0AC90", Offset = "0xB0A090", VA = "0x10B0AC90", Slot = "18")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value indicating whether the property can be written to.</summary>
		/// <returns>
		///   <see langword="true" /> if this property can be written to; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000280 RID: 640
		// (get) Token: 0x06001573 RID: 5491 RVA: 0x0000F4C8 File Offset: 0x0000D6C8
		[Token(Token = "0x17000280")]
		public override bool CanWrite
		{
			[Token(Token = "0x6001573")]
			[Address(RVA = "0xB0ACE0", Offset = "0xB0A0E0", VA = "0x10B0ACE0", Slot = "19")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets the class that declares this member.</summary>
		/// <returns>The <see langword="Type" /> object for the class that declares this member.</returns>
		// Token: 0x17000281 RID: 641
		// (get) Token: 0x06001574 RID: 5492 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000281")]
		public override Type DeclaringType
		{
			[Token(Token = "0x6001574")]
			[Address(RVA = "0xB0AD30", Offset = "0xB0A130", VA = "0x10B0AD30", Slot = "9")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the name of this member.</summary>
		/// <returns>A <see cref="T:System.String" /> containing the name of this member.</returns>
		// Token: 0x17000282 RID: 642
		// (get) Token: 0x06001575 RID: 5493 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000282")]
		public override string Name
		{
			[Token(Token = "0x6001575")]
			[Address(RVA = "0xB0AD80", Offset = "0xB0A180", VA = "0x10B0AD80", Slot = "8")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the type of the field of this property.</summary>
		/// <returns>The type of this property.</returns>
		// Token: 0x17000283 RID: 643
		// (get) Token: 0x06001576 RID: 5494 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000283")]
		public override Type PropertyType
		{
			[Token(Token = "0x6001576")]
			[Address(RVA = "0xB0ADD0", Offset = "0xB0A1D0", VA = "0x10B0ADD0", Slot = "20")]
			get
			{
				return null;
			}
		}

		/// <summary>Returns an array of all the index parameters for the property.</summary>
		/// <returns>An array of type <see langword="ParameterInfo" /> containing the parameters for the indexes.</returns>
		/// <exception cref="T:System.NotSupportedException">This method is not supported.</exception>
		// Token: 0x06001577 RID: 5495 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001577")]
		[Address(RVA = "0xB0AB30", Offset = "0xB09F30", VA = "0x10B0AB30", Slot = "24")]
		public override ParameterInfo[] GetIndexParameters()
		{
			return null;
		}

		/// <summary>Gets the class object that was used to obtain this instance of <see langword="MemberInfo" />.</summary>
		/// <returns>The <see langword="Type" /> object through which this <see langword="MemberInfo" /> object was obtained.</returns>
		// Token: 0x17000284 RID: 644
		// (get) Token: 0x06001578 RID: 5496 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000284")]
		public override Type ReflectedType
		{
			[Token(Token = "0x6001578")]
			[Address(RVA = "0xB0AE20", Offset = "0xB0A220", VA = "0x10B0AE20", Slot = "10")]
			get
			{
				return null;
			}
		}

		/// <summary>Returns an array of the public and non-public <see langword="get" /> and <see langword="set" /> accessors on this property.</summary>
		/// <param name="nonPublic">Indicates whether non-public methods should be returned in the <see langword="MethodInfo" /> array. <see langword="true" /> if non-public methods are to be included; otherwise, <see langword="false" />.</param>
		/// <returns>An array of type <see langword="MethodInfo" /> containing the matching public or non-public accessors, or an empty array if matching accessors do not exist on this property.</returns>
		/// <exception cref="T:System.NotSupportedException">This method is not supported.</exception>
		// Token: 0x06001579 RID: 5497 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001579")]
		[Address(RVA = "0xB0AA70", Offset = "0xB09E70", VA = "0x10B0AA70", Slot = "21")]
		public override MethodInfo[] GetAccessors(bool nonPublic)
		{
			return null;
		}

		/// <summary>Returns an array of all the custom attributes for this property.</summary>
		/// <param name="inherit">If <see langword="true" />, walks up this property's inheritance chain to find the custom attributes</param>
		/// <returns>An array of all the custom attributes.</returns>
		/// <exception cref="T:System.NotSupportedException">This method is not supported.</exception>
		// Token: 0x0600157A RID: 5498 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600157A")]
		[Address(RVA = "0xB0AAA0", Offset = "0xB09EA0", VA = "0x10B0AAA0", Slot = "11")]
		public override object[] GetCustomAttributes(bool inherit)
		{
			return null;
		}

		/// <summary>Returns an array of custom attributes identified by <see cref="T:System.Type" />.</summary>
		/// <param name="attributeType">An array of custom attributes identified by type.</param>
		/// <param name="inherit">If <see langword="true" />, walks up this property's inheritance chain to find the custom attributes.</param>
		/// <returns>An array of custom attributes defined on this reflected member, or <see langword="null" /> if no attributes are defined on this member.</returns>
		/// <exception cref="T:System.NotSupportedException">This method is not supported.</exception>
		// Token: 0x0600157B RID: 5499 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600157B")]
		[Address(RVA = "0xB0AAD0", Offset = "0xB09ED0", VA = "0x10B0AAD0", Slot = "12")]
		public override object[] GetCustomAttributes(Type attributeType, bool inherit)
		{
			return null;
		}

		/// <summary>Returns the public and non-public get accessor for this property.</summary>
		/// <param name="nonPublic">Indicates whether non-public get accessors should be returned. <see langword="true" /> if non-public methods are to be included; otherwise, <see langword="false" />.</param>
		/// <returns>A <see langword="MethodInfo" /> object representing the get accessor for this property, if <paramref name="nonPublic" /> is <see langword="true" />. Returns <see langword="null" /> if <paramref name="nonPublic" /> is <see langword="false" /> and the get accessor is non-public, or if <paramref name="nonPublic" /> is <see langword="true" /> but no get accessors exist.</returns>
		// Token: 0x0600157C RID: 5500 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600157C")]
		[Address(RVA = "0xB0AB00", Offset = "0xB09F00", VA = "0x10B0AB00", Slot = "23")]
		public override MethodInfo GetGetMethod(bool nonPublic)
		{
			return null;
		}

		/// <summary>Returns the set accessor for this property.</summary>
		/// <param name="nonPublic">Indicates whether the accessor should be returned if it is non-public. <see langword="true" /> if non-public methods are to be included; otherwise, <see langword="false" />.</param>
		/// <returns>The property's <see langword="Set" /> method, or <see langword="null" />, as shown in the following table.  
		///   Value  
		///
		///   Condition  
		///
		///   A <see cref="T:System.Reflection.MethodInfo" /> object representing the Set method for this property.  
		///
		///   The set accessor is public.  
		///
		///  <paramref name="nonPublic" /> is true and non-public methods can be returned.  
		///
		///   null  
		///
		///  <paramref name="nonPublic" /> is true, but the property is read-only.  
		///
		///  <paramref name="nonPublic" /> is false and the set accessor is non-public.</returns>
		// Token: 0x0600157D RID: 5501 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600157D")]
		[Address(RVA = "0xB0AB80", Offset = "0xB09F80", VA = "0x10B0AB80", Slot = "26")]
		public override MethodInfo GetSetMethod(bool nonPublic)
		{
			return null;
		}

		/// <summary>Gets the value of a property having the specified binding, index, and <see langword="CultureInfo" />.</summary>
		/// <param name="obj">The object whose property value will be returned.</param>
		/// <param name="invokeAttr">The invocation attribute. This must be a bit flag from <see langword="BindingFlags" /> : <see langword="InvokeMethod" />, <see langword="CreateInstance" />, <see langword="Static" />, <see langword="GetField" />, <see langword="SetField" />, <see langword="GetProperty" />, or <see langword="SetProperty" />. A suitable invocation attribute must be specified. If a static member is to be invoked, the <see langword="Static" /> flag of <see langword="BindingFlags" /> must be set.</param>
		/// <param name="binder">An object that enables the binding, coercion of argument types, invocation of members, and retrieval of <see langword="MemberInfo" /> objects using reflection. If <paramref name="binder" /> is <see langword="null" />, the default binder is used.</param>
		/// <param name="index">Optional index values for indexed properties. This value should be <see langword="null" /> for non-indexed properties.</param>
		/// <param name="culture">The <see langword="CultureInfo" /> object that represents the culture for which the resource is to be localized. Note that if the resource is not localized for this culture, the <see langword="CultureInfo.Parent" /> method will be called successively in search of a match. If this value is <see langword="null" />, the <see langword="CultureInfo" /> is obtained from the <see langword="CultureInfo.CurrentUICulture" /> property.</param>
		/// <returns>The property value for <paramref name="obj" />.</returns>
		/// <exception cref="T:System.NotSupportedException">This method is not supported.</exception>
		// Token: 0x0600157E RID: 5502 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600157E")]
		[Address(RVA = "0xB0ABB0", Offset = "0xB09FB0", VA = "0x10B0ABB0", Slot = "28")]
		public override object GetValue(object obj, BindingFlags invokeAttr, Binder binder, object[] index, CultureInfo culture)
		{
			return null;
		}

		/// <summary>Indicates whether one or more instance of <paramref name="attributeType" /> is defined on this property.</summary>
		/// <param name="attributeType">The <see langword="Type" /> object to which the custom attributes are applied.</param>
		/// <param name="inherit">Specifies whether to walk up this property's inheritance chain to find the custom attributes.</param>
		/// <returns>
		///   <see langword="true" /> if one or more instance of <paramref name="attributeType" /> is defined on this property; otherwise <see langword="false" />.</returns>
		/// <exception cref="T:System.NotSupportedException">This method is not supported.</exception>
		// Token: 0x0600157F RID: 5503 RVA: 0x0000F4E0 File Offset: 0x0000D6E0
		[Token(Token = "0x600157F")]
		[Address(RVA = "0xB0ABE0", Offset = "0xB09FE0", VA = "0x10B0ABE0", Slot = "13")]
		public override bool IsDefined(Type attributeType, bool inherit)
		{
			return default(bool);
		}

		/// <summary>Sets the property value for the given object to the given value.</summary>
		/// <param name="obj">The object whose property value will be returned.</param>
		/// <param name="value">The new value for this property.</param>
		/// <param name="invokeAttr">The invocation attribute. This must be a bit flag from <see langword="BindingFlags" /> : <see langword="InvokeMethod" />, <see langword="CreateInstance" />, <see langword="Static" />, <see langword="GetField" />, <see langword="SetField" />, <see langword="GetProperty" />, or <see langword="SetProperty" />. A suitable invocation attribute must be specified. If a static member is to be invoked, the <see langword="Static" /> flag of <see langword="BindingFlags" /> must be set.</param>
		/// <param name="binder">An object that enables the binding, coercion of argument types, invocation of members, and retrieval of <see langword="MemberInfo" /> objects using reflection. If <paramref name="binder" /> is <see langword="null" />, the default binder is used.</param>
		/// <param name="index">Optional index values for indexed properties. This value should be <see langword="null" /> for non-indexed properties.</param>
		/// <param name="culture">The <see langword="CultureInfo" /> object that represents the culture for which the resource is to be localized. Note that if the resource is not localized for this culture, the <see langword="CultureInfo.Parent" /> method will be called successively in search of a match. If this value is <see langword="null" />, the <see langword="CultureInfo" /> is obtained from the <see langword="CultureInfo.CurrentUICulture" /> property.</param>
		/// <exception cref="T:System.NotSupportedException">This method is not supported.</exception>
		// Token: 0x06001580 RID: 5504 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001580")]
		[Address(RVA = "0xB0AC10", Offset = "0xB0A010", VA = "0x10B0AC10", Slot = "30")]
		public override void SetValue(object obj, object value, BindingFlags invokeAttr, Binder binder, object[] index, CultureInfo culture)
		{
		}
	}
}
