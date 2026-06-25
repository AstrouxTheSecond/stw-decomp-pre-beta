using System;
using System.Globalization;
using Cpp2IlInjected;

namespace System.Reflection.Emit
{
	/// <summary>Defines and creates generic type parameters for dynamically defined generic types and methods. This class cannot be inherited.</summary>
	// Token: 0x02000261 RID: 609
	[Token(Token = "0x2000261")]
	public abstract class GenericTypeParameterBuilder : TypeInfo
	{
		/// <summary>Gets an <see cref="T:System.Reflection.Assembly" /> object representing the dynamic assembly that contains the generic type definition the current type parameter belongs to.</summary>
		/// <returns>An <see cref="T:System.Reflection.Assembly" /> object representing the dynamic assembly that contains the generic type definition the current type parameter belongs to.</returns>
		// Token: 0x17000271 RID: 625
		// (get) Token: 0x06001546 RID: 5446 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000271")]
		public override Assembly Assembly
		{
			[Token(Token = "0x6001546")]
			[Address(RVA = "0xB00500", Offset = "0xAFF900", VA = "0x10B00500", Slot = "24")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets <see langword="null" /> in all cases.</summary>
		/// <returns>A null reference (<see langword="Nothing" /> in Visual Basic) in all cases.</returns>
		// Token: 0x17000272 RID: 626
		// (get) Token: 0x06001547 RID: 5447 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000272")]
		public override string AssemblyQualifiedName
		{
			[Token(Token = "0x6001547")]
			[Address(RVA = "0xB004B0", Offset = "0xAFF8B0", VA = "0x10B004B0", Slot = "28")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the base type constraint of the current generic type parameter.</summary>
		/// <returns>A <see cref="T:System.Type" /> object that represents the base type constraint of the generic type parameter, or <see langword="null" /> if the type parameter has no base type constraint.</returns>
		// Token: 0x17000273 RID: 627
		// (get) Token: 0x06001548 RID: 5448 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000273")]
		public override Type BaseType
		{
			[Token(Token = "0x6001548")]
			[Address(RVA = "0xB00550", Offset = "0xAFF950", VA = "0x10B00550", Slot = "30")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets <see langword="null" /> in all cases.</summary>
		/// <returns>A null reference (<see langword="Nothing" /> in Visual Basic) in all cases.</returns>
		// Token: 0x17000274 RID: 628
		// (get) Token: 0x06001549 RID: 5449 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000274")]
		public override string FullName
		{
			[Token(Token = "0x6001549")]
			[Address(RVA = "0xB005A0", Offset = "0xAFF9A0", VA = "0x10B005A0", Slot = "26")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the dynamic module that contains the generic type parameter.</summary>
		/// <returns>A <see cref="T:System.Reflection.Module" /> object that represents the dynamic module that contains the generic type parameter.</returns>
		// Token: 0x17000275 RID: 629
		// (get) Token: 0x0600154A RID: 5450 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000275")]
		public override Module Module
		{
			[Token(Token = "0x600154A")]
			[Address(RVA = "0xB005F0", Offset = "0xAFF9F0", VA = "0x10B005F0", Slot = "16")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the name of the generic type parameter.</summary>
		/// <returns>The name of the generic type parameter.</returns>
		// Token: 0x17000276 RID: 630
		// (get) Token: 0x0600154B RID: 5451 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000276")]
		public override string Name
		{
			[Token(Token = "0x600154B")]
			[Address(RVA = "0xB00640", Offset = "0xAFFA40", VA = "0x10B00640", Slot = "8")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets <see langword="null" /> in all cases.</summary>
		/// <returns>A null reference (<see langword="Nothing" /> in Visual Basic) in all cases.</returns>
		// Token: 0x17000277 RID: 631
		// (get) Token: 0x0600154C RID: 5452 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000277")]
		public override string Namespace
		{
			[Token(Token = "0x600154C")]
			[Address(RVA = "0xB00690", Offset = "0xAFFA90", VA = "0x10B00690", Slot = "27")]
			get
			{
				return null;
			}
		}

		/// <summary>Throws a <see cref="T:System.NotSupportedException" /> in all cases.</summary>
		/// <returns>The type referred to by the current array type, pointer type, or <see langword="ByRef" /> type; or <see langword="null" /> if the current type is not an array type, is not a pointer type, and is not passed by reference.</returns>
		/// <exception cref="T:System.NotSupportedException">In all cases.</exception>
		// Token: 0x0600154D RID: 5453 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600154D")]
		[Address(RVA = "0xB00130", Offset = "0xAFF530", VA = "0x10B00130", Slot = "103")]
		public override Type GetElementType()
		{
			return null;
		}

		/// <summary>Gets the current generic type parameter.</summary>
		/// <returns>The current <see cref="T:System.Reflection.Emit.GenericTypeParameterBuilder" /> object.</returns>
		// Token: 0x17000278 RID: 632
		// (get) Token: 0x0600154E RID: 5454 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000278")]
		public override Type UnderlyingSystemType
		{
			[Token(Token = "0x600154E")]
			[Address(RVA = "0xB006E0", Offset = "0xAFFAE0", VA = "0x10B006E0", Slot = "112")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600154F RID: 5455 RVA: 0x0000F378 File Offset: 0x0000D578
		[Token(Token = "0x600154F")]
		[Address(RVA = "0xB00040", Offset = "0xAFF440", VA = "0x10B00040", Slot = "94")]
		protected override TypeAttributes GetAttributeFlagsImpl()
		{
			return TypeAttributes.NotPublic;
		}

		// Token: 0x06001550 RID: 5456 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001550")]
		[Address(RVA = "0xB00070", Offset = "0xAFF470", VA = "0x10B00070", Slot = "34")]
		protected override ConstructorInfo GetConstructorImpl(BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers)
		{
			return null;
		}

		/// <summary>Not supported for incomplete generic type parameters.</summary>
		/// <param name="bindingAttr">Not supported.</param>
		/// <returns>Not supported for incomplete generic type parameters.</returns>
		/// <exception cref="T:System.NotSupportedException">In all cases.</exception>
		// Token: 0x06001551 RID: 5457 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001551")]
		[Address(RVA = "0xB000A0", Offset = "0xAFF4A0", VA = "0x10B000A0", Slot = "36")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
		public override ConstructorInfo[] GetConstructors(BindingFlags bindingAttr)
		{
			return null;
		}

		/// <summary>Not supported for incomplete generic type parameters.</summary>
		/// <param name="inherit">Specifies whether to search this member's inheritance chain to find the attributes.</param>
		/// <returns>Not supported for incomplete generic type parameters.</returns>
		/// <exception cref="T:System.NotSupportedException">In all cases.</exception>
		// Token: 0x06001552 RID: 5458 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001552")]
		[Address(RVA = "0xB00100", Offset = "0xAFF500", VA = "0x10B00100", Slot = "11")]
		public override object[] GetCustomAttributes(bool inherit)
		{
			return null;
		}

		/// <summary>Not supported for incomplete generic type parameters.</summary>
		/// <param name="attributeType">The type of attribute to search for. Only attributes that are assignable to this type are returned.</param>
		/// <param name="inherit">Specifies whether to search this member's inheritance chain to find the attributes.</param>
		/// <returns>Not supported for incomplete generic type parameters.</returns>
		/// <exception cref="T:System.NotSupportedException">In all cases.</exception>
		// Token: 0x06001553 RID: 5459 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001553")]
		[Address(RVA = "0xB000D0", Offset = "0xAFF4D0", VA = "0x10B000D0", Slot = "12")]
		public override object[] GetCustomAttributes(Type attributeType, bool inherit)
		{
			return null;
		}

		/// <summary>Not supported for incomplete generic type parameters.</summary>
		/// <param name="name">Not supported.</param>
		/// <param name="bindingAttr">Not supported.</param>
		/// <returns>Not supported for incomplete generic type parameters.</returns>
		/// <exception cref="T:System.NotSupportedException">In all cases.</exception>
		// Token: 0x06001554 RID: 5460 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001554")]
		[Address(RVA = "0xB00180", Offset = "0xAFF580", VA = "0x10B00180", Slot = "49")]
		public override EventInfo GetEvent(string name, BindingFlags bindingAttr)
		{
			return null;
		}

		/// <summary>Not supported for incomplete generic type parameters.</summary>
		/// <param name="name">Not supported.</param>
		/// <param name="bindingAttr">Not supported.</param>
		/// <returns>Not supported for incomplete generic type parameters.</returns>
		/// <exception cref="T:System.NotSupportedException">In all cases.</exception>
		// Token: 0x06001555 RID: 5461 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001555")]
		[Address(RVA = "0xB001B0", Offset = "0xAFF5B0", VA = "0x10B001B0", Slot = "44")]
		public override FieldInfo GetField(string name, BindingFlags bindingAttr)
		{
			return null;
		}

		/// <summary>Not supported for incomplete generic type parameters.</summary>
		/// <param name="bindingAttr">Not supported.</param>
		/// <returns>Not supported for incomplete generic type parameters.</returns>
		/// <exception cref="T:System.NotSupportedException">In all cases.</exception>
		// Token: 0x06001556 RID: 5462 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001556")]
		[Address(RVA = "0xB001E0", Offset = "0xAFF5E0", VA = "0x10B001E0", Slot = "46")]
		public override FieldInfo[] GetFields(BindingFlags bindingAttr)
		{
			return null;
		}

		/// <summary>Not supported for incomplete generic type parameters.</summary>
		/// <returns>Not supported for incomplete generic type parameters.</returns>
		/// <exception cref="T:System.NotSupportedException">In all cases.</exception>
		// Token: 0x06001557 RID: 5463 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001557")]
		[Address(RVA = "0xB00210", Offset = "0xAFF610", VA = "0x10B00210", Slot = "47")]
		public override Type[] GetInterfaces()
		{
			return null;
		}

		// Token: 0x06001558 RID: 5464 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001558")]
		[Address(RVA = "0xB00240", Offset = "0xAFF640", VA = "0x10B00240", Slot = "41")]
		protected override MethodInfo GetMethodImpl(string name, BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers)
		{
			return null;
		}

		/// <summary>Not supported for incomplete generic type parameters.</summary>
		/// <param name="bindingAttr">Not supported.</param>
		/// <returns>Not supported for incomplete generic type parameters.</returns>
		/// <exception cref="T:System.NotSupportedException">In all cases.</exception>
		// Token: 0x06001559 RID: 5465 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001559")]
		[Address(RVA = "0xB00270", Offset = "0xAFF670", VA = "0x10B00270", Slot = "43")]
		public override MethodInfo[] GetMethods(BindingFlags bindingAttr)
		{
			return null;
		}

		/// <summary>Not supported for incomplete generic type parameters.</summary>
		/// <param name="name">Not supported.</param>
		/// <param name="bindingAttr">Not supported.</param>
		/// <returns>Not supported for incomplete generic type parameters.</returns>
		/// <exception cref="T:System.NotSupportedException">In all cases.</exception>
		// Token: 0x0600155A RID: 5466 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600155A")]
		[Address(RVA = "0xB002A0", Offset = "0xAFF6A0", VA = "0x10B002A0", Slot = "59")]
		public override Type GetNestedType(string name, BindingFlags bindingAttr)
		{
			return null;
		}

		/// <summary>Not supported for incomplete generic type parameters.</summary>
		/// <param name="bindingAttr">Not supported.</param>
		/// <returns>Not supported for incomplete generic type parameters.</returns>
		/// <exception cref="T:System.NotSupportedException">In all cases.</exception>
		// Token: 0x0600155B RID: 5467 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600155B")]
		[Address(RVA = "0xB002D0", Offset = "0xAFF6D0", VA = "0x10B002D0", Slot = "56")]
		public override PropertyInfo[] GetProperties(BindingFlags bindingAttr)
		{
			return null;
		}

		// Token: 0x0600155C RID: 5468 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600155C")]
		[Address(RVA = "0xB00300", Offset = "0xAFF700", VA = "0x10B00300", Slot = "55")]
		protected override PropertyInfo GetPropertyImpl(string name, BindingFlags bindingAttr, Binder binder, Type returnType, Type[] types, ParameterModifier[] modifiers)
		{
			return null;
		}

		// Token: 0x0600155D RID: 5469 RVA: 0x0000F390 File Offset: 0x0000D590
		[Token(Token = "0x600155D")]
		[Address(RVA = "0xB00330", Offset = "0xAFF730", VA = "0x10B00330", Slot = "106")]
		protected override bool HasElementTypeImpl()
		{
			return default(bool);
		}

		/// <summary>Not supported for incomplete generic type parameters.</summary>
		/// <param name="name">Not supported.</param>
		/// <param name="invokeAttr">Not supported.</param>
		/// <param name="binder">Not supported.</param>
		/// <param name="target">Not supported.</param>
		/// <param name="args">Not supported.</param>
		/// <param name="modifiers">Not supported.</param>
		/// <param name="culture">Not supported.</param>
		/// <param name="namedParameters">Not supported.</param>
		/// <returns>Not supported for incomplete generic type parameters.</returns>
		/// <exception cref="T:System.NotSupportedException">In all cases.</exception>
		// Token: 0x0600155E RID: 5470 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600155E")]
		[Address(RVA = "0xB00360", Offset = "0xAFF760", VA = "0x10B00360", Slot = "23")]
		public override object InvokeMember(string name, BindingFlags invokeAttr, Binder binder, object target, object[] args, ParameterModifier[] modifiers, CultureInfo culture, string[] namedParameters)
		{
			return null;
		}

		// Token: 0x0600155F RID: 5471 RVA: 0x0000F3A8 File Offset: 0x0000D5A8
		[Token(Token = "0x600155F")]
		[Address(RVA = "0xB00390", Offset = "0xAFF790", VA = "0x10B00390", Slot = "95")]
		protected override bool IsArrayImpl()
		{
			return default(bool);
		}

		// Token: 0x06001560 RID: 5472 RVA: 0x0000F3C0 File Offset: 0x0000D5C0
		[Token(Token = "0x6001560")]
		[Address(RVA = "0xB003C0", Offset = "0xAFF7C0", VA = "0x10B003C0", Slot = "96")]
		protected override bool IsByRefImpl()
		{
			return default(bool);
		}

		// Token: 0x06001561 RID: 5473 RVA: 0x0000F3D8 File Offset: 0x0000D5D8
		[Token(Token = "0x6001561")]
		[Address(RVA = "0xB003F0", Offset = "0xAFF7F0", VA = "0x10B003F0", Slot = "99")]
		protected override bool IsCOMObjectImpl()
		{
			return default(bool);
		}

		/// <summary>Not supported for incomplete generic type parameters.</summary>
		/// <param name="attributeType">Not supported.</param>
		/// <param name="inherit">Not supported.</param>
		/// <returns>Not supported for incomplete generic type parameters.</returns>
		/// <exception cref="T:System.NotSupportedException">In all cases.</exception>
		// Token: 0x06001562 RID: 5474 RVA: 0x0000F3F0 File Offset: 0x0000D5F0
		[Token(Token = "0x6001562")]
		[Address(RVA = "0xB00420", Offset = "0xAFF820", VA = "0x10B00420", Slot = "13")]
		public override bool IsDefined(Type attributeType, bool inherit)
		{
			return default(bool);
		}

		// Token: 0x06001563 RID: 5475 RVA: 0x0000F408 File Offset: 0x0000D608
		[Token(Token = "0x6001563")]
		[Address(RVA = "0xB00450", Offset = "0xAFF850", VA = "0x10B00450", Slot = "97")]
		protected override bool IsPointerImpl()
		{
			return default(bool);
		}

		// Token: 0x06001564 RID: 5476 RVA: 0x0000F420 File Offset: 0x0000D620
		[Token(Token = "0x6001564")]
		[Address(RVA = "0xB00480", Offset = "0xAFF880", VA = "0x10B00480", Slot = "98")]
		protected override bool IsPrimitiveImpl()
		{
			return default(bool);
		}
	}
}
