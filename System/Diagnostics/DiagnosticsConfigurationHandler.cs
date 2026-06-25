using System;
using System.Configuration;
using System.Xml;
using Cpp2IlInjected;

namespace System.Diagnostics
{
	/// <summary>Handles the diagnostics section of configuration files.</summary>
	// Token: 0x0200026F RID: 623
	[Token(Token = "0x200026F")]
	[Obsolete]
	public class DiagnosticsConfigurationHandler : IConfigurationSectionHandler
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Diagnostics.DiagnosticsConfigurationHandler" /> class.</summary>
		// Token: 0x06000EE2 RID: 3810 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000EE2")]
		[Address(RVA = "0x848970", Offset = "0x847D70", VA = "0x10848970")]
		public DiagnosticsConfigurationHandler()
		{
		}

		/// <summary>Parses the configuration settings for the &lt;system.diagnostics&gt; Element section of configuration files.</summary>
		/// <param name="parent">The object inherited from the parent path</param>
		/// <param name="configContext">Reserved. Used in ASP.NET to convey the virtual path of the configuration being evaluated.</param>
		/// <param name="section">The root XML node at the section to handle.</param>
		/// <returns>A new configuration object, in the form of a <see cref="T:System.Collections.Hashtable" />.</returns>
		/// <exception cref="T:System.Configuration.ConfigurationErrorsException">Switches could not be found.  
		///  -or-  
		///  Assert could not be found.  
		///  -or-  
		///  Trace could not be found.  
		///  -or-  
		///  Performance counters could not be found.</exception>
		// Token: 0x06000EE3 RID: 3811 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EE3")]
		[Address(RVA = "0x848940", Offset = "0x847D40", VA = "0x10848940", Slot = "4")]
		public virtual object Create(object parent, object configContext, XmlNode section)
		{
			return null;
		}
	}
}
