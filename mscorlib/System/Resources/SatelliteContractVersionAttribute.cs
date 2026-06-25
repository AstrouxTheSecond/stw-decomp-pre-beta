using System;
using Cpp2IlInjected;

namespace System.Resources
{
	/// <summary>Instructs a <see cref="T:System.Resources.ResourceManager" /> object to ask for a particular version of a satellite assembly.</summary>
	// Token: 0x020001F8 RID: 504
	[Token(Token = "0x20001F8")]
	[AttributeUsage(AttributeTargets.Assembly)]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x4A50", Offset = "0x3E50")]
	public sealed class SatelliteContractVersionAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Resources.SatelliteContractVersionAttribute" /> class.</summary>
		/// <param name="version">A string that specifies the version of the satellite assemblies to load.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="version" /> parameter is <see langword="null" />.</exception>
		// Token: 0x060012AB RID: 4779 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60012AB")]
		[Address(RVA = "0x6A0110", Offset = "0x69F510", VA = "0x106A0110")]
		public SatelliteContractVersionAttribute(string version)
		{
		}

		/// <summary>Gets the version of the satellite assemblies with the required resources.</summary>
		/// <returns>A string that contains the version of the satellite assemblies with the required resources.</returns>
		// Token: 0x170001DB RID: 475
		// (get) Token: 0x060012AC RID: 4780 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170001DB")]
		public string Version
		{
			[Token(Token = "0x60012AC")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		// Token: 0x040009E1 RID: 2529
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40009E1")]
		private string _version;
	}
}
