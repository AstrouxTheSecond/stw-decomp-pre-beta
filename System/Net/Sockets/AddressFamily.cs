using System;
using Cpp2IlInjected;

namespace System.Net.Sockets
{
	/// <summary>Specifies the addressing scheme that an instance of the <see cref="T:System.Net.Sockets.Socket" /> class can use.</summary>
	// Token: 0x020001E9 RID: 489
	[Token(Token = "0x20001E9")]
	public enum AddressFamily
	{
		/// <summary>Unknown address family.</summary>
		// Token: 0x040007EC RID: 2028
		[Token(Token = "0x40007EC")]
		Unknown = -1,
		/// <summary>Unspecified address family.</summary>
		// Token: 0x040007ED RID: 2029
		[Token(Token = "0x40007ED")]
		Unspecified,
		/// <summary>Unix local to host address.</summary>
		// Token: 0x040007EE RID: 2030
		[Token(Token = "0x40007EE")]
		Unix,
		/// <summary>Address for IP version 4.</summary>
		// Token: 0x040007EF RID: 2031
		[Token(Token = "0x40007EF")]
		InterNetwork,
		/// <summary>ARPANET IMP address.</summary>
		// Token: 0x040007F0 RID: 2032
		[Token(Token = "0x40007F0")]
		ImpLink,
		/// <summary>Address for PUP protocols.</summary>
		// Token: 0x040007F1 RID: 2033
		[Token(Token = "0x40007F1")]
		Pup,
		/// <summary>Address for MIT CHAOS protocols.</summary>
		// Token: 0x040007F2 RID: 2034
		[Token(Token = "0x40007F2")]
		Chaos,
		/// <summary>Address for Xerox NS protocols.</summary>
		// Token: 0x040007F3 RID: 2035
		[Token(Token = "0x40007F3")]
		NS,
		/// <summary>IPX or SPX address.</summary>
		// Token: 0x040007F4 RID: 2036
		[Token(Token = "0x40007F4")]
		Ipx = 6,
		/// <summary>Address for ISO protocols.</summary>
		// Token: 0x040007F5 RID: 2037
		[Token(Token = "0x40007F5")]
		Iso,
		/// <summary>Address for OSI protocols.</summary>
		// Token: 0x040007F6 RID: 2038
		[Token(Token = "0x40007F6")]
		Osi = 7,
		/// <summary>European Computer Manufacturers Association (ECMA) address.</summary>
		// Token: 0x040007F7 RID: 2039
		[Token(Token = "0x40007F7")]
		Ecma,
		/// <summary>Address for Datakit protocols.</summary>
		// Token: 0x040007F8 RID: 2040
		[Token(Token = "0x40007F8")]
		DataKit,
		/// <summary>Addresses for CCITT protocols, such as X.25.</summary>
		// Token: 0x040007F9 RID: 2041
		[Token(Token = "0x40007F9")]
		Ccitt,
		/// <summary>IBM SNA address.</summary>
		// Token: 0x040007FA RID: 2042
		[Token(Token = "0x40007FA")]
		Sna,
		/// <summary>DECnet address.</summary>
		// Token: 0x040007FB RID: 2043
		[Token(Token = "0x40007FB")]
		DecNet,
		/// <summary>Direct data-link interface address.</summary>
		// Token: 0x040007FC RID: 2044
		[Token(Token = "0x40007FC")]
		DataLink,
		/// <summary>LAT address.</summary>
		// Token: 0x040007FD RID: 2045
		[Token(Token = "0x40007FD")]
		Lat,
		/// <summary>NSC Hyperchannel address.</summary>
		// Token: 0x040007FE RID: 2046
		[Token(Token = "0x40007FE")]
		HyperChannel,
		/// <summary>AppleTalk address.</summary>
		// Token: 0x040007FF RID: 2047
		[Token(Token = "0x40007FF")]
		AppleTalk,
		/// <summary>NetBios address.</summary>
		// Token: 0x04000800 RID: 2048
		[Token(Token = "0x4000800")]
		NetBios,
		/// <summary>VoiceView address.</summary>
		// Token: 0x04000801 RID: 2049
		[Token(Token = "0x4000801")]
		VoiceView,
		/// <summary>FireFox address.</summary>
		// Token: 0x04000802 RID: 2050
		[Token(Token = "0x4000802")]
		FireFox,
		/// <summary>Banyan address.</summary>
		// Token: 0x04000803 RID: 2051
		[Token(Token = "0x4000803")]
		Banyan = 21,
		/// <summary>Native ATM services address.</summary>
		// Token: 0x04000804 RID: 2052
		[Token(Token = "0x4000804")]
		Atm,
		/// <summary>Address for IP version 6.</summary>
		// Token: 0x04000805 RID: 2053
		[Token(Token = "0x4000805")]
		InterNetworkV6,
		/// <summary>Address for Microsoft cluster products.</summary>
		// Token: 0x04000806 RID: 2054
		[Token(Token = "0x4000806")]
		Cluster,
		/// <summary>IEEE 1284.4 workgroup address.</summary>
		// Token: 0x04000807 RID: 2055
		[Token(Token = "0x4000807")]
		Ieee12844,
		/// <summary>IrDA address.</summary>
		// Token: 0x04000808 RID: 2056
		[Token(Token = "0x4000808")]
		Irda,
		/// <summary>Address for Network Designers OSI gateway-enabled protocols.</summary>
		// Token: 0x04000809 RID: 2057
		[Token(Token = "0x4000809")]
		NetworkDesigners = 28,
		/// <summary>MAX address.</summary>
		// Token: 0x0400080A RID: 2058
		[Token(Token = "0x400080A")]
		Max
	}
}
