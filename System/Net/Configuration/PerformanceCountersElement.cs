using System;
using System.Configuration;
using Cpp2IlInjected;

namespace System.Net.Configuration
{
	/// <summary>Represents the performance counter element in the <see langword="System.Net" /> configuration file that determines whether networking performance counters are enabled. This class cannot be inherited.</summary>
	// Token: 0x02000268 RID: 616
	[Token(Token = "0x2000268")]
	public sealed class PerformanceCountersElement : ConfigurationElement
	{
		/// <summary>Instantiates a <see cref="T:System.Net.Configuration.PerformanceCountersElement" /> object.</summary>
		// Token: 0x06000ED7 RID: 3799 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000ED7")]
		[Address(RVA = "0x84D020", Offset = "0x84C420", VA = "0x1084D020")]
		public PerformanceCountersElement()
		{
		}

		// Token: 0x1700030E RID: 782
		// (get) Token: 0x06000ED8 RID: 3800 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700030E")]
		protected override ConfigurationPropertyCollection Properties
		{
			[Token(Token = "0x6000ED8")]
			[Address(RVA = "0x84D050", Offset = "0x84C450", VA = "0x1084D050", Slot = "4")]
			get
			{
				return null;
			}
		}
	}
}
