using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Threading;
using Cpp2IlInjected;

namespace System.Resources
{
	// Token: 0x020001E9 RID: 489
	[Token(Token = "0x20001E9")]
	internal class ManifestBasedResourceGroveler : IResourceGroveler
	{
		// Token: 0x06001226 RID: 4646 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001226")]
		[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
		public ManifestBasedResourceGroveler(ResourceManager.ResourceManagerMediator mediator)
		{
		}

		// Token: 0x06001227 RID: 4647 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001227")]
		[Address(RVA = "0x694350", Offset = "0x693750", VA = "0x10694350", Slot = "4")]
		public ResourceSet GrovelForResourceSet(CultureInfo culture, Dictionary<string, ResourceSet> localResourceSets, bool tryParents, bool createIfNotExists, ref StackCrawlMark stackMark)
		{
			return null;
		}

		// Token: 0x06001228 RID: 4648 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001228")]
		[Address(RVA = "0x694D10", Offset = "0x694110", VA = "0x10694D10")]
		private CultureInfo UltimateFallbackFixup(CultureInfo lookForCulture)
		{
			return null;
		}

		// Token: 0x06001229 RID: 4649 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001229")]
		[Address(RVA = "0x693E00", Offset = "0x693200", VA = "0x10693E00")]
		internal static CultureInfo GetNeutralResourcesLanguage(Assembly a, ref UltimateResourceFallbackLocation fallbackLocation)
		{
			return null;
		}

		// Token: 0x0600122A RID: 4650 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600122A")]
		[Address(RVA = "0x693390", Offset = "0x692790", VA = "0x10693390")]
		internal ResourceSet CreateResourceSet(Stream store, Assembly assembly)
		{
			return null;
		}

		// Token: 0x0600122B RID: 4651 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600122B")]
		[Address(RVA = "0x693CF0", Offset = "0x6930F0", VA = "0x10693CF0")]
		private Stream GetManifestResourceStream(RuntimeAssembly satellite, string fileName, ref StackCrawlMark stackMark)
		{
			return null;
		}

		// Token: 0x0600122C RID: 4652 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600122C")]
		[Address(RVA = "0x693040", Offset = "0x692440", VA = "0x10693040")]
		private Stream CaseInsensitiveManifestResourceStreamLookup(RuntimeAssembly satellite, string name)
		{
			return null;
		}

		// Token: 0x0600122D RID: 4653 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600122D")]
		[Address(RVA = "0x694130", Offset = "0x693530", VA = "0x10694130")]
		private RuntimeAssembly GetSatelliteAssembly(CultureInfo lookForCulture, ref StackCrawlMark stackMark)
		{
			return null;
		}

		// Token: 0x0600122E RID: 4654 RVA: 0x0000E3D0 File Offset: 0x0000C5D0
		[Token(Token = "0x600122E")]
		[Address(RVA = "0x692EF0", Offset = "0x6922F0", VA = "0x10692EF0")]
		private bool CanUseDefaultResourceClasses(string readerTypeName, string resSetTypeName)
		{
			return default(bool);
		}

		// Token: 0x0600122F RID: 4655 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600122F")]
		[Address(RVA = "0x6940D0", Offset = "0x6934D0", VA = "0x106940D0")]
		private string GetSatelliteAssemblyName()
		{
			return null;
		}

		// Token: 0x06001230 RID: 4656 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001230")]
		[Address(RVA = "0x694A10", Offset = "0x693E10", VA = "0x10694A10")]
		private void HandleSatelliteMissing()
		{
		}

		// Token: 0x06001231 RID: 4657 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001231")]
		[Address(RVA = "0x694770", Offset = "0x693B70", VA = "0x10694770")]
		private void HandleResourceStreamMissing(string fileName)
		{
		}

		// Token: 0x06001232 RID: 4658 RVA: 0x0000E3E8 File Offset: 0x0000C5E8
		[Token(Token = "0x6001232")]
		[Address(RVA = "0x693DA0", Offset = "0x6931A0", VA = "0x10693DA0")]
		private static bool GetNeutralResourcesLanguageAttribute(Assembly assembly, ref string cultureName, ref short fallbackLocation)
		{
			return default(bool);
		}

		// Token: 0x04000987 RID: 2439
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000987")]
		private ResourceManager.ResourceManagerMediator _mediator;
	}
}
