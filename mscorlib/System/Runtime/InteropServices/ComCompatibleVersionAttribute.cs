using System;
using Cpp2IlInjected;

namespace System.Runtime.InteropServices
{
	/// <summary>Indicates to a COM client that all classes in the current version of an assembly are compatible with classes in an earlier version of the assembly.</summary>
	// Token: 0x02000527 RID: 1319
	[Token(Token = "0x2000527")]
	[AttributeUsage(AttributeTargets.Assembly)]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x6680", Offset = "0x5A80")]
	public sealed class ComCompatibleVersionAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.InteropServices.ComCompatibleVersionAttribute" /> class with the major version, minor version, build, and revision numbers of the assembly.</summary>
		/// <param name="major">The major version number of the assembly.</param>
		/// <param name="minor">The minor version number of the assembly.</param>
		/// <param name="build">The build number of the assembly.</param>
		/// <param name="revision">The revision number of the assembly.</param>
		// Token: 0x060026F0 RID: 9968 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60026F0")]
		[Address(RVA = "0x6902C0", Offset = "0x68F6C0", VA = "0x106902C0")]
		public ComCompatibleVersionAttribute(int major, int minor, int build, int revision)
		{
		}

		// Token: 0x04001712 RID: 5906
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001712")]
		internal int _major;

		// Token: 0x04001713 RID: 5907
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4001713")]
		internal int _minor;

		// Token: 0x04001714 RID: 5908
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4001714")]
		internal int _build;

		// Token: 0x04001715 RID: 5909
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4001715")]
		internal int _revision;
	}
}
