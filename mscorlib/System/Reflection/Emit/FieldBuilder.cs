using System;
using System.Globalization;
using Cpp2IlInjected;

namespace System.Reflection.Emit
{
	/// <summary>Defines and represents a field. This class cannot be inherited.</summary>
	// Token: 0x02000260 RID: 608
	[Token(Token = "0x2000260")]
	public abstract class FieldBuilder : FieldInfo
	{
		/// <summary>Indicates the attributes of this field. This property is read-only.</summary>
		/// <returns>The attributes of this field.</returns>
		// Token: 0x1700026B RID: 619
		// (get) Token: 0x0600153B RID: 5435 RVA: 0x0000F330 File Offset: 0x0000D530
		[Token(Token = "0x1700026B")]
		public override FieldAttributes Attributes
		{
			[Token(Token = "0x600153B")]
			[Address(RVA = "0xAFF860", Offset = "0xAFEC60", VA = "0x10AFF860", Slot = "17")]
			get
			{
				return FieldAttributes.PrivateScope;
			}
		}

		/// <summary>Indicates a reference to the <see cref="T:System.Type" /> object for the type that declares this field. This property is read-only.</summary>
		/// <returns>A reference to the <see cref="T:System.Type" /> object for the type that declares this field.</returns>
		// Token: 0x1700026C RID: 620
		// (get) Token: 0x0600153C RID: 5436 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700026C")]
		public override Type DeclaringType
		{
			[Token(Token = "0x600153C")]
			[Address(RVA = "0xAFF8B0", Offset = "0xAFECB0", VA = "0x10AFF8B0", Slot = "9")]
			get
			{
				return null;
			}
		}

		/// <summary>Indicates the <see cref="T:System.Type" /> object that represents the type of this field. This property is read-only.</summary>
		/// <returns>The <see cref="T:System.Type" /> object that represents the type of this field.</returns>
		// Token: 0x1700026D RID: 621
		// (get) Token: 0x0600153D RID: 5437 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700026D")]
		public override Type FieldType
		{
			[Token(Token = "0x600153D")]
			[Address(RVA = "0xAFF930", Offset = "0xAFED30", VA = "0x10AFF930", Slot = "19")]
			get
			{
				return null;
			}
		}

		/// <summary>Indicates the name of this field. This property is read-only.</summary>
		/// <returns>A <see cref="T:System.String" /> containing the name of this field.</returns>
		// Token: 0x1700026E RID: 622
		// (get) Token: 0x0600153E RID: 5438 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700026E")]
		public override string Name
		{
			[Token(Token = "0x600153E")]
			[Address(RVA = "0xAFF980", Offset = "0xAFED80", VA = "0x10AFF980", Slot = "8")]
			get
			{
				return null;
			}
		}

		/// <summary>Retrieves the value of the field supported by the given object.</summary>
		/// <param name="obj">The object on which to access the field.</param>
		/// <returns>An <see cref="T:System.Object" /> containing the value of the field reflected by this instance.</returns>
		/// <exception cref="T:System.NotSupportedException">This method is not supported.</exception>
		// Token: 0x0600153F RID: 5439 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600153F")]
		[Address(RVA = "0xAFF7B0", Offset = "0xAFEBB0", VA = "0x10AFF7B0", Slot = "20")]
		public override object GetValue(object obj)
		{
			return null;
		}

		/// <summary>Indicates the internal metadata handle for this field. This property is read-only.</summary>
		/// <returns>The internal metadata handle for this field.</returns>
		/// <exception cref="T:System.NotSupportedException">This method is not supported.</exception>
		// Token: 0x1700026F RID: 623
		// (get) Token: 0x06001540 RID: 5440 RVA: 0x0000F348 File Offset: 0x0000D548
		[Token(Token = "0x1700026F")]
		public override RuntimeFieldHandle FieldHandle
		{
			[Token(Token = "0x6001540")]
			[Address(RVA = "0xAFF900", Offset = "0xAFED00", VA = "0x10AFF900", Slot = "18")]
			get
			{
				return default(RuntimeFieldHandle);
			}
		}

