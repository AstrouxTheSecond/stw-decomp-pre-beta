using System;
using System.Reflection;
using Cpp2IlInjected;

namespace System.Runtime.InteropServices
{
	/// <summary>Indicates that the attributed method is exposed by an unmanaged dynamic-link library (DLL) as a static entry point.</summary>
	// Token: 0x02000525 RID: 1317
	[Token(Token = "0x2000525")]
	[AttributeUsage(AttributeTargets.Method)]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x24B60", Offset = "0x23F60")]
	public sealed class DllImportAttribute : Attribute
	{
		// Token: 0x060026EA RID: 9962 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60026EA")]
		[Address(RVA = "0x691700", Offset = "0x690B00", VA = "0x10691700")]
		internal static Attribute GetCustomAttribute(RuntimeMethodInfo method)
		{
			return null;
		}

		// Token: 0x060026EB RID: 9963 RVA: 0x000153C0 File Offset: 0x000135C0
		[Token(Token = "0x60026EB")]
		[Address(RVA = "0x691920", Offset = "0x690D20", VA = "0x10691920")]
		internal static bool IsDefined(RuntimeMethodInfo method)
		{
			return default(bool);
		}

		// Token: 0x060026EC RID: 9964 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60026EC")]
		[Address(RVA = "0x691950", Offset = "0x690D50", VA = "0x10691950")]
		internal DllImportAttribute(string dllName, string entryPoint, CharSet charSet, bool exactSpelling, bool setLastError, bool preserveSig, CallingConvention callingConvention, bool bestFitMapping, bool throwOnUnmappableChar)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.InteropServices.DllImportAttribute" /> class with the name of the DLL containing the method to import.</summary>
		/// <param name="dllName">The name of the DLL that contains the unmanaged method. This can include an assembly display name, if the DLL is included in an assembly.</param>
		// Token: 0x060026ED RID: 9965 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60026ED")]
		[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
		public DllImportAttribute(string dllName)
		{
		}

		/// <summary>Gets the name of the DLL file that contains the entry point.</summary>
		/// <returns>The name of the DLL file that contains the entry point.</returns>
		// Token: 0x170005B3 RID: 1459
		// (get) Token: 0x060026EE RID: 9966 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170005B3")]
		public string Value
		{
			[Token(Token = "0x60026EE")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		// Token: 0x04001708 RID: 5896
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001708")]
		internal string _val;

		/// <summary>Indicates the name or ordinal of the DLL entry point to be called.</summary>
		// Token: 0x04001709 RID: 5897
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4001709")]
		public string EntryPoint;

		/// <summary>Indicates how to marshal string parameters to the method and controls name mangling.</summary>
		// Token: 0x0400170A RID: 5898
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400170A")]
		public CharSet CharSet;

		/// <summary>Indicates whether the callee calls the <see langword="SetLastError" /> Win32 API function before returning from the attributed method.</summary>
		// Token: 0x0400170B RID: 5899
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400170B")]
		public bool SetLastError;

		/// <summary>Controls whether the <see cref="F:System.Runtime.InteropServices.DllImportAttribute.CharSet" /> field causes the common language runtime to search an unmanaged DLL for entry-point names other than the one specified.</summary>
		// Token: 0x0400170C RID: 5900
		[FieldOffset(Offset = "0x15")]
		[Token(Token = "0x400170C")]
		public bool ExactSpelling;

		/// <summary>Indicates whether unmanaged methods that have <see langword="HRESULT" /> or <see langword="retval" /> return values are directly translated or whether <see langword="HRESULT" /> or <see langword="retval" /> return values are automatically converted to exceptions.</summary>
		// Token: 0x0400170D RID: 5901
		[FieldOffset(Offset = "0x16")]
		[Token(Token = "0x400170D")]
		public bool PreserveSig;

		/// <summary>Indicates the calling convention of an entry point.</summary>
		// Token: 0x0400170E RID: 5902
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400170E")]
		public CallingConvention CallingConvention;

		/// <summary>Enables or disables best-fit mapping behavior when converting Unicode characters to ANSI characters.</summary>
		// Token: 0x0400170F RID: 5903
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400170F")]
		public bool BestFitMapping;

		/// <summary>Enables or disables the throwing of an exception on an unmappable Unicode character that is converted to an ANSI "?" character.</summary>
		// Token: 0x04001710 RID: 5904
		[FieldOffset(Offset = "0x1D")]
		[Token(Token = "0x4001710")]
		public bool ThrowOnUnmappableChar;
	}
}
