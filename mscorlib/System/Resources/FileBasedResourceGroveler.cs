using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using Cpp2IlInjected;

namespace System.Resources
{
	// Token: 0x020001E6 RID: 486
	[Token(Token = "0x20001E6")]
	internal class FileBasedResourceGroveler : IResourceGroveler
	{
		// Token: 0x0600121F RID: 4639 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600121F")]
		[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
		public FileBasedResourceGroveler(ResourceManager.ResourceManagerMediator mediator)
		{
		}

		// Token: 0x06001220 RID: 4640 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001220")]
		[Address(RVA = "0x692790", Offset = "0x691B90", VA = "0x10692790", Slot = "4")]
		public ResourceSet GrovelForResourceSet(CultureInfo culture, Dictionary<string, ResourceSet> localResourceSets, bool tryParents, bool createIfNotExists, ref StackCrawlMark stackMark)
		{
			return null;
		}

		// Token: 0x06001221 RID: 4641 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001221")]
		[Address(RVA = "0x6926F0", Offset = "0x691AF0", VA = "0x106926F0")]
		private string FindResourceFile(CultureInfo culture, string fileName)
		{
			return null;
		}

		// Token: 0x06001222 RID: 4642 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001222")]
		[Address(RVA = "0x6923B0", Offset = "0x6917B0", VA = "0x106923B0")]
		private ResourceSet CreateResourceSet(string file)
		{
			return null;
		}

		// Token: 0x04000986 RID: 2438
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000986")]
		private ResourceManager.ResourceManagerMediator _mediator;
	}
}
