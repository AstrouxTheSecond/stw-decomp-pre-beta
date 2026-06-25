using System;
using System.Diagnostics;
using System.Dynamic;
using Cpp2IlInjected;

namespace System.Runtime.CompilerServices
{
	/// <summary>Contains helper methods called from dynamically generated methods.</summary>
	// Token: 0x02000242 RID: 578
	[Token(Token = "0x2000242")]
	[DebuggerStepThrough]
	[Attribute(Name = "EditorBrowsableAttribute", RVA = "0x26AB0", Offset = "0x25EB0")]
	public static class RuntimeOps
	{
		/// <summary>Gets the value of an item in an expando object.</summary>
		/// <param name="expando">The expando object.</param>
		/// <param name="indexClass">The class of the expando object.</param>
		/// <param name="index">The index of the member.</param>
		/// <param name="name">The name of the member.</param>
		/// <param name="ignoreCase">true if the name should be matched ignoring case; false otherwise.</param>
		/// <param name="value">The out parameter containing the value of the member.</param>
		/// <returns>True if the member exists in the expando object, otherwise false.</returns>
		// Token: 0x06000ADD RID: 2781 RVA: 0x00005EF8 File Offset: 0x000040F8
		[Token(Token = "0x6000ADD")]
		[Address(RVA = "0xFE24D0", Offset = "0xFE18D0", VA = "0x10FE24D0")]
		[Obsolete]
		[Attribute(Name = "EditorBrowsableAttribute", RVA = "0x26B70", Offset = "0x25F70")]
		[Attribute(Name = "ObsoleteAttribute", RVA = "0x26B70", Offset = "0x25F70")]
		public static bool ExpandoTryGetValue(ExpandoObject expando, object indexClass, int index, string name, bool ignoreCase, out object value)
		{
			return default(bool);
		}

		/// <summary>Sets the value of an item in an expando object.</summary>
		/// <param name="expando">The expando object.</param>
		/// <param name="indexClass">The class of the expando object.</param>
		/// <param name="index">The index of the member.</param>
		/// <param name="value">The value of the member.</param>
		/// <param name="name">The name of the member.</param>
		/// <param name="ignoreCase">true if the name should be matched ignoring case; false otherwise.</param>
		/// <returns>Returns the index for the set member.</returns>
		// Token: 0x06000ADE RID: 2782 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000ADE")]
		[Address(RVA = "0xFE24F0", Offset = "0xFE18F0", VA = "0x10FE24F0")]
		[Obsolete]
		[Attribute(Name = "EditorBrowsableAttribute", RVA = "0x26B70", Offset = "0x25F70")]
		[Attribute(Name = "ObsoleteAttribute", RVA = "0x26B70", Offset = "0x25F70")]
		public static object ExpandoTrySetValue(ExpandoObject expando, object indexClass, int index, object value, string name, bool ignoreCase)
		{
			return null;
		}

		/// <summary>Deletes the value of an item in an expando object.</summary>
		/// <param name="expando">The expando object.</param>
		/// <param name="indexClass">The class of the expando object.</param>
		/// <param name="index">The index of the member.</param>
		/// <param name="name">The name of the member.</param>
		/// <param name="ignoreCase">true if the name should be matched ignoring case; false otherwise.</param>
		/// <returns>true if the item was successfully removed; otherwise, false.</returns>
		// Token: 0x06000ADF RID: 2783 RVA: 0x00005F10 File Offset: 0x00004110
		[Token(Token = "0x6000ADF")]
		[Address(RVA = "0xFE2460", Offset = "0xFE1860", VA = "0x10FE2460")]
		[Obsolete]
		[Attribute(Name = "ObsoleteAttribute", RVA = "0x26C30", Offset = "0x26030")]
		[Attribute(Name = "EditorBrowsableAttribute", RVA = "0x26C30", Offset = "0x26030")]
		public static bool ExpandoTryDeleteValue(ExpandoObject expando, object indexClass, int index, string name, bool ignoreCase)
		{
			return default(bool);
		}

		/// <summary>Checks the version of the Expando object.</summary>
		/// <param name="expando">The Expando object.</param>
		/// <param name="version">The version to check.</param>
		/// <returns>Returns true if the version is equal; otherwise, false.</returns>
		// Token: 0x06000AE0 RID: 2784 RVA: 0x00005F28 File Offset: 0x00004128
		[Token(Token = "0x6000AE0")]
		[Address(RVA = "0xFE2410", Offset = "0xFE1810", VA = "0x10FE2410")]
		[Obsolete]
		[Attribute(Name = "ObsoleteAttribute", RVA = "0x26C30", Offset = "0x26030")]
		[Attribute(Name = "EditorBrowsableAttribute", RVA = "0x26C30", Offset = "0x26030")]
		public static bool ExpandoCheckVersion(ExpandoObject expando, object version)
		{
			return default(bool);
		}

		/// <summary>Promotes an Expando object from one class to a new class.</summary>
		/// <param name="expando">The Expando object.</param>
		/// <param name="oldClass">The old class of the Expando object.</param>
		/// <param name="newClass">The new class of the Expando object.</param>
		// Token: 0x06000AE1 RID: 2785 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000AE1")]
		[Address(RVA = "0xFE2440", Offset = "0xFE1840", VA = "0x10FE2440")]
		[Obsolete]
		[Attribute(Name = "EditorBrowsableAttribute", RVA = "0x26B70", Offset = "0x25F70")]
		[Attribute(Name = "ObsoleteAttribute", RVA = "0x26B70", Offset = "0x25F70")]
		public static void ExpandoPromoteClass(ExpandoObject expando, object oldClass, object newClass)
		{
		}
	}
}
