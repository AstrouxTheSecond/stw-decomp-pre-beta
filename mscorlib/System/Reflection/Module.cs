using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Reflection
{
	/// <summary>Performs reflection on a module.</summary>
	// Token: 0x0200023F RID: 575
	[Token(Token = "0x200023F")]
	[ComDefaultInterface(typeof(_Module))]
	[Attribute(Name = "ClassInterfaceAttribute", RVA = "0xCD30", Offset = "0xC130")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0xCD30", Offset = "0xC130")]
	[Serializable]
	[StructLayout(0)]
	public abstract class Module : ISerializable, ICustomAttributeProvider, _Module
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Reflection.Module" /> class.</summary>
		// Token: 0x060013EB RID: 5099 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60013EB")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		protected Module()
		{
		}

		/// <summary>Provides an <see cref="T:System.Runtime.Serialization.ISerializable" /> implementation for serialized objects.</summary>
		/// <param name="info">The information and data needed to serialize or deserialize an object.</param>
		/// <param name="context">The context for the serialization.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="info" /> is <see langword="null" />.</exception>
		// Token: 0x060013EC RID: 5100 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60013EC")]
		[Address(RVA = "0xB03270", Offset = "0xB02670", VA = "0x10B03270", Slot = "8")]
		public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Returns the name of the module.</summary>
		/// <returns>A <see langword="String" /> representing the name of this module.</returns>
		// Token: 0x060013ED RID: 5101 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60013ED")]
		[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x060013EE RID: 5102 RVA: 0x0000EBF8 File Offset: 0x0000CDF8
		[Token(Token = "0x60013EE")]
		[Address(RVA = "0xB03240", Offset = "0xB02640", VA = "0x10B03240", Slot = "9")]
		internal virtual Guid GetModuleVersionId()
		{
			return default(Guid);
		}

		// Token: 0x060013EF RID: 5103 RVA: 0x0000EC10 File Offset: 0x0000CE10
		[Token(Token = "0x60013EF")]
		[Address(RVA = "0xB034E0", Offset = "0xB028E0", VA = "0x10B034E0")]
		private static bool filter_by_type_name(Type m, object filterCriteria)
		{
			return default(bool);
		}

		// Token: 0x060013F0 RID: 5104 RVA: 0x0000EC28 File Offset: 0x0000CE28
		[Token(Token = "0x60013F0")]
		[Address(RVA = "0xB03400", Offset = "0xB02800", VA = "0x10B03400")]
		private static bool filter_by_type_name_ignore_case(Type m, object filterCriteria)
		{
			return default(bool);
		}

		// Token: 0x060013F1 RID: 5105 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60013F1")]
		[Address(RVA = "0xB03230", Offset = "0xB02630", VA = "0x10B03230")]
		private string GetGuidInternal()
		{
			return null;
		}

		/// <summary>Determines whether this module and the specified object are equal.</summary>
		/// <param name="o">The object to compare with this instance.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="o" /> is equal to this instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x060013F2 RID: 5106 RVA: 0x0000EC40 File Offset: 0x0000CE40
		[Token(Token = "0x60013F2")]
		[Address(RVA = "0x34FBD0", Offset = "0x34EFD0", VA = "0x1034FBD0", Slot = "0")]
		public override bool Equals(object o)
		{
			return default(bool);
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x060013F3 RID: 5107 RVA: 0x0000EC58 File Offset: 0x0000CE58
		[Token(Token = "0x60013F3")]
		[Address(RVA = "0xAFC140", Offset = "0xAFB540", VA = "0x10AFC140", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>Indicates whether two <see cref="T:System.Reflection.Module" /> objects are equal.</summary>
		/// <param name="left">The first object to compare.</param>
		/// <param name="right">The second object to compare.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="left" /> is equal to <paramref name="right" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x060013F4 RID: 5108 RVA: 0x0000EC70 File Offset: 0x0000CE70
		[Token(Token = "0x60013F4")]
		[Address(RVA = "0x696000", Offset = "0x695400", VA = "0x10696000")]
		public static bool operator ==(Module left, Module right)
		{
			return default(bool);
		}

		/// <summary>Gets the appropriate <see cref="T:System.Reflection.Assembly" /> for this instance of <see cref="T:System.Reflection.Module" />.</summary>
		/// <returns>An <see langword="Assembly" /> object.</returns>
		// Token: 0x17000216 RID: 534
		// (get) Token: 0x060013F5 RID: 5109 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000216")]
		public virtual Assembly Assembly
		{
			[Token(Token = "0x60013F5")]
			[Address(RVA = "0xB035C0", Offset = "0xB029C0", VA = "0x10B035C0", Slot = "10")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets a string representing the name of the module.</summary>
		/// <returns>The module name.</returns>
		// Token: 0x17000217 RID: 535
		// (get) Token: 0x060013F6 RID: 5110 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000217")]
		public virtual string ScopeName
		{
			[Token(Token = "0x60013F6")]
			[Address(RVA = "0xB03680", Offset = "0xB02A80", VA = "0x10B03680", Slot = "11")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets a universally unique identifier (UUID) that can be used to distinguish between two versions of a module.</summary>
		/// <returns>A <see cref="T:System.Guid" /> that can be used to distinguish between two versions of a module.</returns>
		// Token: 0x17000218 RID: 536
		// (get) Token: 0x060013F7 RID: 5111 RVA: 0x0000EC88 File Offset: 0x0000CE88
		[Token(Token = "0x17000218")]
		public virtual Guid ModuleVersionId
		{
			[Token(Token = "0x60013F7")]
			[Address(RVA = "0xB03620", Offset = "0xB02A20", VA = "0x10B03620", Slot = "12")]
			get
			{
				return default(Guid);
			}
		}

		// Token: 0x060013F8 RID: 5112 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60013F8")]
		[Address(RVA = "0xB03120", Offset = "0xB02520", VA = "0x10B03120")]
		private static Exception CreateNIE()
		{
			return null;
		}

		/// <summary>Gets a value indicating whether the object is a resource.</summary>
		/// <returns>
		///   <see langword="true" /> if the object is a resource; otherwise, <see langword="false" />.</returns>
		// Token: 0x060013F9 RID: 5113 RVA: 0x0000ECA0 File Offset: 0x0000CEA0
		[Token(Token = "0x60013F9")]
		[Address(RVA = "0xB03320", Offset = "0xB02720", VA = "0x10B03320", Slot = "13")]
		public virtual bool IsResource()
		{
			return default(bool);
		}

		/// <summary>Returns all custom attributes.</summary>
		/// <param name="inherit">This argument is ignored for objects of this type.</param>
		/// <returns>An array of type <see langword="Object" /> containing all custom attributes.</returns>
		// Token: 0x060013FA RID: 5114 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60013FA")]
		[Address(RVA = "0xB031D0", Offset = "0xB025D0", VA = "0x10B031D0", Slot = "14")]
		public virtual object[] GetCustomAttributes(bool inherit)
		{
			return null;
		}

		/// <summary>Gets custom attributes of the specified type.</summary>
		/// <param name="attributeType">The type of attribute to get.</param>
		/// <param name="inherit">This argument is ignored for objects of this type.</param>
		/// <returns>An array of type <see langword="Object" /> containing all custom attributes of the specified type.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="attributeType" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="attributeType" /> is not a <see cref="T:System.Type" /> object supplied by the runtime. For example, <paramref name="attributeType" /> is a <see cref="T:System.Reflection.Emit.TypeBuilder" /> object.</exception>
		// Token: 0x060013FB RID: 5115 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60013FB")]
		[Address(RVA = "0xB03170", Offset = "0xB02570", VA = "0x10B03170", Slot = "15")]
		public virtual object[] GetCustomAttributes(Type attributeType, bool inherit)
		{
			return null;
		}

		/// <summary>Returns a value that indicates whether the specified attribute type has been applied to this module.</summary>
		/// <param name="attributeType">The type of custom attribute to test for.</param>
		/// <param name="inherit">This argument is ignored for objects of this type.</param>
		/// <returns>
		///   <see langword="true" /> if one or more instances of <paramref name="attributeType" /> have been applied to this module; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="attributeType" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="attributeType" /> is not a <see cref="T:System.Type" /> object supplied by the runtime. For example, <paramref name="attributeType" /> is a <see cref="T:System.Reflection.Emit.TypeBuilder" /> object.</exception>
		// Token: 0x060013FC RID: 5116 RVA: 0x0000ECB8 File Offset: 0x0000CEB8
		[Token(Token = "0x60013FC")]
		[Address(RVA = "0xB032C0", Offset = "0xB026C0", VA = "0x10B032C0", Slot = "16")]
		public virtual bool IsDefined(Type attributeType, bool inherit)
		{
			return default(bool);
		}

		// Token: 0x060013FD RID: 5117 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60013FD")]
		[Address(RVA = "0xB03380", Offset = "0xB02780", VA = "0x10B03380")]
		static Module()
		{
		}

		/// <summary>A <see langword="TypeFilter" /> object that filters the list of types defined in this module based upon the name. This field is case-sensitive and read-only.</summary>
		// Token: 0x04000B13 RID: 2835
		[Token(Token = "0x4000B13")]
		public static readonly TypeFilter FilterTypeName;

		/// <summary>A <see langword="TypeFilter" /> object that filters the list of types defined in this module based upon the name. This field is case-insensitive and read-only.</summary>
		// Token: 0x04000B14 RID: 2836
		[Token(Token = "0x4000B14")]
		public static readonly TypeFilter FilterTypeNameIgnoreCase;

		// Token: 0x04000B15 RID: 2837
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000B15")]
		internal IntPtr _impl;

		// Token: 0x04000B16 RID: 2838
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000B16")]
		internal Assembly assembly;

		// Token: 0x04000B17 RID: 2839
		[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000B17")]
		internal string fqname;

		// Token: 0x04000B18 RID: 2840
		[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000B18")]
		internal string name;

		// Token: 0x04000B19 RID: 2841
		[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000B19")]
		internal string scopename;

		// Token: 0x04000B1A RID: 2842
		[Cpp2IlInjected.FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000B1A")]
		internal bool is_resource;

		// Token: 0x04000B1B RID: 2843
		[Cpp2IlInjected.FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000B1B")]
		internal int token;

		// Token: 0x04000B1C RID: 2844
		[Token(Token = "0x4000B1C")]
		private const BindingFlags defaultBindingFlags = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public;
	}
}
