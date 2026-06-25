using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x0200015A RID: 346
	[Token(Token = "0x200015A")]
	[DebuggerTypeProxy(typeof(InstructionList.DebugView))]
	internal sealed class InstructionList
	{
		// Token: 0x0600074A RID: 1866 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600074A")]
		[Address(RVA = "0x6D4420", Offset = "0x6D3820", VA = "0x106D4420")]
		public void Emit(Instruction instruction)
		{
		}

		// Token: 0x0600074B RID: 1867 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600074B")]
		[Address(RVA = "0x6D5020", Offset = "0x6D4420", VA = "0x106D5020")]
		private void UpdateStackDepth(Instruction instruction)
		{
		}

		// Token: 0x0600074C RID: 1868 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600074C")]
		[Address(RVA = "0x6D4F40", Offset = "0x6D4340", VA = "0x106D4F40")]
		public void UnEmit()
		{
		}

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x0600074D RID: 1869 RVA: 0x000044A0 File Offset: 0x000026A0
		[Token(Token = "0x170001B0")]
		public int Count
		{
			[Token(Token = "0x600074D")]
			[Address(RVA = "0x6D51D0", Offset = "0x6D45D0", VA = "0x106D51D0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x0600074E RID: 1870 RVA: 0x000044B8 File Offset: 0x000026B8
		[Token(Token = "0x170001B1")]
		public int CurrentStackDepth
		{
			[Token(Token = "0x600074E")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x0600074F RID: 1871 RVA: 0x000044D0 File Offset: 0x000026D0
		[Token(Token = "0x170001B2")]
		public int CurrentContinuationsDepth
		{
			[Token(Token = "0x600074F")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000750 RID: 1872 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000750")]
		[Address(RVA = "0x6D45D0", Offset = "0x6D39D0", VA = "0x106D45D0")]
		internal Instruction GetInstruction(int index)
		{
			return null;
		}

		// Token: 0x06000751 RID: 1873 RVA: 0x000044E8 File Offset: 0x000026E8
		[Token(Token = "0x6000751")]
		[Address(RVA = "0x6D4EA0", Offset = "0x6D42A0", VA = "0x106D4EA0")]
		public InstructionArray ToArray()
		{
			return default(InstructionArray);
		}

		// Token: 0x06000752 RID: 1874 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000752")]
		[Address(RVA = "0x6D3920", Offset = "0x6D2D20", VA = "0x106D3920")]
		public void EmitLoad(object value)
		{
		}

		// Token: 0x06000753 RID: 1875 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000753")]
		[Address(RVA = "0x6D32B0", Offset = "0x6D26B0", VA = "0x106D32B0")]
		public void EmitLoad(bool value)
		{
		}

		// Token: 0x06000754 RID: 1876 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000754")]
		[Address(RVA = "0x6D3430", Offset = "0x6D2830", VA = "0x106D3430")]
		public void EmitLoad(object value, Type type)
		{
		}

		// Token: 0x06000755 RID: 1877 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000755")]
		[Address(RVA = "0x6D22A0", Offset = "0x6D16A0", VA = "0x106D22A0")]
		public void EmitDup()
		{
		}

		// Token: 0x06000756 RID: 1878 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000756")]
		[Address(RVA = "0x6D3CF0", Offset = "0x6D30F0", VA = "0x106D3CF0")]
		public void EmitPop()
		{
		}

		// Token: 0x06000757 RID: 1879 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000757")]
		[Address(RVA = "0x6D4DB0", Offset = "0x6D41B0", VA = "0x106D4DB0")]
		internal void SwitchToBoxed(int index, int instructionIndex)
		{
		}

		// Token: 0x06000758 RID: 1880 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000758")]
		[Address(RVA = "0x6D30E0", Offset = "0x6D24E0", VA = "0x106D30E0")]
		public void EmitLoadLocal(int index)
		{
		}

		// Token: 0x06000759 RID: 1881 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000759")]
		[Address(RVA = "0x6D2CE0", Offset = "0x6D20E0", VA = "0x106D2CE0")]
		public void EmitLoadLocalBoxed(int index)
		{
		}

		// Token: 0x0600075A RID: 1882 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600075A")]
		[Address(RVA = "0x6D48B0", Offset = "0x6D3CB0", VA = "0x106D48B0")]
		internal static Instruction LoadLocalBoxed(int index)
		{
			return null;
		}

		// Token: 0x0600075B RID: 1883 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600075B")]
		[Address(RVA = "0x6D2F10", Offset = "0x6D2310", VA = "0x106D2F10")]
		public void EmitLoadLocalFromClosure(int index)
		{
		}

		// Token: 0x0600075C RID: 1884 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600075C")]
		[Address(RVA = "0x6D2D40", Offset = "0x6D2140", VA = "0x106D2D40")]
		public void EmitLoadLocalFromClosureBoxed(int index)
		{
		}

		// Token: 0x0600075D RID: 1885 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600075D")]
		[Address(RVA = "0x6D1A30", Offset = "0x6D0E30", VA = "0x106D1A30")]
		public void EmitAssignLocal(int index)
		{
		}

		// Token: 0x0600075E RID: 1886 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600075E")]
		[Address(RVA = "0x6D4000", Offset = "0x6D3400", VA = "0x106D4000")]
		public void EmitStoreLocal(int index)
		{
		}

		// Token: 0x0600075F RID: 1887 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600075F")]
		[Address(RVA = "0x6D1800", Offset = "0x6D0C00", VA = "0x106D1800")]
		public void EmitAssignLocalBoxed(int index)
		{
		}

		// Token: 0x06000760 RID: 1888 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000760")]
		[Address(RVA = "0x6D1360", Offset = "0x6D0760", VA = "0x106D1360")]
		internal static Instruction AssignLocalBoxed(int index)
		{
			return null;
		}

		// Token: 0x06000761 RID: 1889 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000761")]
		[Address(RVA = "0x6D3F20", Offset = "0x6D3320", VA = "0x106D3F20")]
		public void EmitStoreLocalBoxed(int index)
		{
		}

		// Token: 0x06000762 RID: 1890 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000762")]
		[Address(RVA = "0x6D4C00", Offset = "0x6D4000", VA = "0x106D4C00")]
		internal static Instruction StoreLocalBoxed(int index)
		{
			return null;
		}

		// Token: 0x06000763 RID: 1891 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000763")]
		[Address(RVA = "0x6D1860", Offset = "0x6D0C60", VA = "0x106D1860")]
		public void EmitAssignLocalToClosure(int index)
		{
		}

		// Token: 0x06000764 RID: 1892 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000764")]
		[Address(RVA = "0x6D3F80", Offset = "0x6D3380", VA = "0x106D3F80")]
		public void EmitStoreLocalToClosure(int index)
		{
		}

		// Token: 0x06000765 RID: 1893 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000765")]
		[Address(RVA = "0x6D27C0", Offset = "0x6D1BC0", VA = "0x106D27C0")]
		public void EmitInitializeLocal(int index, Type type)
		{
		}

		// Token: 0x06000766 RID: 1894 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000766")]
		[Address(RVA = "0x6D28E0", Offset = "0x6D1CE0", VA = "0x106D28E0")]
		internal void EmitInitializeParameter(int index)
		{
		}

		// Token: 0x06000767 RID: 1895 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000767")]
		[Address(RVA = "0x6D4BB0", Offset = "0x6D3FB0", VA = "0x106D4BB0")]
		internal static Instruction Parameter(int index)
		{
			return null;
		}

		// Token: 0x06000768 RID: 1896 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000768")]
		[Address(RVA = "0x6D4B60", Offset = "0x6D3F60", VA = "0x106D4B60")]
		internal static Instruction ParameterBox(int index)
		{
			return null;
		}

		// Token: 0x06000769 RID: 1897 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000769")]
		[Address(RVA = "0x6D4860", Offset = "0x6D3C60", VA = "0x106D4860")]
		internal static Instruction InitReference(int index)
		{
			return null;
		}

		// Token: 0x0600076A RID: 1898 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600076A")]
		[Address(RVA = "0x6D4810", Offset = "0x6D3C10", VA = "0x106D4810")]
		internal static Instruction InitImmutableRefBox(int index)
		{
			return null;
		}

		// Token: 0x0600076B RID: 1899 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600076B")]
		[Address(RVA = "0x6D3AD0", Offset = "0x6D2ED0", VA = "0x106D3AD0")]
		public void EmitNewRuntimeVariables(int count)
		{
		}

		// Token: 0x0600076C RID: 1900 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600076C")]
		[Address(RVA = "0x6D2670", Offset = "0x6D1A70", VA = "0x106D2670")]
		public void EmitGetArrayItem()
		{
		}

		// Token: 0x0600076D RID: 1901 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600076D")]
		[Address(RVA = "0x6D3E30", Offset = "0x6D3230", VA = "0x106D3E30")]
		public void EmitSetArrayItem()
		{
		}

		// Token: 0x0600076E RID: 1902 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600076E")]
		[Address(RVA = "0x6D3A80", Offset = "0x6D2E80", VA = "0x106D3A80")]
		public void EmitNewArray(Type elementType)
		{
		}

		// Token: 0x0600076F RID: 1903 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600076F")]
		[Address(RVA = "0x6D39E0", Offset = "0x6D2DE0", VA = "0x106D39E0")]
		public void EmitNewArrayBounds(Type elementType, int rank)
		{
		}

		// Token: 0x06000770 RID: 1904 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000770")]
		[Address(RVA = "0x6D3A30", Offset = "0x6D2E30", VA = "0x106D3A30")]
		public void EmitNewArrayInit(Type elementType, int elementCount)
		{
		}

		// Token: 0x06000771 RID: 1905 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000771")]
		[Address(RVA = "0x6D1740", Offset = "0x6D0B40", VA = "0x106D1740")]
		public void EmitAdd(Type type, bool @checked)
		{
		}

		// Token: 0x06000772 RID: 1906 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000772")]
		[Address(RVA = "0x6D4220", Offset = "0x6D3620", VA = "0x106D4220")]
		public void EmitSub(Type type, bool @checked)
		{
		}

		// Token: 0x06000773 RID: 1907 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000773")]
		[Address(RVA = "0x6D3960", Offset = "0x6D2D60", VA = "0x106D3960")]
		public void EmitMul(Type type, bool @checked)
		{
		}

		// Token: 0x06000774 RID: 1908 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000774")]
		[Address(RVA = "0x6D2280", Offset = "0x6D1680", VA = "0x106D2280")]
		public void EmitDiv(Type type)
		{
		}

		// Token: 0x06000775 RID: 1909 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000775")]
		[Address(RVA = "0x6D3940", Offset = "0x6D2D40", VA = "0x106D3940")]
		public void EmitModulo(Type type)
		{
		}

		// Token: 0x06000776 RID: 1910 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000776")]
		[Address(RVA = "0x6D2650", Offset = "0x6D1A50", VA = "0x106D2650")]
		public void EmitExclusiveOr(Type type)
		{
		}

		// Token: 0x06000777 RID: 1911 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000777")]
		[Address(RVA = "0x6D1780", Offset = "0x6D0B80", VA = "0x106D1780")]
		public void EmitAnd(Type type)
		{
		}

		// Token: 0x06000778 RID: 1912 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000778")]
		[Address(RVA = "0x6D3CD0", Offset = "0x6D30D0", VA = "0x106D3CD0")]
		public void EmitOr(Type type)
		{
		}

		// Token: 0x06000779 RID: 1913 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000779")]
		[Address(RVA = "0x6D2C50", Offset = "0x6D2050", VA = "0x106D2C50")]
		public void EmitLeftShift(Type type)
		{
		}

		// Token: 0x0600077A RID: 1914 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600077A")]
		[Address(RVA = "0x6D3E10", Offset = "0x6D3210", VA = "0x106D3E10")]
		public void EmitRightShift(Type type)
		{
		}

		// Token: 0x0600077B RID: 1915 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600077B")]
		[Address(RVA = "0x6D2630", Offset = "0x6D1A30", VA = "0x106D2630")]
		public void EmitEqual(Type type, bool liftedToNull = false)
		{
		}

		// Token: 0x0600077C RID: 1916 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600077C")]
		[Address(RVA = "0x6D3B80", Offset = "0x6D2F80", VA = "0x106D3B80")]
		public void EmitNotEqual(Type type, bool liftedToNull = false)
		{
		}

		// Token: 0x0600077D RID: 1917 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600077D")]
		[Address(RVA = "0x6D2C90", Offset = "0x6D2090", VA = "0x106D2C90")]
		public void EmitLessThan(Type type, bool liftedToNull)
		{
		}

		// Token: 0x0600077E RID: 1918 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600077E")]
		[Address(RVA = "0x6D2C70", Offset = "0x6D2070", VA = "0x106D2C70")]
		public void EmitLessThanOrEqual(Type type, bool liftedToNull)
		{
		}

		// Token: 0x0600077F RID: 1919 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600077F")]
		[Address(RVA = "0x6D2780", Offset = "0x6D1B80", VA = "0x106D2780")]
		public void EmitGreaterThan(Type type, bool liftedToNull)
		{
		}

		// Token: 0x06000780 RID: 1920 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000780")]
		[Address(RVA = "0x6D2760", Offset = "0x6D1B60", VA = "0x106D2760")]
		public void EmitGreaterThanOrEqual(Type type, bool liftedToNull)
		{
		}

		// Token: 0x06000781 RID: 1921 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000781")]
		[Address(RVA = "0x6D3C10", Offset = "0x6D3010", VA = "0x106D3C10")]
		public void EmitNumericConvertChecked(TypeCode from, TypeCode to, bool isLiftedToNull)
		{
		}

		// Token: 0x06000782 RID: 1922 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000782")]
		[Address(RVA = "0x6D3C70", Offset = "0x6D3070", VA = "0x106D3C70")]
		public void EmitNumericConvertUnchecked(TypeCode from, TypeCode to, bool isLiftedToNull)
		{
		}

		// Token: 0x06000783 RID: 1923 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000783")]
		[Address(RVA = "0x6D2170", Offset = "0x6D1570", VA = "0x106D2170")]
		public void EmitConvertToUnderlying(TypeCode to, bool isLiftedToNull)
		{
		}

		// Token: 0x06000784 RID: 1924 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000784")]
		[Address(RVA = "0x6D20C0", Offset = "0x6D14C0", VA = "0x106D20C0")]
		public void EmitCast(Type toType)
		{
		}

		// Token: 0x06000785 RID: 1925 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000785")]
		[Address(RVA = "0x6D2070", Offset = "0x6D1470", VA = "0x106D2070")]
		public void EmitCastToEnum(Type toType)
		{
		}

		// Token: 0x06000786 RID: 1926 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000786")]
		[Address(RVA = "0x6D2020", Offset = "0x6D1420", VA = "0x106D2020")]
		public void EmitCastReferenceToEnum(Type toType)
		{
		}

		// Token: 0x06000787 RID: 1927 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000787")]
		[Address(RVA = "0x6D3BA0", Offset = "0x6D2FA0", VA = "0x106D3BA0")]
		public void EmitNot(Type type)
		{
		}

		// Token: 0x06000788 RID: 1928 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000788")]
		[Address(RVA = "0x6D2230", Offset = "0x6D1630", VA = "0x106D2230")]
		public void EmitDefaultValue(Type type)
		{
		}

		// Token: 0x06000789 RID: 1929 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000789")]
		[Address(RVA = "0x6D3B20", Offset = "0x6D2F20", VA = "0x106D3B20")]
		public void EmitNew(ConstructorInfo constructorInfo, ParameterInfo[] parameters)
		{
		}

		// Token: 0x0600078A RID: 1930 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600078A")]
		[Address(RVA = "0x6D1F30", Offset = "0x6D1330", VA = "0x106D1F30")]
		public void EmitByRefNew(ConstructorInfo constructorInfo, ParameterInfo[] parameters, ByRefUpdater[] updaters)
		{
		}

		// Token: 0x0600078B RID: 1931 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600078B")]
		[Address(RVA = "0x6D21C0", Offset = "0x6D15C0", VA = "0x106D21C0")]
		internal void EmitCreateDelegate(LightDelegateCreator creator)
		{
		}

		// Token: 0x0600078C RID: 1932 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600078C")]
		[Address(RVA = "0x6D4370", Offset = "0x6D3770", VA = "0x106D4370")]
		public void EmitTypeEquals()
		{
		}

		// Token: 0x0600078D RID: 1933 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600078D")]
		[Address(RVA = "0x6D17A0", Offset = "0x6D0BA0", VA = "0x106D17A0")]
		public void EmitArrayLength()
		{
		}

		// Token: 0x0600078E RID: 1934 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600078E")]
		[Address(RVA = "0x6D39C0", Offset = "0x6D2DC0", VA = "0x106D39C0")]
		public void EmitNegate(Type type)
		{
		}

		// Token: 0x0600078F RID: 1935 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600078F")]
		[Address(RVA = "0x6D39A0", Offset = "0x6D2DA0", VA = "0x106D39A0")]
		public void EmitNegateChecked(Type type)
		{
		}

		// Token: 0x06000790 RID: 1936 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000790")]
		[Address(RVA = "0x6D27A0", Offset = "0x6D1BA0", VA = "0x106D27A0")]
		public void EmitIncrement(Type type)
		{
		}

		// Token: 0x06000791 RID: 1937 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000791")]
		[Address(RVA = "0x6D2210", Offset = "0x6D1610", VA = "0x106D2210")]
		public void EmitDecrement(Type type)
		{
		}

		// Token: 0x06000792 RID: 1938 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000792")]
		[Address(RVA = "0x6D43D0", Offset = "0x6D37D0", VA = "0x106D43D0")]
		public void EmitTypeIs(Type type)
		{
		}

		// Token: 0x06000793 RID: 1939 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000793")]
		[Address(RVA = "0x6D4320", Offset = "0x6D3720", VA = "0x106D4320")]
		public void EmitTypeAs(Type type)
		{
		}

		// Token: 0x06000794 RID: 1940 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000794")]
		[Address(RVA = "0x6D2CB0", Offset = "0x6D20B0", VA = "0x106D2CB0")]
		public void EmitLoadField(FieldInfo field)
		{
		}

		// Token: 0x06000795 RID: 1941 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000795")]
		[Address(RVA = "0x6D4620", Offset = "0x6D3A20", VA = "0x106D4620")]
		private Instruction GetLoadField(FieldInfo field)
		{
			return null;
		}

		// Token: 0x06000796 RID: 1942 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000796")]
		[Address(RVA = "0x6D3E90", Offset = "0x6D3290", VA = "0x106D3E90")]
		public void EmitStoreField(FieldInfo field)
		{
		}

		// Token: 0x06000797 RID: 1943 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000797")]
		[Address(RVA = "0x6D1FB0", Offset = "0x6D13B0", VA = "0x106D1FB0")]
		public void EmitCall(MethodInfo method)
		{
		}

		// Token: 0x06000798 RID: 1944 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000798")]
		[Address(RVA = "0x6D1F90", Offset = "0x6D1390", VA = "0x106D1F90")]
		public void EmitCall(MethodInfo method, ParameterInfo[] parameters)
		{
		}

		// Token: 0x06000799 RID: 1945 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000799")]
		[Address(RVA = "0x6D1EB0", Offset = "0x6D12B0", VA = "0x106D1EB0")]
		public void EmitByRefCall(MethodInfo method, ParameterInfo[] parameters, ByRefUpdater[] byrefArgs)
		{
		}

		// Token: 0x0600079A RID: 1946 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600079A")]
		[Address(RVA = "0x6D3BC0", Offset = "0x6D2FC0", VA = "0x106D3BC0")]
		public void EmitNullableCall(MethodInfo method, ParameterInfo[] parameters)
		{
		}

		// Token: 0x0600079B RID: 1947 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600079B")]
		[Address(RVA = "0x6D1510", Offset = "0x6D0910", VA = "0x106D1510")]
		private RuntimeLabel[] BuildRuntimeLabels()
		{
			return null;
		}

		// Token: 0x0600079C RID: 1948 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600079C")]
		[Address(RVA = "0x6D4A60", Offset = "0x6D3E60", VA = "0x106D4A60")]
		public BranchLabel MakeLabel()
		{
			return null;
		}

		// Token: 0x0600079D RID: 1949 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600079D")]
		[Address(RVA = "0x6D4530", Offset = "0x6D3930", VA = "0x106D4530")]
		internal void FixupBranch(int branchIndex, int offset)
		{
		}

		// Token: 0x0600079E RID: 1950 RVA: 0x00004500 File Offset: 0x00002700
		[Token(Token = "0x600079E")]
		[Address(RVA = "0x6D44F0", Offset = "0x6D38F0", VA = "0x106D44F0")]
		private int EnsureLabelIndex(BranchLabel label)
		{
			return 0;
		}

		// Token: 0x0600079F RID: 1951 RVA: 0x00004518 File Offset: 0x00002718
		[Token(Token = "0x600079F")]
		[Address(RVA = "0x6D4B10", Offset = "0x6D3F10", VA = "0x106D4B10")]
		public int MarkRuntimeLabel()
		{
			return 0;
		}

		// Token: 0x060007A0 RID: 1952 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007A0")]
		[Address(RVA = "0x6D4AF0", Offset = "0x6D3EF0", VA = "0x106D4AF0")]
		public void MarkLabel(BranchLabel label)
		{
		}

		// Token: 0x060007A1 RID: 1953 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007A1")]
		[Address(RVA = "0x6D26D0", Offset = "0x6D1AD0", VA = "0x106D26D0")]
		public void EmitGoto(BranchLabel label, bool hasResult, bool hasValue, bool labelTargetGetsValue)
		{
		}

		// Token: 0x060007A2 RID: 1954 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007A2")]
		[Address(RVA = "0x6D1DC0", Offset = "0x6D11C0", VA = "0x106D1DC0")]
		private void EmitBranch(OffsetInstruction instruction, BranchLabel label)
		{
		}

		// Token: 0x060007A3 RID: 1955 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007A3")]
		[Address(RVA = "0x6D1E20", Offset = "0x6D1220", VA = "0x106D1E20")]
		public void EmitBranch(BranchLabel label)
		{
		}

		// Token: 0x060007A4 RID: 1956 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007A4")]
		[Address(RVA = "0x6D1D20", Offset = "0x6D1120", VA = "0x106D1D20")]
		public void EmitBranch(BranchLabel label, bool hasResult, bool hasValue)
		{
		}

		// Token: 0x060007A5 RID: 1957 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007A5")]
		[Address(RVA = "0x6D20E0", Offset = "0x6D14E0", VA = "0x106D20E0")]
		public void EmitCoalescingBranch(BranchLabel leftNotNull)
		{
		}

		// Token: 0x060007A6 RID: 1958 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007A6")]
		[Address(RVA = "0x6D1C90", Offset = "0x6D1090", VA = "0x106D1C90")]
		public void EmitBranchTrue(BranchLabel elseLabel)
		{
		}

		// Token: 0x060007A7 RID: 1959 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007A7")]
		[Address(RVA = "0x6D1C00", Offset = "0x6D1000", VA = "0x106D1C00")]
		public void EmitBranchFalse(BranchLabel elseLabel)
		{
		}

		// Token: 0x060007A8 RID: 1960 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007A8")]
		[Address(RVA = "0x6D42C0", Offset = "0x6D36C0", VA = "0x106D42C0")]
		public void EmitThrow()
		{
		}

		// Token: 0x060007A9 RID: 1961 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007A9")]
		[Address(RVA = "0x6D4260", Offset = "0x6D3660", VA = "0x106D4260")]
		public void EmitThrowVoid()
		{
		}

		// Token: 0x060007AA RID: 1962 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007AA")]
		[Address(RVA = "0x6D3DB0", Offset = "0x6D31B0", VA = "0x106D3DB0")]
		public void EmitRethrow()
		{
		}

		// Token: 0x060007AB RID: 1963 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007AB")]
		[Address(RVA = "0x6D3D50", Offset = "0x6D3150", VA = "0x106D3D50")]
		public void EmitRethrowVoid()
		{
		}

		// Token: 0x060007AC RID: 1964 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007AC")]
		[Address(RVA = "0x6D25E0", Offset = "0x6D19E0", VA = "0x106D25E0")]
		public void EmitEnterTryFinally(BranchLabel finallyStartLabel)
		{
		}

		// Token: 0x060007AD RID: 1965 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007AD")]
		[Address(RVA = "0x6D2540", Offset = "0x6D1940", VA = "0x106D2540")]
		public void EmitEnterTryCatch()
		{
		}

		// Token: 0x060007AE RID: 1966 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007AE")]
		[Address(RVA = "0x6D2560", Offset = "0x6D1960", VA = "0x106D2560")]
		public EnterTryFaultInstruction EmitEnterTryFault(BranchLabel tryEnd)
		{
			return null;
		}

		// Token: 0x060007AF RID: 1967 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007AF")]
		[Address(RVA = "0x6D24B0", Offset = "0x6D18B0", VA = "0x106D24B0")]
		public void EmitEnterFinally(BranchLabel finallyStartLabel)
		{
		}

		// Token: 0x060007B0 RID: 1968 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007B0")]
		[Address(RVA = "0x6D2BF0", Offset = "0x6D1FF0", VA = "0x106D2BF0")]
		public void EmitLeaveFinally()
		{
		}

		// Token: 0x060007B1 RID: 1969 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007B1")]
		[Address(RVA = "0x6D2420", Offset = "0x6D1820", VA = "0x106D2420")]
		public void EmitEnterFault(BranchLabel faultStartLabel)
		{
		}

		// Token: 0x060007B2 RID: 1970 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007B2")]
		[Address(RVA = "0x6D2B90", Offset = "0x6D1F90", VA = "0x106D2B90")]
		public void EmitLeaveFault()
		{
		}

		// Token: 0x060007B3 RID: 1971 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007B3")]
		[Address(RVA = "0x6D2300", Offset = "0x6D1700", VA = "0x106D2300")]
		public void EmitEnterExceptionFilter()
		{
		}

		// Token: 0x060007B4 RID: 1972 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007B4")]
		[Address(RVA = "0x6D2970", Offset = "0x6D1D70", VA = "0x106D2970")]
		public void EmitLeaveExceptionFilter()
		{
		}

		// Token: 0x060007B5 RID: 1973 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007B5")]
		[Address(RVA = "0x6D2360", Offset = "0x6D1760", VA = "0x106D2360")]
		public void EmitEnterExceptionHandlerNonVoid()
		{
		}

		// Token: 0x060007B6 RID: 1974 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007B6")]
		[Address(RVA = "0x6D23C0", Offset = "0x6D17C0", VA = "0x106D23C0")]
		public void EmitEnterExceptionHandlerVoid()
		{
		}

		// Token: 0x060007B7 RID: 1975 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007B7")]
		[Address(RVA = "0x6D29D0", Offset = "0x6D1DD0", VA = "0x106D29D0")]
		public void EmitLeaveExceptionHandler(bool hasValue, BranchLabel tryExpressionEndLabel)
		{
		}

		// Token: 0x060007B8 RID: 1976 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007B8")]
		[Address(RVA = "0x5D0AF0", Offset = "0x5CFEF0", VA = "0x105D0AF0")]
		public void EmitIntSwitch<T>(Dictionary<T, int> cases)
		{
		}

		// Token: 0x060007B9 RID: 1977 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007B9")]
		[Address(RVA = "0x6D41D0", Offset = "0x6D35D0", VA = "0x106D41D0")]
		public void EmitStringSwitch(Dictionary<string, int> cases, StrongBox<int> nullCase)
		{
		}

		// Token: 0x060007BA RID: 1978 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007BA")]
		[Address(RVA = "0x6D5170", Offset = "0x6D4570", VA = "0x106D5170")]
		public InstructionList()
		{
		}

		// Token: 0x060007BB RID: 1979 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60007BB")]
		[Address(RVA = "0x6D50B0", Offset = "0x6D44B0", VA = "0x106D50B0")]
		static InstructionList()
		{
		}

		// Token: 0x0400028F RID: 655
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400028F")]
		private readonly List<Instruction> _instructions;

		// Token: 0x04000290 RID: 656
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000290")]
		private List<object> _objects;

		// Token: 0x04000291 RID: 657
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000291")]
		private int _currentStackDepth;

		// Token: 0x04000292 RID: 658
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000292")]
		private int _maxStackDepth;

		// Token: 0x04000293 RID: 659
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000293")]
		private int _currentContinuationsDepth;

		// Token: 0x04000294 RID: 660
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000294")]
		private int _maxContinuationDepth;

		// Token: 0x04000295 RID: 661
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000295")]
		private int _runtimeLabelCount;

		// Token: 0x04000296 RID: 662
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000296")]
		private List<BranchLabel> _labels;

		// Token: 0x04000297 RID: 663
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000297")]
		private List<KeyValuePair<int, object>> _debugCookies;

		// Token: 0x04000298 RID: 664
		[Token(Token = "0x4000298")]
		private static Instruction s_null;

		// Token: 0x04000299 RID: 665
		[Token(Token = "0x4000299")]
		private static Instruction s_true;

		// Token: 0x0400029A RID: 666
		[Token(Token = "0x400029A")]
		private static Instruction s_false;

		// Token: 0x0400029B RID: 667
		[Token(Token = "0x400029B")]
		private static Instruction[] s_Ints;

		// Token: 0x0400029C RID: 668
		[Token(Token = "0x400029C")]
		private static Instruction[] s_loadObjectCached;

		// Token: 0x0400029D RID: 669
		[Token(Token = "0x400029D")]
		private static Instruction[] s_loadLocal;

		// Token: 0x0400029E RID: 670
		[Token(Token = "0x400029E")]
		private static Instruction[] s_loadLocalBoxed;

		// Token: 0x0400029F RID: 671
		[Token(Token = "0x400029F")]
		private static Instruction[] s_loadLocalFromClosure;

		// Token: 0x040002A0 RID: 672
		[Token(Token = "0x40002A0")]
		private static Instruction[] s_loadLocalFromClosureBoxed;

		// Token: 0x040002A1 RID: 673
		[Token(Token = "0x40002A1")]
		private static Instruction[] s_assignLocal;

		// Token: 0x040002A2 RID: 674
		[Token(Token = "0x40002A2")]
		private static Instruction[] s_storeLocal;

		// Token: 0x040002A3 RID: 675
		[Token(Token = "0x40002A3")]
		private static Instruction[] s_assignLocalBoxed;

		// Token: 0x040002A4 RID: 676
		[Token(Token = "0x40002A4")]
		private static Instruction[] s_storeLocalBoxed;

		// Token: 0x040002A5 RID: 677
		[Token(Token = "0x40002A5")]
		private static Instruction[] s_assignLocalToClosure;

		// Token: 0x040002A6 RID: 678
		[Token(Token = "0x40002A6")]
		private static readonly Dictionary<FieldInfo, Instruction> s_loadFields;

		// Token: 0x040002A7 RID: 679
		[Token(Token = "0x40002A7")]
		private static readonly RuntimeLabel[] s_emptyRuntimeLabels;

		// Token: 0x0200015B RID: 347
		[Token(Token = "0x200015B")]
		internal sealed class DebugView
		{
		}
	}
}
