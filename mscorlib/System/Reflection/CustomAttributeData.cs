using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace System.Reflection
{
	/// <summary>Provides access to custom attribute data for assemblies, modules, types, members and parameters that are loaded into the reflection-only context.</summary>
	// Token: 0x02000234 RID: 564
	[Token(Token = "0x2000234")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public class CustomAttributeData
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Reflection.CustomAttributeData" /> class.</summary>
		// Token: 0x0600139B RID: 5019 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600139B")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		protected CustomAttributeData()
		{
		}

		// Token: 0x0600139C RID: 5020 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600139C")]
		[Address(RVA = "0xAFE2A0", Offset = "0xAFD6A0", VA = "0x10AFE2A0")]
		internal CustomAttributeData(ConstructorInfo ctorInfo, Assembly assembly, IntPtr data, uint data_length)
		{
		}

		// Token: 0x0600139D RID: 5021 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600139D")]
		[Address(RVA = "0xAFDC30", Offset = "0xAFD030", VA = "0x10AFDC30")]
		private static void ResolveArgumentsInternal(ConstructorInfo ctor, Assembly assembly, IntPtr data, uint data_length, out object[] ctorArgs, out object[] namedArgs)
		{
		}

		// Token: 0x0600139E RID: 5022 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600139E")]
		[Address(RVA = "0xAFDC50", Offset = "0xAFD050", VA = "0x10AFDC50")]
		private void ResolveArguments()
		{
		}

		/// <summary>Gets a <see cref="T:System.Reflection.ConstructorInfo" /> object that represents the constructor that would have initialized the custom attribute.</summary>
		/// <returns>An object that represents the constructor that would have initialized the custom attribute represented by the current instance of the <see cref="T:System.Reflection.CustomAttributeData" /> class.</returns>
		// Token: 0x17000203 RID: 515
		// (get) Token: 0x0600139F RID: 5023 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000203")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
		public virtual ConstructorInfo Constructor
		{
			[Token(Token = "0x600139F")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0", Slot = "4")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the list of positional arguments specified for the attribute instance represented by the <see cref="T:System.Reflection.CustomAttributeData" /> object.</summary>
		/// <returns>A collection of structures that represent the positional arguments specified for the custom attribute instance.</returns>
		// Token: 0x17000204 RID: 516
		// (get) Token: 0x060013A0 RID: 5024 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000204")]
		[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
		public virtual IList<CustomAttributeTypedArgument> ConstructorArguments
		{
			[Token(Token = "0x60013A0")]
			[Address(RVA = "0xAFE310", Offset = "0xAFD710", VA = "0x10AFE310", Slot = "5")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the list of named arguments specified for the attribute instance represented by the <see cref="T:System.Reflection.CustomAttributeData" /> object.</summary>
		/// <returns>A collection of structures that represent the named arguments specified for the custom attribute instance.</returns>
		// Token: 0x17000205 RID: 517
		// (get) Token: 0x060013A1 RID: 5025 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000205")]
		public virtual IList<CustomAttributeNamedArgument> NamedArguments
		{
			[Token(Token = "0x60013A1")]
			[Address(RVA = "0xAFE330", Offset = "0xAFD730", VA = "0x10AFE330", Slot = "6")]
			get
			{
				return null;
			}
		}

		/// <summary>Returns a list of <see cref="T:System.Reflection.CustomAttributeData" /> objects representing data about the attributes that have been applied to the target assembly.</summary>
		/// <param name="target">The assembly whose custom attribute data is to be retrieved.</param>
		/// <returns>A list of objects that represent data about the attributes that have been applied to the target assembly.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="target" /> is <see langword="null" />.</exception>
		// Token: 0x060013A2 RID: 5026 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60013A2")]
		[Address(RVA = "0xAFD810", Offset = "0xAFCC10", VA = "0x10AFD810")]
		public static IList<CustomAttributeData> GetCustomAttributes(Assembly target)
		{
			return null;
		}

		/// <summary>Returns a list of <see cref="T:System.Reflection.CustomAttributeData" /> objects representing data about the attributes that have been applied to the target member.</summary>
		/// <param name="target">The member whose attribute data is to be retrieved.</param>
		/// <returns>A list of objects that represent data about the attributes that have been applied to the target member.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="target" /> is <see langword="null" />.</exception>
		// Token: 0x060013A3 RID: 5027 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60013A3")]
		[Address(RVA = "0xAFD860", Offset = "0xAFCC60", VA = "0x10AFD860")]
		public static IList<CustomAttributeData> GetCustomAttributes(MemberInfo target)
		{
			return null;
		}

		// Token: 0x060013A4 RID: 5028 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60013A4")]
		[Address(RVA = "0xAFD720", Offset = "0xAFCB20", VA = "0x10AFD720")]
		internal static IList<CustomAttributeData> GetCustomAttributesInternal(RuntimeType target)
		{
			return null;
		}

		/// <summary>Returns a list of <see cref="T:System.Reflection.CustomAttributeData" /> objects representing data about the attributes that have been applied to the target module.</summary>
		/// <param name="target">The module whose custom attribute data is to be retrieved.</param>
		/// <returns>A list of objects that represent data about the attributes that have been applied to the target module.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="target" /> is <see langword="null" />.</exception>
		// Token: 0x060013A5 RID: 5029 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60013A5")]
		[Address(RVA = "0xAFD7C0", Offset = "0xAFCBC0", VA = "0x10AFD7C0")]
		public static IList<CustomAttributeData> GetCustomAttributes(Module target)
		{
			return null;
		}

		/// <summary>Returns a list of <see cref="T:System.Reflection.CustomAttributeData" /> objects representing data about the attributes that have been applied to the target parameter.</summary>
		/// <param name="target">The parameter whose attribute data is to be retrieved.</param>
		/// <returns>A list of objects that represent data about the attributes that have been applied to the target parameter.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="target" /> is <see langword="null" />.</exception>
		// Token: 0x060013A6 RID: 5030 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60013A6")]
		[Address(RVA = "0xAFD770", Offset = "0xAFCB70", VA = "0x10AFD770")]
		public static IList<CustomAttributeData> GetCustomAttributes(ParameterInfo target)
		{
			return null;
		}

		/// <summary>Gets the type of the attribute.</summary>
		/// <returns>The type of the attribute.</returns>
		// Token: 0x17000206 RID: 518
		// (get) Token: 0x060013A7 RID: 5031 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000206")]
		public Type AttributeType
		{
			[Token(Token = "0x60013A7")]
			[Address(RVA = "0x2121C0", Offset = "0x2115C0", VA = "0x102121C0")]
			get
			{
				return null;
			}
		}

		/// <summary>Returns a string representation of the custom attribute.</summary>
		/// <returns>A string value that represents the custom attribute.</returns>
		// Token: 0x060013A8 RID: 5032 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60013A8")]
		[Address(RVA = "0xAFDD60", Offset = "0xAFD160", VA = "0x10AFDD60", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x060013A9 RID: 5033 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60013A9")]
		[Address(RVA = "0xBDE610", Offset = "0xBDDA10", VA = "0x10BDE610")]
		private static T[] UnboxValues<T>(object[] values)
		{
			return null;
		}

		/// <summary>Returns a value that indicates whether this instance is equal to a specified object.</summary>
		/// <param name="obj">An object to compare with this instance, or <see langword="null" />.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="obj" /> is equal to the current instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x060013AA RID: 5034 RVA: 0x0000E9B8 File Offset: 0x0000CBB8
		[Token(Token = "0x60013AA")]
		[Address(RVA = "0xAFD420", Offset = "0xAFC820", VA = "0x10AFD420", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		/// <summary>Serves as a hash function for a particular type.</summary>
		/// <returns>A hash code for the current <see cref="T:System.Object" />.</returns>
		// Token: 0x060013AB RID: 5035 RVA: 0x0000E9D0 File Offset: 0x0000CBD0
		[Token(Token = "0x60013AB")]
		[Address(RVA = "0xAFD8B0", Offset = "0xAFCCB0", VA = "0x10AFD8B0", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x04000AF7 RID: 2807
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000AF7")]
		private ConstructorInfo ctorInfo;

		// Token: 0x04000AF8 RID: 2808
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000AF8")]
		private IList<CustomAttributeTypedArgument> ctorArgs;

		// Token: 0x04000AF9 RID: 2809
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000AF9")]
		private IList<CustomAttributeNamedArgument> namedArgs;

		// Token: 0x04000AFA RID: 2810
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000AFA")]
		private CustomAttributeData.LazyCAttrData lazyData;

		// Token: 0x02000235 RID: 565
		[Token(Token = "0x2000235")]
		private class LazyCAttrData
		{
			// Token: 0x060013AC RID: 5036 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60013AC")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
			public LazyCAttrData()
			{
			}

			// Token: 0x04000AFB RID: 2811
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000AFB")]
			internal Assembly assembly;

			// Token: 0x04000AFC RID: 2812
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000AFC")]
			internal IntPtr data;

			// Token: 0x04000AFD RID: 2813
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000AFD")]
			internal uint data_length;
		}
	}
}
