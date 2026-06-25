using System;
using System.ComponentModel;
using System.Reflection;
using Cpp2IlInjected;

namespace System.Dynamic
{
	/// <summary>Represents an object whose members can be dynamically added and removed at run time.</summary>
	// Token: 0x02000257 RID: 599
	[Token(Token = "0x2000257")]
	public sealed class ExpandoObject
	{
		// Token: 0x06000B61 RID: 2913 RVA: 0x00006138 File Offset: 0x00004338
		[Token(Token = "0x6000B61")]
		[Address(RVA = "0x458F30", Offset = "0x458330", VA = "0x10458F30")]
		internal bool TryGetValue(object indexClass, int index, string name, bool ignoreCase, out object value)
		{
			return default(bool);
		}

		// Token: 0x06000B62 RID: 2914 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B62")]
		[Address(RVA = "0x459030", Offset = "0x458430", VA = "0x10459030")]
		internal void TrySetValue(object indexClass, int index, object value, string name, bool ignoreCase, bool add)
		{
		}

		// Token: 0x06000B63 RID: 2915 RVA: 0x00006150 File Offset: 0x00004350
		[Token(Token = "0x6000B63")]
		[Address(RVA = "0x458BF0", Offset = "0x457FF0", VA = "0x10458BF0")]
		internal bool TryDeleteValue(object indexClass, int index, string name, bool ignoreCase, object deleteValue)
		{
			return default(bool);
		}

		// Token: 0x06000B64 RID: 2916 RVA: 0x00006168 File Offset: 0x00004368
		[Token(Token = "0x6000B64")]
		[Address(RVA = "0x4589C0", Offset = "0x457DC0", VA = "0x104589C0")]
		internal bool IsDeletedMember(int index)
		{
			return default(bool);
		}

		// Token: 0x1700025B RID: 603
		// (get) Token: 0x06000B65 RID: 2917 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700025B")]
		internal ExpandoClass Class
		{
			[Token(Token = "0x6000B65")]
			[Address(RVA = "0x2AC150", Offset = "0x2AB550", VA = "0x102AC150")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000B66 RID: 2918 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B66")]
		[Address(RVA = "0x458A50", Offset = "0x457E50", VA = "0x10458A50")]
		private ExpandoObject.ExpandoData PromoteClassCore(ExpandoClass oldClass, ExpandoClass newClass)
		{
			return null;
		}

		// Token: 0x06000B67 RID: 2919 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B67")]
		[Address(RVA = "0x458A90", Offset = "0x457E90", VA = "0x10458A90")]
		internal void PromoteClass(object oldClass, object newClass)
		{
		}

		// Token: 0x06000B68 RID: 2920 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000B68")]
		[Address(RVA = "0x459370", Offset = "0x458770", VA = "0x10459370")]
		static ExpandoObject()
		{
		}

		// Token: 0x04000412 RID: 1042
		[Token(Token = "0x4000412")]
		private static readonly MethodInfo ExpandoTryGetValue;

		// Token: 0x04000413 RID: 1043
		[Token(Token = "0x4000413")]
		private static readonly MethodInfo ExpandoTrySetValue;

		// Token: 0x04000414 RID: 1044
		[Token(Token = "0x4000414")]
		private static readonly MethodInfo ExpandoTryDeleteValue;

		// Token: 0x04000415 RID: 1045
		[Token(Token = "0x4000415")]
		private static readonly MethodInfo ExpandoPromoteClass;

		// Token: 0x04000416 RID: 1046
		[Token(Token = "0x4000416")]
		private static readonly MethodInfo ExpandoCheckVersion;

		// Token: 0x04000417 RID: 1047
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000417")]
		internal readonly object LockObject;

		// Token: 0x04000418 RID: 1048
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000418")]
		private ExpandoObject.ExpandoData _data;

		// Token: 0x04000419 RID: 1049
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000419")]
		private int _count;

		// Token: 0x0400041A RID: 1050
		[Token(Token = "0x400041A")]
		internal static readonly object Uninitialized;

		// Token: 0x0400041B RID: 1051
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400041B")]
		private PropertyChangedEventHandler _propertyChanged;

		// Token: 0x02000258 RID: 600
		[Token(Token = "0x2000258")]
		[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
		private class ExpandoData
		{
			// Token: 0x1700025C RID: 604
			// (get) Token: 0x06000B69 RID: 2921 RVA: 0x00002050 File Offset: 0x00000250
			// (set) Token: 0x06000B6A RID: 2922 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x1700025C")]
			internal object Item
			{
				[Token(Token = "0x6000B69")]
				[Address(RVA = "0x458930", Offset = "0x457D30", VA = "0x10458930")]
				get
				{
					return null;
				}
				[Token(Token = "0x6000B6A")]
				[Address(RVA = "0x458960", Offset = "0x457D60", VA = "0x10458960")]
				set
				{
				}
			}

			// Token: 0x1700025D RID: 605
			// (get) Token: 0x06000B6B RID: 2923 RVA: 0x00006180 File Offset: 0x00004380
			[Token(Token = "0x1700025D")]
			internal int Length
			{
				[Token(Token = "0x6000B6B")]
				[Address(RVA = "0x2AC100", Offset = "0x2AB500", VA = "0x102AC100")]
				get
				{
					return 0;
				}
			}

			// Token: 0x06000B6C RID: 2924 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000B6C")]
			[Address(RVA = "0x4588C0", Offset = "0x457CC0", VA = "0x104588C0")]
			private ExpandoData()
			{
			}

			// Token: 0x06000B6D RID: 2925 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000B6D")]
			[Address(RVA = "0x2A1560", Offset = "0x2A0960", VA = "0x102A1560")]
			internal ExpandoData(ExpandoClass klass, object[] data, int version)
			{
			}

			// Token: 0x06000B6E RID: 2926 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000B6E")]
			[Address(RVA = "0x458610", Offset = "0x457A10", VA = "0x10458610")]
			internal ExpandoObject.ExpandoData UpdateClass(ExpandoClass newClass)
			{
				return null;
			}

			// Token: 0x06000B6F RID: 2927 RVA: 0x00006198 File Offset: 0x00004398
			[Token(Token = "0x6000B6F")]
			[Address(RVA = "0x458600", Offset = "0x457A00", VA = "0x10458600")]
			private static int GetAlignedSize(int len)
			{
				return 0;
			}

			// Token: 0x06000B70 RID: 2928 RVA: 0x00002053 File Offset: 0x00000253
			// Note: this type is marked as 'beforefieldinit'.
			[Token(Token = "0x6000B70")]
			[Address(RVA = "0x458820", Offset = "0x457C20", VA = "0x10458820")]
			static ExpandoData()
			{
			}

			// Token: 0x0400041C RID: 1052
			[Token(Token = "0x400041C")]
			internal static ExpandoObject.ExpandoData Empty;

			// Token: 0x0400041D RID: 1053
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400041D")]
			internal readonly ExpandoClass Class;

			// Token: 0x0400041E RID: 1054
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x400041E")]
			private readonly object[] _dataArray;

			// Token: 0x0400041F RID: 1055
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x400041F")]
			private int _version;
		}
	}
}