		/// <summary>Indicates the reference to the <see cref="T:System.Type" /> object from which this object was obtained. This property is read-only.</summary>
		/// <returns>A reference to the <see cref="T:System.Type" /> object from which this instance was obtained.</returns>
		// Token: 0x17000270 RID: 624
		// (get) Token: 0x06001541 RID: 5441 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000270")]
		public override Type ReflectedType
		{
			[Token(Token = "0x6001541")]
			[Address(RVA = "0xAFF9D0", Offset = "0xAFEDD0", VA = "0x10AFF9D0", Slot = "10")]
			get
			{
				return null;
			}
		}

		/// <summary>Returns all the custom attributes defined for this field.</summary>
		/// <param name="inherit">Controls inheritance of custom attributes from base classes.</param>
		/// <returns>An array of type <see cref="T:System.Object" /> representing all the custom attributes of the constructor represented by this <see cref="T:System.Reflection.Emit.FieldBuilder" /> instance.</returns>
		/// <exception cref="T:System.NotSupportedException">This method is not supported.</exception>
		// Token: 0x06001542 RID: 5442 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001542")]
		[Address(RVA = "0xAFF750", Offset = "0xAFEB50", VA = "0x10AFF750", Slot = "11")]
		public override object[] GetCustomAttributes(bool inherit)
		{
			return null;
		}

		/// <summary>Returns all the custom attributes defined for this field identified by the given type.</summary>
		/// <param name="attributeType">The custom attribute type.</param>
		/// <param name="inherit">Controls inheritance of custom attributes from base classes.</param>
		/// <returns>An array of type <see cref="T:System.Object" /> representing all the custom attributes of the constructor represented by this <see cref="T:System.Reflection.Emit.FieldBuilder" /> instance.</returns>
		/// <exception cref="T:System.NotSupportedException">This method is not supported.</exception>
		// Token: 0x06001543 RID: 5443 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001543")]
		[Address(RVA = "0xAFF780", Offset = "0xAFEB80", VA = "0x10AFF780", Slot = "12")]
		public override object[] GetCustomAttributes(Type attributeType, bool inherit)
		{
			return null;
		}

		/// <summary>Indicates whether an attribute having the specified type is defined on a field.</summary>
		/// <param name="attributeType">The type of the attribute.</param>
		/// <param name="inherit">Controls inheritance of custom attributes from base classes.</param>
		/// <returns>
		///   <see langword="true" /> if one or more instance of <paramref name="attributeType" /> is defined on this field; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.NotSupportedException">This method is not currently supported. Retrieve the field using <see cref="M:System.Type.GetField(System.String,System.Reflection.BindingFlags)" /> and call <see cref="M:System.Reflection.MemberInfo.IsDefined(System.Type,System.Boolean)" /> on the returned <see cref="T:System.Reflection.FieldInfo" />.</exception>
		// Token: 0x06001544 RID: 5444 RVA: 0x0000F360 File Offset: 0x0000D560
		[Token(Token = "0x6001544")]
		[Address(RVA = "0xAFF800", Offset = "0xAFEC00", VA = "0x10AFF800", Slot = "13")]
		public override bool IsDefined(Type attributeType, bool inherit)
		{
			return default(bool);
		}

		/// <summary>Sets the value of the field supported by the given object.</summary>
		/// <param name="obj">The object on which to access the field.</param>
		/// <param name="val">The value to assign to the field.</param>
		/// <param name="invokeAttr">A member of <see langword="IBinder" /> that specifies the type of binding that is desired (for example, IBinder.CreateInstance, IBinder.ExactBinding).</param>
		/// <param name="binder">A set of properties and enabling for binding, coercion of argument types, and invocation of members using reflection. If binder is null, then IBinder.DefaultBinding is used.</param>
		/// <param name="culture">The software preferences of a particular culture.</param>
		/// <exception cref="T:System.NotSupportedException">This method is not supported.</exception>
		// Token: 0x06001545 RID: 5445 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001545")]
		[Address(RVA = "0xAFF830", Offset = "0xAFEC30", VA = "0x10AFF830", Slot = "27")]
		public override void SetValue(object obj, object val, BindingFlags invokeAttr, Binder binder, CultureInfo culture)
		{
		}
	}
}
