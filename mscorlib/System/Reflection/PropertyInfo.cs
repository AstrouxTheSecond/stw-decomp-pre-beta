using System;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using Cpp2IlInjected;
using Mono;

namespace System.Reflection
{
	/// <summary>Discovers the attributes of a property and provides access to property metadata.</summary>
	// Token: 0x02000259 RID: 601
	[Token(Token = "0x2000259")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0xD7F0", Offset = "0xCBF0")]
	[ComDefaultInterface(typeof(_PropertyInfo))]
	[Attribute(Name = "ClassInterfaceAttribute", RVA = "0xD7F0", Offset = "0xCBF0")]
	[Serializable]
	public abstract class PropertyInfo : MemberInfo, _PropertyInfo
	{
		/// <summary>Gets the attributes for this property.</summary>
		/// <returns>The attributes of this property.</returns>
		// Token: 0x17000259 RID: 601
		// (get) Token: 0x060014F0 RID: 5360
		[Token(Token = "0x17000259")]
		public abstract PropertyAttributes Attributes { [Token(Token = "0x60014F0")] [Address(Slot = "17")] get; }

		/// <summary>Gets a value indicating whether the property can be read.</summary>
		/// <returns>
		///   <see langword="true" /> if this property can be read; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700025A RID: 602
		// (get) Token: 0x060014F1 RID: 5361
		[Token(Token = "0x1700025A")]
		public abstract bool CanRead { [Token(Token = "0x60014F1")] [Address(Slot = "18")] get; }

		/// <summary>Gets a value indicating whether the property can be written to.</summary>
		/// <returns>
		///   <see langword="true" /> if this property can be written to; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700025B RID: 603
		// (get) Token: 0x060014F2 RID: 5362
		[Token(Token = "0x1700025B")]
		public abstract bool CanWrite { [Token(Token = "0x60014F2")] [Address(Slot = "19")] get; }

		/// <summary>Gets a <see cref="T:System.Reflection.MemberTypes" /> value indicating that this member is a property.</summary>
		/// <returns>A <see cref="T:System.Reflection.MemberTypes" /> value indicating that this member is a property.</returns>
		// Token: 0x1700025C RID: 604
		// (get) Token: 0x060014F3 RID: 5363 RVA: 0x0000F198 File Offset: 0x0000D398
		[Token(Token = "0x1700025C")]
		public override MemberTypes MemberType
		{
			[Token(Token = "0x60014F3")]
			[Address(RVA = "0x695FD0", Offset = "0x6953D0", VA = "0x10695FD0", Slot = "7")]
			get
			{
				return (MemberTypes)0;
			}
		}

		/// <summary>Gets the type of this property.</summary>
		/// <returns>The type of this property.</returns>
		// Token: 0x1700025D RID: 605
		// (get) Token: 0x060014F4 RID: 5364
		[Token(Token = "0x1700025D")]
		public abstract Type PropertyType { [Token(Token = "0x60014F4")] [Address(Slot = "20")] get; }

		/// <summary>Initializes a new instance of the <see cref="T:System.Reflection.PropertyInfo" /> class.</summary>
		// Token: 0x060014F5 RID: 5365 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60014F5")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		protected PropertyInfo()
		{
		}

		/// <summary>Returns an array whose elements reflect the public and, if specified, non-public <see langword="get" /> and <see langword="set" /> accessors of the property reflected by the current instance.</summary>
		/// <param name="nonPublic">Indicates whether non-public methods should be returned in the returned array. <see langword="true" /> if non-public methods are to be included; otherwise, <see langword="false" />.</param>
		/// <returns>An array whose elements reflect the <see langword="get" /> and <see langword="set" /> accessors of the property reflected by the current instance. If <paramref name="nonPublic" /> is <see langword="true" />, this array contains public and non-public <see langword="get" /> and <see langword="set" /> accessors. If <paramref name="nonPublic" /> is <see langword="false" />, this array contains only public <see langword="get" /> and <see langword="set" /> accessors. If no accessors with the specified visibility are found, this method returns an array with zero (0) elements.</returns>
		// Token: 0x060014F6 RID: 5366
		[Token(Token = "0x60014F6")]
		[Address(Slot = "21")]
		public abstract MethodInfo[] GetAccessors(bool nonPublic);

		/// <summary>Returns the public <see langword="get" /> accessor for this property.</summary>
		/// <returns>A <see langword="MethodInfo" /> object representing the public <see langword="get" /> accessor for this property, or <see langword="null" /> if the <see langword="get" /> accessor is non-public or does not exist.</returns>
		// Token: 0x060014F7 RID: 5367 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60014F7")]
		[Address(RVA = "0x695D60", Offset = "0x695160", VA = "0x10695D60", Slot = "22")]
		public MethodInfo GetGetMethod()
		{
			return null;
		}

		/// <summary>When overridden in a derived class, returns the public or non-public <see langword="get" /> accessor for this property.</summary>
		/// <param name="nonPublic">Indicates whether a non-public <see langword="get" /> accessor should be returned. <see langword="true" /> if a non-public accessor is to be returned; otherwise, <see langword="false" />.</param>
		/// <returns>A <see langword="MethodInfo" /> object representing the <see langword="get" /> accessor for this property, if <paramref name="nonPublic" /> is <see langword="true" />. Returns <see langword="null" /> if <paramref name="nonPublic" /> is <see langword="false" /> and the <see langword="get" /> accessor is non-public, or if <paramref name="nonPublic" /> is <see langword="true" /> but no <see langword="get" /> accessors exist.</returns>
		/// <exception cref="T:System.Security.SecurityException">The requested method is non-public and the caller does not have <see cref="T:System.Security.Permissions.ReflectionPermission" /> to reflect on this non-public method.</exception>
		// Token: 0x060014F8 RID: 5368
		[Token(Token = "0x60014F8")]
		[Address(Slot = "23")]
		public abstract MethodInfo GetGetMethod(bool nonPublic);

		/// <summary>When overridden in a derived class, returns an array of all the index parameters for the property.</summary>
		/// <returns>An array of type <see langword="ParameterInfo" /> containing the parameters for the indexes. If the property is not indexed, the array has 0 (zero) elements.</returns>
		// Token: 0x060014F9 RID: 5369
		[Token(Token = "0x60014F9")]
		[Address(Slot = "24")]
		public abstract ParameterInfo[] GetIndexParameters();

		/// <summary>Returns the public <see langword="set" /> accessor for this property.</summary>
		/// <returns>The <see langword="MethodInfo" /> object representing the <see langword="Set" /> method for this property if the <see langword="set" /> accessor is public, or <see langword="null" /> if the <see langword="set" /> accessor is not public.</returns>
		// Token: 0x060014FA RID: 5370 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60014FA")]
		[Address(RVA = "0x695EF0", Offset = "0x6952F0", VA = "0x10695EF0", Slot = "25")]
		public MethodInfo GetSetMethod()
		{
			return null;
		}

		/// <summary>When overridden in a derived class, returns the <see langword="set" /> accessor for this property.</summary>
		/// <param name="nonPublic">Indicates whether the accessor should be returned if it is non-public. <see langword="true" /> if a non-public accessor is to be returned; otherwise, <see langword="false" />.</param>
		/// <returns>This property's <see langword="Set" /> method, or <see langword="null" />, as shown in the following table.  
		///   Value  
		///
		///   Condition  
		///
		///   The <see langword="Set" /> method for this property.  
		///
		///   The <see langword="set" /> accessor is public.  
		///
		///  -or-  
		///
		///  <paramref name="nonPublic" /> is <see langword="true" /> and the <see langword="set" /> accessor is non-public.  
		///
		///  <see langword="null" /><paramref name="nonPublic" /> is <see langword="true" />, but the property is read-only.  
		///
		///  -or-  
		///
		///  <paramref name="nonPublic" /> is <see langword="false" /> and the <see langword="set" /> accessor is non-public.  
		///
		///  -or-  
		///
		///  There is no <see langword="set" /> accessor.</returns>
		/// <exception cref="T:System.Security.SecurityException">The requested method is non-public and the caller does not have <see cref="T:System.Security.Permissions.ReflectionPermission" /> to reflect on this non-public method.</exception>
		// Token: 0x060014FB RID: 5371
		[Token(Token = "0x60014FB")]
		[Address(Slot = "26")]
		public abstract MethodInfo GetSetMethod(bool nonPublic);

		/// <summary>Returns the property value of a specified object with optional index values for indexed properties.</summary>
		/// <param name="obj">The object whose property value will be returned.</param>
		/// <param name="index">Optional index values for indexed properties. The indexes of indexed properties are zero-based. This value should be <see langword="null" /> for non-indexed properties.</param>
		/// <returns>The property value of the specified object.</returns>
		/// <exception cref="T:System.ArgumentException">The <paramref name="index" /> array does not contain the type of arguments needed.  
		///  -or-  
		///  The property's <see langword="get" /> accessor is not found.</exception>
		/// <exception cref="T:System.Reflection.TargetException">In the .NET for Windows Store apps or the Portable Class Library, catch <see cref="T:System.Exception" /> instead.  
		///
		///
		///
		///
		///  The object does not match the target type, or a property is an instance property but <paramref name="obj" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.Reflection.TargetParameterCountException">The number of parameters in <paramref name="index" /> does not match the number of parameters the indexed property takes.</exception>
		/// <exception cref="T:System.MethodAccessException">In the .NET for Windows Store apps or the Portable Class Library, catch the base class exception, <see cref="T:System.MemberAccessException" />, instead.  
		///
		///
		///
		///
		///  There was an illegal attempt to access a private or protected method inside a class.</exception>
		/// <exception cref="T:System.Reflection.TargetInvocationException">An error occurred while retrieving the property value. For example, an index value specified for an indexed property is out of range. The <see cref="P:System.Exception.InnerException" /> property indicates the reason for the error.</exception>
		// Token: 0x060014FC RID: 5372 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60014FC")]
		[Address(RVA = "0x695F10", Offset = "0x695310", VA = "0x10695F10", Slot = "27")]
		[DebuggerStepThrough]
		[DebuggerHidden]
		public virtual object GetValue(object obj, object[] index)
		{
			return null;
		}

		/// <summary>Returns the property value of a specified object.</summary>
		/// <param name="obj">The object whose property value will be returned.</param>
		/// <returns>The property value of the specified object.</returns>
		// Token: 0x060014FD RID: 5373 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60014FD")]
		[Address(RVA = "0x695F40", Offset = "0x695340", VA = "0x10695F40")]
		[DebuggerStepThrough]
		[DebuggerHidden]
		public object GetValue(object obj)
		{
			return null;
		}

		/// <summary>When overridden in a derived class, returns the property value of a specified object that has the specified binding, index, and culture-specific information.</summary>
		/// <param name="obj">The object whose property value will be returned.</param>
		/// <param name="invokeAttr">A bitwise combination of the following enumeration members that specify the invocation attribute: <see langword="InvokeMethod" />, <see langword="CreateInstance" />, <see langword="Static" />, <see langword="GetField" />, <see langword="SetField" />, <see langword="GetProperty" />, and <see langword="SetProperty" />. You must specify a suitable invocation attribute. For example, to invoke a static member, set the <see langword="Static" /> flag.</param>
		/// <param name="binder">An object that enables the binding, coercion of argument types, invocation of members, and retrieval of <see cref="T:System.Reflection.MemberInfo" /> objects through reflection. If <paramref name="binder" /> is <see langword="null" />, the default binder is used.</param>
		/// <param name="index">Optional index values for indexed properties. This value should be <see langword="null" /> for non-indexed properties.</param>
		/// <param name="culture">The culture for which the resource is to be localized. If the resource is not localized for this culture, the <see cref="P:System.Globalization.CultureInfo.Parent" /> property will be called successively in search of a match. If this value is <see langword="null" />, the culture-specific information is obtained from the <see cref="P:System.Globalization.CultureInfo.CurrentUICulture" /> property.</param>
		/// <returns>The property value of the specified object.</returns>
		/// <exception cref="T:System.ArgumentException">The <paramref name="index" /> array does not contain the type of arguments needed.  
		///  -or-  
		///  The property's <see langword="get" /> accessor is not found.</exception>
		/// <exception cref="T:System.Reflection.TargetException">The object does not match the target type, or a property is an instance property but <paramref name="obj" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.Reflection.TargetParameterCountException">The number of parameters in <paramref name="index" /> does not match the number of parameters the indexed property takes.</exception>
		/// <exception cref="T:System.MethodAccessException">There was an illegal attempt to access a private or protected method inside a class.</exception>
		/// <exception cref="T:System.Reflection.TargetInvocationException">An error occurred while retrieving the property value. For example, an index value specified for an indexed property is out of range. The <see cref="P:System.Exception.InnerException" /> property indicates the reason for the error.</exception>
		// Token: 0x060014FE RID: 5374
		[Token(Token = "0x60014FE")]
		[Address(Slot = "28")]
		public abstract object GetValue(object obj, BindingFlags invokeAttr, Binder binder, object[] index, CultureInfo culture);

		/// <summary>Sets the property value of a specified object with optional index values for index properties.</summary>
		/// <param name="obj">The object whose property value will be set.</param>
		/// <param name="value">The new property value.</param>
		/// <param name="index">Optional index values for indexed properties. This value should be <see langword="null" /> for non-indexed properties.</param>
		/// <exception cref="T:System.ArgumentException">The <paramref name="index" /> array does not contain the type of arguments needed.  
		///  -or-  
		///  The property's <see langword="set" /> accessor is not found.  
		///  -or-  
		///  <paramref name="value" /> cannot be converted to the type of <see cref="P:System.Reflection.PropertyInfo.PropertyType" />.</exception>
		/// <exception cref="T:System.Reflection.TargetException">In the .NET for Windows Store apps or the Portable Class Library, catch <see cref="T:System.Exception" /> instead.  
		///
		///
		///
		///
		///  The object does not match the target type, or a property is an instance property but <paramref name="obj" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.Reflection.TargetParameterCountException">The number of parameters in <paramref name="index" /> does not match the number of parameters the indexed property takes.</exception>
		/// <exception cref="T:System.MethodAccessException">In the .NET for Windows Store apps or the Portable Class Library, catch the base class exception, <see cref="T:System.MemberAccessException" />, instead.  
		///
		///
		///
		///
		///  There was an illegal attempt to access a private or protected method inside a class.</exception>
		/// <exception cref="T:System.Reflection.TargetInvocationException">An error occurred while setting the property value. For example, an index value specified for an indexed property is out of range. The <see cref="P:System.Exception.InnerException" /> property indicates the reason for the error.</exception>
		// Token: 0x060014FF RID: 5375 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60014FF")]
		[Address(RVA = "0x695FA0", Offset = "0x6953A0", VA = "0x10695FA0", Slot = "29")]
		[DebuggerHidden]
		[DebuggerStepThrough]
		public virtual void SetValue(object obj, object value, object[] index)
		{
		}

		/// <summary>Sets the property value of a specified object.</summary>
		/// <param name="obj">The object whose property value will be set.</param>
		/// <param name="value">The new property value.</param>
		/// <exception cref="T:System.ArgumentException">The property's <see langword="set" /> accessor is not found.  
		///  -or-  
		///  <paramref name="value" /> cannot be converted to the type of <see cref="P:System.Reflection.PropertyInfo.PropertyType" />.</exception>
		/// <exception cref="T:System.Reflection.TargetException">In the .NET for Windows Store apps or the Portable Class Library, catch <see cref="T:System.Exception" /> instead.  
		///
		///
		///
		///
		///  The type of <paramref name="obj" /> does not match the target type, or a property is an instance property but <paramref name="obj" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.MethodAccessException">In the .NET for Windows Store apps or the Portable Class Library, catch the base class exception, <see cref="T:System.MemberAccessException" />, instead.  
		///
		///
		///
		///
		///  There was an illegal attempt to access a private or protected method inside a class.</exception>
		/// <exception cref="T:System.Reflection.TargetInvocationException">An error occurred while setting the property value. The <see cref="P:System.Exception.InnerException" /> property indicates the reason for the error.</exception>
		// Token: 0x06001500 RID: 5376 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001500")]
		[Address(RVA = "0x695F70", Offset = "0x695370", VA = "0x10695F70")]
		[DebuggerHidden]
		[DebuggerStepThrough]
		public void SetValue(object obj, object value)
		{
		}

		/// <summary>When overridden in a derived class, sets the property value for a specified object that has the specified binding, index, and culture-specific information.</summary>
		/// <param name="obj">The object whose property value will be set.</param>
		/// <param name="value">The new property value.</param>
		/// <param name="invokeAttr">A bitwise combination of the following enumeration members that specify the invocation attribute: <see langword="InvokeMethod" />, <see langword="CreateInstance" />, <see langword="Static" />, <see langword="GetField" />, <see langword="SetField" />, <see langword="GetProperty" />, or <see langword="SetProperty" />. You must specify a suitable invocation attribute. For example, to invoke a static member, set the <see langword="Static" /> flag.</param>
		/// <param name="binder">An object that enables the binding, coercion of argument types, invocation of members, and retrieval of <see cref="T:System.Reflection.MemberInfo" /> objects through reflection. If <paramref name="binder" /> is <see langword="null" />, the default binder is used.</param>
		/// <param name="index">Optional index values for indexed properties. This value should be <see langword="null" /> for non-indexed properties.</param>
		/// <param name="culture">The culture for which the resource is to be localized. If the resource is not localized for this culture, the <see cref="P:System.Globalization.CultureInfo.Parent" /> property will be called successively in search of a match. If this value is <see langword="null" />, the culture-specific information is obtained from the <see cref="P:System.Globalization.CultureInfo.CurrentUICulture" /> property.</param>
		/// <exception cref="T:System.ArgumentException">The <paramref name="index" /> array does not contain the type of arguments needed.  
		///  -or-  
		///  The property's <see langword="set" /> accessor is not found.  
		///  -or-  
		///  <paramref name="value" /> cannot be converted to the type of <see cref="P:System.Reflection.PropertyInfo.PropertyType" />.</exception>
		/// <exception cref="T:System.Reflection.TargetException">The object does not match the target type, or a property is an instance property but <paramref name="obj" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.Reflection.TargetParameterCountException">The number of parameters in <paramref name="index" /> does not match the number of parameters the indexed property takes.</exception>
		/// <exception cref="T:System.MethodAccessException">There was an illegal attempt to access a private or protected method inside a class.</exception>
		/// <exception cref="T:System.Reflection.TargetInvocationException">An error occurred while setting the property value. For example, an index value specified for an indexed property is out of range. The <see cref="P:System.Exception.InnerException" /> property indicates the reason for the error.</exception>
		// Token: 0x06001501 RID: 5377
		[Token(Token = "0x6001501")]
		[Address(Slot = "30")]
		public abstract void SetValue(object obj, object value, BindingFlags invokeAttr, Binder binder, object[] index, CultureInfo culture);

		/// <summary>Returns an array of types representing the optional custom modifiers of the property.</summary>
		/// <returns>An array of <see cref="T:System.Type" /> objects that identify the optional custom modifiers of the current property, such as <see cref="T:System.Runtime.CompilerServices.IsConst" /> or <see cref="T:System.Runtime.CompilerServices.IsImplicitlyDereferenced" />.</returns>
		// Token: 0x06001502 RID: 5378 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001502")]
		[Address(RVA = "0x695D80", Offset = "0x695180", VA = "0x10695D80", Slot = "31")]
		public virtual Type[] GetOptionalCustomModifiers()
		{
			return null;
		}

		/// <summary>Returns an array of types representing the required custom modifiers of the property.</summary>
		/// <returns>An array of <see cref="T:System.Type" /> objects that identify the required custom modifiers of the current property, such as <see cref="T:System.Runtime.CompilerServices.IsConst" /> or <see cref="T:System.Runtime.CompilerServices.IsImplicitlyDereferenced" />.</returns>
		// Token: 0x06001503 RID: 5379 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001503")]
		[Address(RVA = "0x695EA0", Offset = "0x6952A0", VA = "0x10695EA0", Slot = "32")]
		public virtual Type[] GetRequiredCustomModifiers()
		{
			return null;
		}

		// Token: 0x06001504 RID: 5380 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001504")]
		[Address(RVA = "0x695CE0", Offset = "0x6950E0", VA = "0x10695CE0")]
		private static NotImplementedException CreateNIE()
		{
			return null;
		}

		/// <summary>Returns a literal value associated with the property by a compiler.</summary>
		/// <returns>An <see cref="T:System.Object" /> that contains the literal value associated with the property. If the literal value is a class type with an element value of zero, the return value is <see langword="null" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">The Constant table in unmanaged metadata does not contain a constant value for the current property.</exception>
		/// <exception cref="T:System.FormatException">The type of the value is not one of the types permitted by the Common Language Specification (CLS). See the ECMA Partition II specification, Metadata.</exception>
		// Token: 0x06001505 RID: 5381 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001505")]
		[Address(RVA = "0x695D20", Offset = "0x695120", VA = "0x10695D20", Slot = "33")]
		public virtual object GetConstantValue()
		{
			return null;
		}

		/// <summary>Returns a literal value associated with the property by a compiler.</summary>
		/// <returns>An <see cref="T:System.Object" /> that contains the literal value associated with the property. If the literal value is a class type with an element value of zero, the return value is <see langword="null" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">The Constant table in unmanaged metadata does not contain a constant value for the current property.</exception>
		/// <exception cref="T:System.FormatException">The type of the value is not one of the types permitted by the Common Language Specification (CLS). See the ECMA Partition II specification, Metadata Logical Format: Other Structures, Element Types used in Signatures.</exception>
		// Token: 0x06001506 RID: 5382 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001506")]
		[Address(RVA = "0x695E60", Offset = "0x695260", VA = "0x10695E60", Slot = "34")]
		public virtual object GetRawConstantValue()
		{
			return null;
		}

		/// <summary>Returns a value that indicates whether this instance is equal to a specified object.</summary>
		/// <param name="obj">An object to compare with this instance, or <see langword="null" />.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="obj" /> equals the type and value of this instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x06001507 RID: 5383 RVA: 0x0000F1B0 File Offset: 0x0000D3B0
		[Token(Token = "0x6001507")]
		[Address(RVA = "0x34FBD0", Offset = "0x34EFD0", VA = "0x1034FBD0", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x06001508 RID: 5384 RVA: 0x0000F1C8 File Offset: 0x0000D3C8
		[Token(Token = "0x6001508")]
		[Address(RVA = "0x252950", Offset = "0x251D50", VA = "0x10252950", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>Indicates whether two <see cref="T:System.Reflection.PropertyInfo" /> objects are equal.</summary>
		/// <param name="left">The first object to compare.</param>
		/// <param name="right">The second object to compare.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="left" /> is equal to <paramref name="right" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x06001509 RID: 5385 RVA: 0x0000F1E0 File Offset: 0x0000D3E0
		[Token(Token = "0x6001509")]
		[Address(RVA = "0x696000", Offset = "0x695400", VA = "0x10696000")]
		public static bool operator ==(PropertyInfo left, PropertyInfo right)
		{
			return default(bool);
		}

		/// <summary>Indicates whether two <see cref="T:System.Reflection.PropertyInfo" /> objects are not equal.</summary>
		/// <param name="left">The first object to compare.</param>
		/// <param name="right">The second object to compare.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="left" /> is not equal to <paramref name="right" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600150A RID: 5386 RVA: 0x0000F1F8 File Offset: 0x0000D3F8
		[Token(Token = "0x600150A")]
		[Address(RVA = "0x696050", Offset = "0x695450", VA = "0x10696050")]
		public static bool operator !=(PropertyInfo left, PropertyInfo right)
		{
			return default(bool);
		}

		// Token: 0x0600150B RID: 5387 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600150B")]
		[Address(RVA = "0x695FE0", Offset = "0x6953E0", VA = "0x10695FE0")]
		private static PropertyInfo internal_from_handle_type(IntPtr event_handle, IntPtr type_handle)
		{
			return null;
		}

		// Token: 0x0600150C RID: 5388 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600150C")]
		[Address(RVA = "0x695DD0", Offset = "0x6951D0", VA = "0x10695DD0")]
		internal static PropertyInfo GetPropertyFromHandle(RuntimePropertyHandle handle, RuntimeTypeHandle reflectedType)
		{
			return null;
		}
	}
}
