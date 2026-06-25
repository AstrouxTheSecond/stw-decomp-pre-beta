using System;
using Cpp2IlInjected;

namespace System.Runtime.CompilerServices
{
	/// <summary>Specifies that types that are ordinarily visible only within the current assembly are visible to a specified assembly.</summary>
	// Token: 0x02000506 RID: 1286
	[Token(Token = "0x2000506")]
	[AttributeUsage(AttributeTargets.Assembly)]
	public sealed class InternalsVisibleToAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.CompilerServices.InternalsVisibleToAttribute" /> class with the name of the specified friend assembly.</summary>
		/// <param name="assemblyName">The name of a friend assembly.</param>
		// Token: 0x060026B6 RID: 9910 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60026B6")]
		[Address(RVA = "0x692ED0", Offset = "0x6922D0", VA = "0x10692ED0")]
		public InternalsVisibleToAttribute(string assemblyName)
		{
		}

		/// <summary>Gets the name of the friend assembly to which all types and type members that are marked with the <see langword="internal" /> keyword are to be made visible.</summary>
		/// <returns>A string that represents the name of the friend assembly.</returns>
		// Token: 0x170005B0 RID: 1456
		// (get) Token: 0x060026B7 RID: 9911 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170005B0")]
		public string AssemblyName
		{
			[Token(Token = "0x60026B7")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		/// <summary>This property is not implemented.</summary>
		/// <returns>This property does not return a value.</returns>
		// Token: 0x170005B1 RID: 1457
		// (get) Token: 0x060026B8 RID: 9912 RVA: 0x000152B8 File Offset: 0x000134B8
		// (set) Token: 0x060026B9 RID: 9913 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170005B1")]
		public bool AllInternalsVisible
		{
			[Token(Token = "0x60026B8")]
			[Address(RVA = "0x31F630", Offset = "0x31EA30", VA = "0x1031F630")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60026B9")]
			[Address(RVA = "0x31F9B0", Offset = "0x31EDB0", VA = "0x1031F9B0")]
			set
			{
			}
		}

		// Token: 0x0400168B RID: 5771
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400168B")]
		private string _assemblyName;

		// Token: 0x0400168C RID: 5772
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400168C")]
		private bool _allInternalsVisible;
	}
}
