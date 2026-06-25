using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Text;
using Cpp2IlInjected;

namespace System.Reflection
{
	/// <summary>Discovers the attributes of a parameter and provides access to parameter metadata.</summary>
	// Token: 0x02000258 RID: 600
	[Token(Token = "0x2000258")]
	[Attribute(Name = "ClassInterfaceAttribute", RVA = "0xD590", Offset = "0xC990")]
	[ComDefaultInterface(typeof(_ParameterInfo))]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0xD590", Offset = "0xC990")]
	[Serializable]
	[StructLayout(0)]
	public class ParameterInfo : ICustomAttributeProvider, IObjectReference, _ParameterInfo
	{
		/// <summary>Initializes a new instance of the <see langword="ParameterInfo" /> class.</summary>
		// Token: 0x060014DC RID: 5340 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60014DC")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		protected ParameterInfo()
		{
		}

		/// <summary>Gets the parameter type and name represented as a string.</summary>
		/// <returns>A string containing the type and the name of the parameter.</returns>
		// Token: 0x060014DD RID: 5341 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60014DD")]
		[Address(RVA = "0xB08130", Offset = "0xB07530", VA = "0x10B08130", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x060014DE RID: 5342 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60014DE")]
		[Address(RVA = "0xB07BC0", Offset = "0xB06FC0", VA = "0x10B07BC0")]
		internal static void FormatParameters(StringBuilder sb, ParameterInfo[] p, CallingConventions callingConvention, bool serialization)
		{
		}

		/// <summary>Gets the <see langword="Type" /> of this parameter.</summary>
		/// <returns>The <see langword="Type" /> object that represents the <see langword="Type" /> of this parameter.</returns>
		// Token: 0x1700024F RID: 591
		// (get) Token: 0x060014DF RID: 5343 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700024F")]
		public virtual Type ParameterType
		{
			[Token(Token = "0x60014DF")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0", Slot = "8")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the attributes for this parameter.</summary>
		/// <returns>A <see langword="ParameterAttributes" /> object representing the attributes for this parameter.</returns>
		// Token: 0x17000250 RID: 592
		// (get) Token: 0x060014E0 RID: 5344 RVA: 0x0000F0F0 File Offset: 0x0000D2F0
		[Token(Token = "0x17000250")]
		public virtual ParameterAttributes Attributes
		{
			[Token(Token = "0x60014E0")]
			[Address(RVA = "0x1A9B00", Offset = "0x1A8F00", VA = "0x101A9B00", Slot = "9")]
			get
			{
				return ParameterAttributes.None;
			}
		}

		/// <summary>Gets a value indicating whether this is an input parameter.</summary>
		/// <returns>
		///   <see langword="true" /> if the parameter is an input parameter; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000251 RID: 593
		// (get) Token: 0x060014E1 RID: 5345 RVA: 0x0000F108 File Offset: 0x0000D308
		[Token(Token = "0x17000251")]
		public bool IsIn
		{
			[Token(Token = "0x60014E1")]
			[Address(RVA = "0xB08330", Offset = "0xB07730", VA = "0x10B08330")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value indicating whether this parameter is optional.</summary>
		/// <returns>
		///   <see langword="true" /> if the parameter is optional; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000252 RID: 594
		// (get) Token: 0x060014E2 RID: 5346 RVA: 0x0000F120 File Offset: 0x0000D320
		[Token(Token = "0x17000252")]
		public bool IsOptional
		{
			[Token(Token = "0x60014E2")]
			[Address(RVA = "0xB08350", Offset = "0xB07750", VA = "0x10B08350")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value indicating whether this is an output parameter.</summary>
		/// <returns>
		///   <see langword="true" /> if the parameter is an output parameter; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000253 RID: 595
		// (get) Token: 0x060014E3 RID: 5347 RVA: 0x0000F138 File Offset: 0x0000D338
		[Token(Token = "0x17000253")]
		public bool IsOut
		{
			[Token(Token = "0x60014E3")]
			[Address(RVA = "0xB08380", Offset = "0xB07780", VA = "0x10B08380")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value indicating whether this is a <see langword="Retval" /> parameter.</summary>
		/// <returns>
		///   <see langword="true" /> if the parameter is a <see langword="Retval" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000254 RID: 596
		// (get) Token: 0x060014E4 RID: 5348 RVA: 0x0000F150 File Offset: 0x0000D350
		[Token(Token = "0x17000254")]
		public bool IsRetval
		{
			[Token(Token = "0x60014E4")]
			[Address(RVA = "0xB083B0", Offset = "0xB077B0", VA = "0x10B083B0")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets a value indicating the member in which the parameter is implemented.</summary>
		/// <returns>The member which implanted the parameter represented by this <see cref="T:System.Reflection.ParameterInfo" />.</returns>
		// Token: 0x17000255 RID: 597
		// (get) Token: 0x060014E5 RID: 5349 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000255")]
		public virtual MemberInfo Member
		{
			[Token(Token = "0x60014E5")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0", Slot = "10")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the name of the parameter.</summary>
		/// <returns>The simple name of this parameter.</returns>
		// Token: 0x17000256 RID: 598
		// (get) Token: 0x060014E6 RID: 5350 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000256")]
		public virtual string Name
		{
			[Token(Token = "0x60014E6")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570", Slot = "11")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the zero-based position of the parameter in the formal parameter list.</summary>
		/// <returns>An integer representing the position this parameter occupies in the parameter list.</returns>
		// Token: 0x17000257 RID: 599
		// (get) Token: 0x060014E7 RID: 5351 RVA: 0x0000F168 File Offset: 0x0000D368
		[Token(Token = "0x17000257")]
		public virtual int Position
		{
			[Token(Token = "0x60014E7")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10", Slot = "12")]
			get
			{
				return 0;
			}
		}

		// Token: 0x060014E8 RID: 5352 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60014E8")]
		[Address(RVA = "0xB07D90", Offset = "0xB07190", VA = "0x10B07D90")]
		internal object[] GetPseudoCustomAttributes()
		{
			return null;
		}

		// Token: 0x060014E9 RID: 5353 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60014E9")]
		[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
		internal object GetDefaultValueImpl()
		{
			return null;
		}

		/// <summary>Gets a value indicating the default value if the parameter has a default value.</summary>
		/// <returns>The default value of the parameter, or <see cref="F:System.DBNull.Value" /> if the parameter has no default value.</returns>
		// Token: 0x17000258 RID: 600
		// (get) Token: 0x060014EA RID: 5354 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000258")]
		public virtual object DefaultValue
		{
			[Token(Token = "0x60014EA")]
			[Address(RVA = "0xB082E0", Offset = "0xB076E0", VA = "0x10B082E0", Slot = "13")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets all the custom attributes defined on this parameter.</summary>
		/// <param name="inherit">This argument is ignored for objects of this type.</param>
		/// <returns>An array that contains all the custom attributes applied to this parameter.</returns>
		/// <exception cref="T:System.TypeLoadException">A custom attribute type could not be loaded.</exception>
		// Token: 0x060014EB RID: 5355 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60014EB")]
		[Address(RVA = "0xB07D30", Offset = "0xB07130", VA = "0x10B07D30", Slot = "14")]
		public virtual object[] GetCustomAttributes(bool inherit)
		{
			return null;
		}

		/// <summary>Gets the custom attributes of the specified type or its derived types that are applied to this parameter.</summary>
		/// <param name="attributeType">The custom attributes identified by type.</param>
		/// <param name="inherit">This argument is ignored for objects of this type.</param>
		/// <returns>An array that contains the custom attributes of the specified type or its derived types.</returns>
		/// <exception cref="T:System.ArgumentException">The type must be a type provided by the underlying runtime system.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="attributeType" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.TypeLoadException">A custom attribute type could not be loaded.</exception>
		// Token: 0x060014EC RID: 5356 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60014EC")]
		[Address(RVA = "0xB07D60", Offset = "0xB07160", VA = "0x10B07D60", Slot = "15")]
		public virtual object[] GetCustomAttributes(Type attributeType, bool inherit)
		{
			return null;
		}

		/// <summary>Returns the real object that should be deserialized instead of the object that the serialized stream specifies.</summary>
		/// <param name="context">The serialized stream from which the current object is deserialized.</param>
		/// <returns>The actual object that is put into the graph.</returns>
		/// <exception cref="T:System.Runtime.Serialization.SerializationException">The parameter's position in the parameter list of its associated member is not valid for that member's type.</exception>
		// Token: 0x060014ED RID: 5357 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60014ED")]
		[Address(RVA = "0xB08030", Offset = "0xB07430", VA = "0x10B08030", Slot = "7")]
		public object GetRealObject(StreamingContext context)
		{
			return null;
		}

		/// <summary>Determines whether the custom attribute of the specified type or its derived types is applied to this parameter.</summary>
		/// <param name="attributeType">The <see langword="Type" /> object to search for.</param>
		/// <param name="inherit">This argument is ignored for objects of this type.</param>
		/// <returns>
		///   <see langword="true" /> if one or more instances of <paramref name="attributeType" /> or its derived types are applied to this parameter; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="attributeType" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="attributeType" /> is not a <see cref="T:System.Type" /> object supplied by the common language runtime.</exception>
		// Token: 0x060014EE RID: 5358 RVA: 0x0000F180 File Offset: 0x0000D380
		[Token(Token = "0x60014EE")]
		[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "16")]
		public virtual bool IsDefined(Type attributeType, bool inherit)
		{
			return default(bool);
		}

		// Token: 0x060014EF RID: 5359 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60014EF")]
		[Address(RVA = "0xB08080", Offset = "0xB07480", VA = "0x10B08080")]
		internal static ParameterInfo New(ParameterInfo pinfo, MemberInfo member)
		{
			return null;
		}

		/// <summary>The <see langword="Type" /> of the parameter.</summary>
		// Token: 0x04000B49 RID: 2889
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000B49")]
		protected Type ClassImpl;

		/// <summary>The default value of the parameter.</summary>
		// Token: 0x04000B4A RID: 2890
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000B4A")]
		protected object DefaultValueImpl;

		/// <summary>The member in which the field is implemented.</summary>
		// Token: 0x04000B4B RID: 2891
		[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000B4B")]
		protected MemberInfo MemberImpl;

		/// <summary>The name of the parameter.</summary>
		// Token: 0x04000B4C RID: 2892
		[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000B4C")]
		protected string NameImpl;

		/// <summary>The zero-based position of the parameter in the parameter list.</summary>
		// Token: 0x04000B4D RID: 2893
		[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000B4D")]
		protected int PositionImpl;

		/// <summary>The attributes of the parameter.</summary>
		// Token: 0x04000B4E RID: 2894
		[Cpp2IlInjected.FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000B4E")]
		protected ParameterAttributes AttrsImpl;

		// Token: 0x04000B4F RID: 2895
		[Cpp2IlInjected.FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000B4F")]
		internal MarshalAsAttribute marshalAs;
	}
}
