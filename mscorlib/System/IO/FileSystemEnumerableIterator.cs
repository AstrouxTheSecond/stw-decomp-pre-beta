using System;
using System.Collections.Generic;
using Cpp2IlInjected;
using Microsoft.Win32;
using Microsoft.Win32.SafeHandles;

namespace System.IO
{
	// Token: 0x0200027C RID: 636
	[Token(Token = "0x200027C")]
	internal class FileSystemEnumerableIterator<TSource> : Iterator<TSource>
	{
		// Token: 0x0600164E RID: 5710 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600164E")]
		[Address(RVA = "0xE2F6E0", Offset = "0xE2EAE0", VA = "0x10E2F6E0")]
		internal FileSystemEnumerableIterator(string path, string originalUserPath, string searchPattern, SearchOption searchOption, SearchResultHandler<TSource> resultHandler, bool checkHost)
		{
		}

		// Token: 0x0600164F RID: 5711 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600164F")]
		[Address(RVA = "0xE2ECF0", Offset = "0xE2E0F0", VA = "0x10E2ECF0")]
		private void CommonInit()
		{
		}

		// Token: 0x06001650 RID: 5712 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001650")]
		[Address(RVA = "0xE2F940", Offset = "0xE2ED40", VA = "0x10E2F940")]
		private FileSystemEnumerableIterator(string fullPath, string normalizedSearchPath, string searchCriteria, string userPath, SearchOption searchOption, SearchResultHandler<TSource> resultHandler, bool checkHost)
		{
		}

		// Token: 0x06001651 RID: 5713 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001651")]
		[Address(RVA = "0xE2EC60", Offset = "0xE2E060", VA = "0x10E2EC60", Slot = "11")]
		protected override Iterator<TSource> Clone()
		{
			return null;
		}

		// Token: 0x06001652 RID: 5714 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001652")]
		[Address(RVA = "0xE2EFB0", Offset = "0xE2E3B0", VA = "0x10E2EFB0", Slot = "12")]
		protected override void Dispose(bool disposing)
		{
		}

		// Token: 0x06001653 RID: 5715 RVA: 0x0000F888 File Offset: 0x0000DA88
		[Token(Token = "0x6001653")]
		[Address(RVA = "0xE2F1F0", Offset = "0xE2E5F0", VA = "0x10E2F1F0", Slot = "13")]
		public override bool MoveNext()
		{
			return default(bool);
		}

		// Token: 0x06001654 RID: 5716 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001654")]
		[Address(RVA = "0xE2EF10", Offset = "0xE2E310", VA = "0x10E2EF10")]
		private SearchResult CreateSearchResult(Directory.SearchData localSearchData, Win32Native.WIN32_FIND_DATA findData)
		{
			return null;
		}

		// Token: 0x06001655 RID: 5717 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001655")]
		[Address(RVA = "0xE2F1B0", Offset = "0xE2E5B0", VA = "0x10E2F1B0")]
		private void HandleError(int hr, string path)
		{
		}

		// Token: 0x06001656 RID: 5718 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001656")]
		[Address(RVA = "0xE2E970", Offset = "0xE2DD70", VA = "0x10E2E970")]
		private void AddSearchableDirsToStack(Directory.SearchData localSearchData)
		{
		}

		// Token: 0x06001657 RID: 5719 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001657")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		internal void DoDemand(string fullPathToDemand)
		{
		}

		// Token: 0x06001658 RID: 5720 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001658")]
		[Address(RVA = "0xE2F630", Offset = "0xE2EA30", VA = "0x10E2F630")]
		private static string NormalizeSearchPattern(string searchPattern)
		{
			return null;
		}

		// Token: 0x06001659 RID: 5721 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001659")]
		[Address(RVA = "0xE2F120", Offset = "0xE2E520", VA = "0x10E2F120")]
		private static string GetNormalizedSearchCriteria(string fullSearchString, string fullPathMod)
		{
			return null;
		}

		// Token: 0x0600165A RID: 5722 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600165A")]
		[Address(RVA = "0xE2F060", Offset = "0xE2E460", VA = "0x10E2F060")]
		private static string GetFullSearchString(string fullPath, string searchPattern)
		{
			return null;
		}

		// Token: 0x04000BA8 RID: 2984
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000BA8")]
		private SearchResultHandler<TSource> _resultHandler;

		// Token: 0x04000BA9 RID: 2985
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000BA9")]
		private List<Directory.SearchData> searchStack;

		// Token: 0x04000BAA RID: 2986
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000BAA")]
		private Directory.SearchData searchData;

		// Token: 0x04000BAB RID: 2987
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000BAB")]
		private string searchCriteria;

		// Token: 0x04000BAC RID: 2988
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000BAC")]
		private SafeFindHandle _hnd;

		// Token: 0x04000BAD RID: 2989
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000BAD")]
		private bool needsParentPathDiscoveryDemand;

		// Token: 0x04000BAE RID: 2990
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000BAE")]
		private bool empty;

		// Token: 0x04000BAF RID: 2991
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000BAF")]
		private string userPath;

		// Token: 0x04000BB0 RID: 2992
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000BB0")]
		private SearchOption searchOption;

		// Token: 0x04000BB1 RID: 2993
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000BB1")]
		private string fullPath;

		// Token: 0x04000BB2 RID: 2994
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000BB2")]
		private string normalizedSearchPath;

		// Token: 0x04000BB3 RID: 2995
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000BB3")]
		private bool _checkHost;
	}
}
