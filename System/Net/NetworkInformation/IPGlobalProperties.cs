using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Net.NetworkInformation
{
	/// <summary>Provides information about the network connectivity of the local computer.</summary>
	// Token: 0x0200020D RID: 525
	[Token(Token = "0x200020D")]
	public abstract class IPGlobalProperties
	{
		// Token: 0x17000284 RID: 644
		// (get) Token: 0x06000CBF RID: 3263 RVA: 0x00006A68 File Offset: 0x00004C68
		[Token(Token = "0x17000284")]
		private static bool PlatformNeedsLibCWorkaround
		{
			[Token(Token = "0x6000CBF")]
			[Address(RVA = "0x73D170", Offset = "0x73C570", VA = "0x1073D170")]
			[CompilerGenerated]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets an object that provides information about the local computer's network connectivity and traffic statistics.</summary>
		/// <returns>A <see cref="T:System.Net.NetworkInformation.IPGlobalProperties" /> object that contains information about the local computer.</returns>
		// Token: 0x06000CC0 RID: 3264 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000CC0")]
		[Address(RVA = "0x73CF70", Offset = "0x73C370", VA = "0x1073CF70")]
		public static IPGlobalProperties GetIPGlobalProperties()
		{
			return null;
		}

		// Token: 0x06000CC1 RID: 3265 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000CC1")]
		[Address(RVA = "0x73D070", Offset = "0x73C470", VA = "0x1073D070")]
		internal static IPGlobalProperties InternalGetIPGlobalProperties()
		{
			return null;
		}

		/// <summary>Gets the domain in which the local computer is registered.</summary>
		/// <returns>A <see cref="T:System.String" /> instance that contains the computer's domain name. If the computer does not belong to a domain, returns <see cref="F:System.String.Empty" />.</returns>
		/// <exception cref="T:System.Net.NetworkInformation.NetworkInformationException">A Win32 function call failed.</exception>
		// Token: 0x17000285 RID: 645
		// (get) Token: 0x06000CC2 RID: 3266
		[Token(Token = "0x17000285")]
		public abstract string DomainName { [Token(Token = "0x6000CC2")] [Address(Slot = "4")] get; }

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.NetworkInformation.IPGlobalProperties" /> class.</summary>
		// Token: 0x06000CC3 RID: 3267 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000CC3")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		protected IPGlobalProperties()
		{
		}

		// Token: 0x04000957 RID: 2391
		[Token(Token = "0x4000957")]
		[CompilerGenerated]
		private static readonly bool <PlatformNeedsLibCWorkaround>k__BackingField;
	}
}
