using System;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using Cpp2IlInjected;

namespace System.Reflection
{
	/// <summary>Discovers the attributes of a field and provides access to field metadata.</summary>
	// Token: 0x0200023C RID: 572
	[Token(Token = "0x200023C")]
	[ComDefaultInterface(typeof(_FieldInfo))]
	[Attribute(Name = "ClassInterfaceAttribute", RVA = "0xC910", Offset = "0xBD10")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0xC910", Offset = "0xBD10")]
	[Serializable]
	public abstract class FieldInfo : MemberInfo, _FieldInfo
	{
		/// <summary>Gets the attributes associated with this field.</summary>
		/// <returns>The <see langword="FieldAttributes" /> for this field.</returns>
		// Token: 0x1700020C RID: 524
		// (get) Token: 0x060013CD RID: 5069
		[Token(Token = "0x1700020C")]
		public abstract FieldAttributes Attributes { [Token(Token = "0x60013CD")] [Address(Slot = "17")] get; }

		/// <summary>Gets a <see langword="RuntimeFieldHandle" />, which is a handle to the internal metadata representation of a field.</summary>
		/// <returns>A handle to the internal metadata representation of a field.</returns>
		// Token: 0x1700020D RID: 525
		// (get) Token: 0x060013CE RID: 5070
		[Token(Token = "0x1700020D")]
		public abstract RuntimeFieldHandle FieldHandle { [Token(Token = "0x60013CE")] [Address(Slot = "18")] get; }

		/// <summary>Initializes a new instance of the <see langword="FieldInfo" /> class.</summary>
		// Token: 0x060013CF RID: 5071 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60013CF")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		protected FieldInfo()
		{
		}

		/// <summary>Gets the type of this field object.</summary>
		/// <returns>The type of this field object.</returns>
		// Token: 0x1700020E RID: 526
		// (get) Token: 0x060013D0 RID: 5072
		[Token(Token = "0x1700020E")]
		public abstract Type FieldType { [Token(Token = "0x60013D0")] [Address(Slot = "19")] get; }

		/// <summary>When overridden in a derived class, returns the value of a field supported by a given object.</summary>
		/// <param name="obj">The object whose field value will be returned.</param>
		/// <returns>An object containing the value of the field reflected by this instance.</returns>
		/// <exception cref="T:System.Reflection.TargetException">In the .NET for Windows Store apps or the Portable Class Library, catch <see cref="T:System.Exception" /> instead.  
		///
		///
		///
		///
		///  The field is non-static and <paramref name="obj" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.NotSupportedException">A field is marked literal, but the field does not have one of the accepted literal types.</exception>
		/// <exception cref="T:System.FieldAccessException">In the .NET for Windows Store apps or the Portable Class Library, catch the base class exception, <see cref="T:System.MemberAccessException" />, instead.  
		///
		///
		///
		///
		///  The caller does not have permission to access this field.</exception>
		/// <exception cref="T:System.ArgumentException">The method is neither declared nor inherited by the class of <paramref name="obj" />.</exception>
		// Token: 0x060013D1 RID: 5073
		[Token(Token = "0x60013D1")]
		[Address(Slot = "20")]
		public abstract object GetValue(object obj);

		/// <summary>Gets a <see cref="T:System.Reflection.MemberTypes" /> value indicating that this member is a field.</summary>
		/// <returns>A <see cref="T:System.Reflection.MemberTypes" /> value indicating that this member is a field.</returns>
		// Token: 0x1700020F RID: 527
		// (get) Token: 0x060013D2 RID: 5074 RVA: 0x0000EAD8 File Offset: 0x0000CCD8
		[Token(Token = "0x1700020F")]
		public override MemberTypes MemberType
		{
			[Token(Token = "0x60013D2")]
			[Address(RVA = "0x384DC0", Offset = "0x3841C0", VA = "0x10384DC0", Slot = "7")]
			get
			{
				return (MemberTypes)0;
			}
		}

		/// <summary>Gets a value indicating whether the value is written at compile time and cannot be changed.</summary>
		/// <returns>
		///   <see langword="true" /> if the field has the <see langword="Literal" /> attribute set; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000210 RID: 528
		// (get) Token: 0x060013D3 RID: 5075 RVA: 0x0000EAF0 File Offset: 0x0000CCF0
		[Token(Token = "0x17000210")]
		public bool IsLiteral
		{
			[Token(Token = "0x60013D3")]
			[Address(RVA = "0xAFFE80", Offset = "0xAFF280", VA = "0x10AFFE80", Slot = "21")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value indicating whether the field is static.</summary>
		/// <returns>
		///   <see langword="true" /> if this field is static; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000211 RID: 529
		// (get) Token: 0x060013D4 RID: 5076 RVA: 0x0000EB08 File Offset: 0x0000CD08
		[Token(Token = "0x17000211")]
		public bool IsStatic
		{
			[Token(Token = "0x60013D4")]
			[Address(RVA = "0xAFFF40", Offset = "0xAFF340", VA = "0x10AFFF40", Slot = "22")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value indicating whether the field can only be set in the body of the constructor.</summary>
		/// <returns>
		///   <see langword="true" /> if the field has the <see langword="InitOnly" /> attribute set; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000212 RID: 530
		// (get) Token: 0x060013D5 RID: 5077 RVA: 0x0000EB20 File Offset: 0x0000CD20
		[Token(Token = "0x17000212")]
		public bool IsInitOnly
		{
			[Token(Token = "0x60013D5")]
			[Address(RVA = "0xAFFE50", Offset = "0xAFF250", VA = "0x10AFFE50", Slot = "23")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value indicating whether the field is public.</summary>
		/// <returns>
		///   <see langword="true" /> if this field is public; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000213 RID: 531
		// (get) Token: 0x060013D6 RID: 5078 RVA: 0x0000EB38 File Offset: 0x0000CD38
		[Token(Token = "0x17000213")]
		public bool IsPublic
		{
			[Token(Token = "0x60013D6")]
			[Address(RVA = "0xAFFF10", Offset = "0xAFF310", VA = "0x10AFFF10", Slot = "24")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value indicating whether the field is private.</summary>
		/// <returns>
		///   <see langword="true" /> if the field is private; otherwise; <see langword="false" />.</returns>
		// Token: 0x17000214 RID: 532
		// (get) Token: 0x060013D7 RID: 5079 RVA: 0x0000EB50 File Offset: 0x0000CD50
		[Token(Token = "0x17000214")]
		public bool IsPrivate
		{
			[Token(Token = "0x60013D7")]
			[Address(RVA = "0xAFFEE0", Offset = "0xAFF2E0", VA = "0x10AFFEE0", Slot = "25")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value indicating whether this field has the <see langword="NotSerialized" /> attribute.</summary>
		/// <returns>
		///   <see langword="true" /> if the field has the <see langword="NotSerialized" /> attribute set; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000215 RID: 533
		// (get) Token: 0x060013D8 RID: 5080 RVA: 0x0000EB68 File Offset: 0x0000CD68
		[Token(Token = "0x17000215")]
		public bool IsNotSerialized
		{
			[Token(Token = "0x60013D8")]
			[Address(RVA = "0xAFFEB0", Offset = "0xAFF2B0", VA = "0x10AFFEB0", Slot = "26")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>When overridden in a derived class, sets the value of the field supported by the given object.</summary>
		/// <param name="obj">The object whose field value will be set.</param>
		/// <param name="value">The value to assign to the field.</param>
		/// <param name="invokeAttr">A field of <see langword="Binder" /> that specifies the type of binding that is desired (for example, <see langword="Binder.CreateInstance" /> or <see langword="Binder.ExactBinding" />).</param>
		/// <param name="binder">A set of properties that enables the binding, coercion of argument types, and invocation of members through reflection. If <paramref name="binder" /> is <see langword="null" />, then <see langword="Binder.DefaultBinding" /> is used.</param>
		/// <param name="culture">The software preferences of a particular culture.</param>
		/// <exception cref="T:System.FieldAccessException">The caller does not have permission to access this field.</exception>
		/// <exception cref="T:System.Reflection.TargetException">The <paramref name="obj" /> parameter is <see langword="null" /> and the field is an instance field.</exception>
		/// <exception cref="T:System.ArgumentException">The field does not exist on the object.  
		///  -or-  
		///  The <paramref name="value" /> parameter cannot be converted and stored in the field.</exception>
		// Token: 0x060013D9 RID: 5081
		[Token(Token = "0x60013D9")]
		[Address(Slot = "27")]
		public abstract void SetValue(object obj, object value, BindingFlags invokeAttr, Binder binder, CultureInfo culture);

		/// <summary>Sets the value of the field supported by the given object.</summary>
		/// <param name="obj">The object whose field value will be set.</param>
		/// <param name="value">The value to assign to the field.</param>
		/// <exception cref="T:System.FieldAccessException">In the .NET for Windows Store apps or the Portable Class Library, catch the base class exception, <see cref="T:System.MemberAccessException" />, instead.  
		///
		///
		///
		///
		///  The caller does not have permission to access this field.</exception>
		/// <exception cref="T:System.Reflection.TargetException">In the .NET for Windows Store apps or the Portable Class Library, catch <see cref="T:System.Exception" /> instead.  
		///
		///
		///
		///
		///  The <paramref name="obj" /> parameter is <see langword="null" /> and the field is an instance field.</exception>
		/// <exception cref="T:System.ArgumentException">The field does not exist on the object.  
		///  -or-  
		///  The <paramref name="value" /> parameter cannot be converted and stored in the field.</exception>
		// Token: 0x060013DA RID: 5082 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60013DA")]
		[Address(RVA = "0xAFFE20", Offset = "0xAFF220", VA = "0x10AFFE20", Slot = "28")]
		[DebuggerHidden]
		[DebuggerStepThrough]
		public void SetValue(object obj, object value)
		{
		}

		// Token: 0x060013DB RID: 5083 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60013DB")]
		[Address(RVA = "0xAFFF80", Offset = "0xAFF380", VA = "0x10AFFF80")]
		private static FieldInfo internal_from_handle_type(IntPtr field_handle, IntPtr type_handle)
		{
			return null;
		}

		/// <summary>Gets a <see cref="T:System.Reflection.FieldInfo" /> for the field represented by the specified handle.</summary>
		/// <param name="handle">A <see cref="T:System.RuntimeFieldHandle" /> structure that contains the handle to the internal metadata representation of a field.</param>
		/// <returns>A <see cref="T:System.Reflection.FieldInfo" /> object representing the field specified by <paramref name="handle" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="handle" /> is invalid.</exception>
		// Token: 0x060013DC RID: 5084 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60013DC")]
		[Address(RVA = "0xAFFA00", Offset = "0xAFEE00", VA = "0x10AFFA00")]
		public static FieldInfo GetFieldFromHandle(RuntimeFieldHandle handle)
		{
			return null;
		}

		/// <summary>Gets a <see cref="T:System.Reflection.FieldInfo" /> for the field represented by the specified handle, for the specified generic type.</summary>
		/// <param name="handle">A <see cref="T:System.RuntimeFieldHandle" /> structure that contains the handle to the internal metadata representation of a field.</param>
		/// <param name="declaringType">A <see cref="T:System.RuntimeTypeHandle" /> structure that contains the handle to the generic type that defines the field.</param>
		/// <returns>A <see cref="T:System.Reflection.FieldInfo" /> object representing the field specified by <paramref name="handle" />, in the generic type specified by <paramref name="declaringType" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="handle" /> is invalid.  
		/// -or-  
		/// <paramref name="declaringType" /> is not compatible with <paramref name="handle" />. For example, <paramref name="declaringType" /> is the runtime type handle of the generic type definition, and <paramref name="handle" /> comes from a constructed type.</exception>
		// Token: 0x060013DD RID: 5085 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60013DD")]
		[Address(RVA = "0xAFFA70", Offset = "0xAFEE70", VA = "0x10AFFA70")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2A10", Offset = "0x1E10")]
		public static FieldInfo GetFieldFromHandle(RuntimeFieldHandle handle, RuntimeTypeHandle declaringType)
		{
			return null;
		}

		// Token: 0x060013DE RID: 5086 RVA: 0x0000EB80 File Offset: 0x0000CD80
		[Token(Token = "0x60013DE")]
		[Address(RVA = "0xAFFB00", Offset = "0xAFEF00", VA = "0x10AFFB00", Slot = "29")]
		internal virtual int GetFieldOffset()
		{
			return 0;
		}

		/// <summary>Sets the value of the field supported by the given object.</summary>
		/// <param name="obj">A <see cref="T:System.TypedReference" /> structure that encapsulates a managed pointer to a location and a runtime representation of the type that can be stored at that location.</param>
		/// <param name="value">The value to assign to the field.</param>
		/// <exception cref="T:System.NotSupportedException">The caller requires the Common Language Specification (CLS) alternative, but called this method instead.</exception>
		// Token: 0x060013DF RID: 5087 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60013DF")]
		[Address(RVA = "0xAFFDC0", Offset = "0xAFF1C0", VA = "0x10AFFDC0", Slot = "30")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public virtual void SetValueDirect(TypedReference obj, object value)
		{
		}

		// Token: 0x060013E0 RID: 5088 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60013E0")]
		[Address(RVA = "0xAFFF70", Offset = "0xAFF370", VA = "0x10AFFF70")]
		private MarshalAsAttribute get_marshal_info()
		{
			return null;
		}

		// Token: 0x060013E1 RID: 5089 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60013E1")]
		[Address(RVA = "0xAFFB50", Offset = "0xAFEF50", VA = "0x10AFFB50")]
		internal object[] GetPseudoCustomAttributes()
		{
			return null;
		}

		/// <summary>Returns a literal value associated with the field by a compiler.</summary>
		/// <returns>An <see cref="T:System.Object" /> that contains the literal value associated with the field. If the literal value is a class type with an element value of zero, the return value is <see langword="null" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">The Constant table in unmanaged metadata does not contain a constant value for the current field.</exception>
		/// <exception cref="T:System.FormatException">The type of the value is not one of the types permitted by the Common Language Specification (CLS). See the ECMA Partition II specification Metadata Logical Format: Other Structures, Element Types used in Signatures.</exception>
		/// <exception cref="T:System.NotSupportedException">The constant value for the field is not set.</exception>
		// Token: 0x060013E2 RID: 5090 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60013E2")]
		[Address(RVA = "0xAFFD70", Offset = "0xAFF170", VA = "0x10AFFD70", Slot = "31")]
		public virtual object GetRawConstantValue()
		{
			return null;
		}

		/// <summary>Returns a value that indicates whether this instance is equal to a specified object.</summary>
		/// <param name="obj">An object to compare with this instance, or <see langword="null" />.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="obj" /> equals the type and value of this instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x060013E3 RID: 5091 RVA: 0x0000EB98 File Offset: 0x0000CD98
		[Token(Token = "0x60013E3")]
		[Address(RVA = "0x34FBD0", Offset = "0x34EFD0", VA = "0x1034FBD0", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x060013E4 RID: 5092 RVA: 0x0000EBB0 File Offset: 0x0000CDB0
		[Token(Token = "0x60013E4")]
		[Address(RVA = "0xAFC140", Offset = "0xAFB540", VA = "0x10AFC140", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>Indicates whether two <see cref="T:System.Reflection.FieldInfo" /> objects are equal.</summary>
		/// <param name="left">The first object to compare.</param>
		/// <param name="right">The second object to compare.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="left" /> is equal to <paramref name="right" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x060013E5 RID: 5093 RVA: 0x0000EBC8 File Offset: 0x0000CDC8
		[Token(Token = "0x60013E5")]
		[Address(RVA = "0x696000", Offset = "0x695400", VA = "0x10696000")]
		public static bool operator ==(FieldInfo left, FieldInfo right)
		{
			return default(bool);
		}

		/// <summary>Indicates whether two <see cref="T:System.Reflection.FieldInfo" /> objects are not equal.</summary>
		/// <param name="left">The first object to compare.</param>
		/// <param name="right">The second object to compare.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="left" /> is not equal to <paramref name="right" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x060013E6 RID: 5094 RVA: 0x0000EBE0 File Offset: 0x0000CDE0
		[Token(Token = "0x60013E6")]
		[Address(RVA = "0x696050", Offset = "0x695450", VA = "0x10696050")]
		public static bool operator !=(FieldInfo left, FieldInfo right)
		{
			return default(bool);
		}
	}
}
