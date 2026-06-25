using System;
using Cpp2IlInjected;

namespace System.Runtime.Versioning
{
	/// <summary>Identifies the version of the .NET Framework that a particular assembly was compiled against.</summary>
	// Token: 0x020003E9 RID: 1001
	[Token(Token = "0x20003E9")]
	[AttributeUsage(AttributeTargets.Assembly)]
	public sealed class TargetFrameworkAttribute : Attribute
	{
		/// <summary>Initializes an instance of the <see cref="T:System.Runtime.Versioning.TargetFrameworkAttribute" /> class by specifying the .NET Framework version against which an assembly was built.</summary>
		/// <param name="frameworkName">The version of the .NET Framework against which the assembly was built.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="frameworkName" /> is <see langword="null" />.</exception>
		// Token: 0x060020B7 RID: 8375 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60020B7")]
		[Address(RVA = "0x35D120", Offset = "0x35C520", VA = "0x1035D120")]
		public TargetFrameworkAttribute(string frameworkName)
		{
		}

		/// <summary>Gets the display name of the .NET Framework version against which an assembly was built.</summary>
		/// <returns>The display name of the .NET Framework version.</returns>
		// Token: 0x1700046B RID: 1131
		// (set) Token: 0x060020B8 RID: 8376 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700046B")]
		public string FrameworkDisplayName
		{
			[Token(Token = "0x60020B8")]
			[Address(RVA = "0x1AC430", Offset = "0x1AB830", VA = "0x101AC430")]
			set
			{
			}
		}

		// Token: 0x04001280 RID: 4736
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001280")]
		private string _frameworkName;

		// Token: 0x04001281 RID: 4737
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4001281")]
		private string _frameworkDisplayName;
	}
}
