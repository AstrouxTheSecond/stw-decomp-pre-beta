using System;
using System.Collections;
using Cpp2IlInjected;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x020000ED RID: 237
	[Token(Token = "0x20000ED")]
	[RequiredByNativeCode]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x1EAC0", Offset = "0x1DEC0")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x1EAC0", Offset = "0x1DEC0")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x1EAC0", Offset = "0x1DEC0")]
	public class Transform : Component, IEnumerable
	{
		// Token: 0x0600065D RID: 1629 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600065D")]
		[Address(RVA = "0xA24160", Offset = "0xA23560", VA = "0x10A24160")]
		protected Transform()
		{
		}

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x0600065E RID: 1630 RVA: 0x00005B20 File Offset: 0x00003D20
		// (set) Token: 0x0600065F RID: 1631 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000165")]
		public Vector3 position
		{
			[Token(Token = "0x600065E")]
			[Address(RVA = "0xCA95C0", Offset = "0xCA89C0", VA = "0x10CA95C0")]
			get
			{
				return default(Vector3);
			}
			[Token(Token = "0x600065F")]
			[Address(RVA = "0xCA9D20", Offset = "0xCA9120", VA = "0x10CA9D20")]
			set
			{
			}
		}

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x06000660 RID: 1632 RVA: 0x00005B38 File Offset: 0x00003D38
		// (set) Token: 0x06000661 RID: 1633 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000166")]
		public Vector3 localPosition
		{
			[Token(Token = "0x6000660")]
			[Address(RVA = "0xCA9390", Offset = "0xCA8790", VA = "0x10CA9390")]
			get
			{
				return default(Vector3);
			}
			[Token(Token = "0x6000661")]
			[Address(RVA = "0xCA9B60", Offset = "0xCA8F60", VA = "0x10CA9B60")]
			set
			{
			}
		}

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x06000662 RID: 1634 RVA: 0x00005B50 File Offset: 0x00003D50
		// (set) Token: 0x06000663 RID: 1635 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000167")]
		public Vector3 eulerAngles
		{
			[Token(Token = "0x6000662")]
			[Address(RVA = "0xCA9140", Offset = "0xCA8540", VA = "0x10CA9140")]
			get
			{
				return default(Vector3);
			}
			[Token(Token = "0x6000663")]
			[Address(RVA = "0xCA9920", Offset = "0xCA8D20", VA = "0x10CA9920")]
			set
			{
			}
		}

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x06000664 RID: 1636 RVA: 0x00005B68 File Offset: 0x00003D68
		// (set) Token: 0x06000665 RID: 1637 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000168")]
		public Vector3 localEulerAngles
		{
			[Token(Token = "0x6000664")]
			[Address(RVA = "0xCA92F0", Offset = "0xCA86F0", VA = "0x10CA92F0")]
			get
			{
				return default(Vector3);
			}
			[Token(Token = "0x6000665")]
			[Address(RVA = "0xCA9A90", Offset = "0xCA8E90", VA = "0x10CA9A90")]
			set
			{
			}
		}

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x06000666 RID: 1638 RVA: 0x00005B80 File Offset: 0x00003D80
		[Token(Token = "0x17000169")]
		public Vector3 right
		{
			[Token(Token = "0x6000666")]
			[Address(RVA = "0xCA9600", Offset = "0xCA8A00", VA = "0x10CA9600")]
			get
			{
				return default(Vector3);
			}
		}

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x06000667 RID: 1639 RVA: 0x00005B98 File Offset: 0x00003D98
		[Token(Token = "0x1700016A")]
		public Vector3 up
		{
			[Token(Token = "0x6000667")]
			[Address(RVA = "0xCA97B0", Offset = "0xCA8BB0", VA = "0x10CA97B0")]
			get
			{
				return default(Vector3);
			}
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x06000668 RID: 1640 RVA: 0x00005BB0 File Offset: 0x00003DB0
		// (set) Token: 0x06000669 RID: 1641 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700016B")]
		public Vector3 forward
		{
			[Token(Token = "0x6000668")]
			[Address(RVA = "0xCA91B0", Offset = "0xCA85B0", VA = "0x10CA91B0")]
			get
			{
				return default(Vector3);
			}
			[Token(Token = "0x6000669")]
			[Address(RVA = "0xCA99C0", Offset = "0xCA8DC0", VA = "0x10CA99C0")]
			set
			{
			}
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x0600066A RID: 1642 RVA: 0x00005BC8 File Offset: 0x00003DC8
		// (set) Token: 0x0600066B RID: 1643 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700016C")]
		public Quaternion rotation
		{
			[Token(Token = "0x600066A")]
			[Address(RVA = "0xCA9770", Offset = "0xCA8B70", VA = "0x10CA9770")]
			get
			{
				return default(Quaternion);
			}
			[Token(Token = "0x600066B")]
			[Address(RVA = "0xCA9D80", Offset = "0xCA9180", VA = "0x10CA9D80")]
			set
			{
			}
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x0600066C RID: 1644 RVA: 0x00005BE0 File Offset: 0x00003DE0
		// (set) Token: 0x0600066D RID: 1645 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700016D")]
		public Quaternion localRotation
		{
			[Token(Token = "0x600066C")]
			[Address(RVA = "0xCA9400", Offset = "0xCA8800", VA = "0x10CA9400")]
			get
			{
				return default(Quaternion);
			}
			[Token(Token = "0x600066D")]
			[Address(RVA = "0xCA9BC0", Offset = "0xCA8FC0", VA = "0x10CA9BC0")]
			set
			{
			}
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x0600066E RID: 1646 RVA: 0x00005BF8 File Offset: 0x00003DF8
		// (set) Token: 0x0600066F RID: 1647 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700016E")]
		public Vector3 localScale
		{
			[Token(Token = "0x600066E")]
			[Address(RVA = "0xCA9470", Offset = "0xCA8870", VA = "0x10CA9470")]
			get
			{
				return default(Vector3);
			}
			[Token(Token = "0x600066F")]
			[Address(RVA = "0xCA9C20", Offset = "0xCA9020", VA = "0x10CA9C20")]
			set
			{
			}
		}

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x06000670 RID: 1648 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x06000671 RID: 1649 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700016F")]
		public Transform parent
		{
			[Token(Token = "0x6000670")]
			[Address(RVA = "0xCA84B0", Offset = "0xCA78B0", VA = "0x10CA84B0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000671")]
			[Address(RVA = "0xCA9C50", Offset = "0xCA9050", VA = "0x10CA9C50")]
			set
			{
			}
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x06000672 RID: 1650 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x06000673 RID: 1651 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000170")]
		internal Transform parentInternal
		{
			[Token(Token = "0x6000672")]
			[Address(RVA = "0xCA84B0", Offset = "0xCA78B0", VA = "0x10CA84B0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000673")]
			[Address(RVA = "0xCA8CC0", Offset = "0xCA80C0", VA = "0x10CA8CC0")]
			set
			{
			}
		}

		// Token: 0x06000674 RID: 1652 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000674")]
		[Address(RVA = "0xCA84B0", Offset = "0xCA78B0", VA = "0x10CA84B0")]
		private Transform GetParent()
		{
			return null;
		}

		// Token: 0x06000675 RID: 1653 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000675")]
		[Address(RVA = "0xCA8CC0", Offset = "0xCA80C0", VA = "0x10CA8CC0")]
		public void SetParent(Transform p)
		{
		}

		// Token: 0x06000676 RID: 1654 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000676")]
		[Address(RVA = "0xCA8C90", Offset = "0xCA8090", VA = "0x10CA8C90")]
		[FreeFunction]
		public void SetParent(Transform parent, bool worldPositionStays)
		{
		}

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x06000677 RID: 1655 RVA: 0x00005C10 File Offset: 0x00003E10
		[Token(Token = "0x17000171")]
		public Matrix4x4 worldToLocalMatrix
		{
			[Token(Token = "0x6000677")]
			[Address(RVA = "0xCA98E0", Offset = "0xCA8CE0", VA = "0x10CA98E0")]
			get
			{
				return default(Matrix4x4);
			}
		}

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x06000678 RID: 1656 RVA: 0x00005C28 File Offset: 0x00003E28
		[Token(Token = "0x17000172")]
		public Matrix4x4 localToWorldMatrix
		{
			[Token(Token = "0x6000678")]
			[Address(RVA = "0xCA94E0", Offset = "0xCA88E0", VA = "0x10CA94E0")]
			get
			{
				return default(Matrix4x4);
			}
		}

		// Token: 0x06000679 RID: 1657 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000679")]
		[Address(RVA = "0xCA8F40", Offset = "0xCA8340", VA = "0x10CA8F40")]
		public void Translate(Vector3 translation, [Attribute(Name = "DefaultValueAttribute", RVA = "0x1ECF0", Offset = "0x1E0F0")] Space relativeTo)
		{
		}

		// Token: 0x0600067A RID: 1658 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600067A")]
		[Address(RVA = "0xCA8E20", Offset = "0xCA8220", VA = "0x10CA8E20")]
		public void Translate(Vector3 translation)
		{
		}

		// Token: 0x0600067B RID: 1659 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600067B")]
		[Address(RVA = "0xCA8970", Offset = "0xCA7D70", VA = "0x10CA8970")]
		public void Rotate(Vector3 eulers, [Attribute(Name = "DefaultValueAttribute", RVA = "0x1ECF0", Offset = "0x1E0F0")] Space relativeTo)
		{
		}

		// Token: 0x0600067C RID: 1660 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600067C")]
		[Address(RVA = "0xCA8C00", Offset = "0xCA8000", VA = "0x10CA8C00")]
		public void Rotate(Vector3 eulers)
		{
		}

		// Token: 0x0600067D RID: 1661 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600067D")]
		[Address(RVA = "0xCA8850", Offset = "0xCA7C50", VA = "0x10CA8850")]
		public void LookAt(Transform target)
		{
		}

		// Token: 0x0600067E RID: 1662 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600067E")]
		[Address(RVA = "0xCA8750", Offset = "0xCA7B50", VA = "0x10CA8750")]
		public void LookAt(Vector3 worldPosition, [Attribute(Name = "DefaultValueAttribute", RVA = "0xC550", Offset = "0xB950")] Vector3 worldUp)
		{
		}

		// Token: 0x0600067F RID: 1663 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600067F")]
		[Address(RVA = "0xCA87B0", Offset = "0xCA7BB0", VA = "0x10CA87B0")]
		public void LookAt(Vector3 worldPosition)
		{
		}

		// Token: 0x06000680 RID: 1664 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000680")]
		[Address(RVA = "0xCA8570", Offset = "0xCA7970", VA = "0x10CA8570")]
		[FreeFunction]
		private void Internal_LookAt(Vector3 worldPosition, Vector3 worldUp)
		{
		}

		// Token: 0x06000681 RID: 1665 RVA: 0x00005C40 File Offset: 0x00003E40
		[Token(Token = "0x6000681")]
		[Address(RVA = "0xCA8D50", Offset = "0xCA8150", VA = "0x10CA8D50")]
		public Vector3 TransformDirection(Vector3 direction)
		{
			return default(Vector3);
		}

		// Token: 0x06000682 RID: 1666 RVA: 0x00005C58 File Offset: 0x00003E58
		[Token(Token = "0x6000682")]
		[Address(RVA = "0xCA85D0", Offset = "0xCA79D0", VA = "0x10CA85D0")]
		public Vector3 InverseTransformDirection(Vector3 direction)
		{
			return default(Vector3);
		}

		// Token: 0x06000683 RID: 1667 RVA: 0x00005C70 File Offset: 0x00003E70
		[Token(Token = "0x6000683")]
		[Address(RVA = "0xCA86D0", Offset = "0xCA7AD0", VA = "0x10CA86D0")]
		public Vector3 InverseTransformVector(Vector3 vector)
		{
			return default(Vector3);
		}

		// Token: 0x06000684 RID: 1668 RVA: 0x00005C88 File Offset: 0x00003E88
		[Token(Token = "0x6000684")]
		[Address(RVA = "0xCA8DD0", Offset = "0xCA81D0", VA = "0x10CA8DD0")]
		public Vector3 TransformPoint(Vector3 position)
		{
			return default(Vector3);
		}

		// Token: 0x06000685 RID: 1669 RVA: 0x00005CA0 File Offset: 0x00003EA0
		[Token(Token = "0x6000685")]
		[Address(RVA = "0xCA8650", Offset = "0xCA7A50", VA = "0x10CA8650")]
		public Vector3 InverseTransformPoint(Vector3 position)
		{
			return default(Vector3);
		}

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x06000686 RID: 1670 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000173")]
		public Transform root
		{
			[Token(Token = "0x6000686")]
			[Address(RVA = "0xCA84E0", Offset = "0xCA78E0", VA = "0x10CA84E0")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000687 RID: 1671 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000687")]
		[Address(RVA = "0xCA84E0", Offset = "0xCA78E0", VA = "0x10CA84E0")]
		private Transform GetRoot()
		{
			return null;
		}

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x06000688 RID: 1672 RVA: 0x00005CB8 File Offset: 0x00003EB8
		[Token(Token = "0x17000174")]
		public int childCount
		{
			[Token(Token = "0x6000688")]
			[Address(RVA = "0xCA9110", Offset = "0xCA8510", VA = "0x10CA9110")]
			[NativeMethod]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000689 RID: 1673 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000689")]
		[Address(RVA = "0xCA8350", Offset = "0xCA7750", VA = "0x10CA8350")]
		[FreeFunction]
		public void DetachChildren()
		{
		}

		// Token: 0x0600068A RID: 1674 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600068A")]
		[Address(RVA = "0xCA8C30", Offset = "0xCA8030", VA = "0x10CA8C30")]
		public void SetAsFirstSibling()
		{
		}

		// Token: 0x0600068B RID: 1675 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600068B")]
		[Address(RVA = "0xCA8C60", Offset = "0xCA8060", VA = "0x10CA8C60")]
		public void SetAsLastSibling()
		{
		}

		// Token: 0x0600068C RID: 1676 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600068C")]
		[Address(RVA = "0xCA8CF0", Offset = "0xCA80F0", VA = "0x10CA8CF0")]
		public void SetSiblingIndex(int index)
		{
		}

		// Token: 0x0600068D RID: 1677 RVA: 0x00005CD0 File Offset: 0x00003ED0
		[Token(Token = "0x600068D")]
		[Address(RVA = "0xCA8510", Offset = "0xCA7910", VA = "0x10CA8510")]
		public int GetSiblingIndex()
		{
			return 0;
		}

		// Token: 0x0600068E RID: 1678 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600068E")]
		[Address(RVA = "0xCA8380", Offset = "0xCA7780", VA = "0x10CA8380")]
		[FreeFunction]
		private static Transform FindRelativeTransformWithPath(Transform transform, string path, [Attribute(Name = "DefaultValueAttribute", RVA = "0x6C80", Offset = "0x6080")] bool isActiveOnly)
		{
			return null;
		}

		// Token: 0x0600068F RID: 1679 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600068F")]
		[Address(RVA = "0xCA83B0", Offset = "0xCA77B0", VA = "0x10CA83B0")]
		public Transform Find(string n)
		{
			return null;
		}

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x06000690 RID: 1680 RVA: 0x00005CE8 File Offset: 0x00003EE8
		[Token(Token = "0x17000175")]
		public Vector3 lossyScale
		{
			[Token(Token = "0x6000690")]
			[Address(RVA = "0xCA9550", Offset = "0xCA8950", VA = "0x10CA9550")]
			[NativeMethod]
			get
			{
				return default(Vector3);
			}
		}

		// Token: 0x06000691 RID: 1681 RVA: 0x00005D00 File Offset: 0x00003F00
		[Token(Token = "0x6000691")]
		[Address(RVA = "0xCA8720", Offset = "0xCA7B20", VA = "0x10CA8720")]
		[FreeFunction]
		public bool IsChildOf([NotNull] Transform parent)
		{
			return default(bool);
		}

		// Token: 0x17000176 RID: 374
		// (set) Token: 0x06000692 RID: 1682 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000176")]
		[NativeProperty]
		public bool hasChanged
		{
			[Token(Token = "0x6000692")]
			[Address(RVA = "0xCA9A60", Offset = "0xCA8E60", VA = "0x10CA9A60")]
			set
			{
			}
		}

		// Token: 0x06000693 RID: 1683 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000693")]
		[Address(RVA = "0xCA8460", Offset = "0xCA7860", VA = "0x10CA8460", Slot = "4")]
		public IEnumerator GetEnumerator()
		{
			return null;
		}

		// Token: 0x06000694 RID: 1684 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000694")]
		[Address(RVA = "0xCA8430", Offset = "0xCA7830", VA = "0x10CA8430")]
		[NativeThrows]
		[FreeFunction]
		public Transform GetChild(int index)
		{
			return null;
		}

		// Token: 0x06000695 RID: 1685 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000695")]
		[Address(RVA = "0xCA9590", Offset = "0xCA8990", VA = "0x10CA9590")]
		private void get_position_Injected(out Vector3 ret)
		{
		}

		// Token: 0x06000696 RID: 1686 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000696")]
		[Address(RVA = "0xCA9CF0", Offset = "0xCA90F0", VA = "0x10CA9CF0")]
		private void set_position_Injected(ref Vector3 value)
		{
		}

		// Token: 0x06000697 RID: 1687 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000697")]
		[Address(RVA = "0xCA9360", Offset = "0xCA8760", VA = "0x10CA9360")]
		private void get_localPosition_Injected(out Vector3 ret)
		{
		}

		// Token: 0x06000698 RID: 1688 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000698")]
		[Address(RVA = "0xCA9B30", Offset = "0xCA8F30", VA = "0x10CA9B30")]
		private void set_localPosition_Injected(ref Vector3 value)
		{
		}

		// Token: 0x06000699 RID: 1689 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000699")]
		[Address(RVA = "0xCA9740", Offset = "0xCA8B40", VA = "0x10CA9740")]
		private void get_rotation_Injected(out Quaternion ret)
		{
		}

		// Token: 0x0600069A RID: 1690 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600069A")]
		[Address(RVA = "0xCA9D50", Offset = "0xCA9150", VA = "0x10CA9D50")]
		private void set_rotation_Injected(ref Quaternion value)
		{
		}

		// Token: 0x0600069B RID: 1691 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600069B")]
		[Address(RVA = "0xCA93D0", Offset = "0xCA87D0", VA = "0x10CA93D0")]
		private void get_localRotation_Injected(out Quaternion ret)
		{
		}

		// Token: 0x0600069C RID: 1692 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600069C")]
		[Address(RVA = "0xCA9B90", Offset = "0xCA8F90", VA = "0x10CA9B90")]
		private void set_localRotation_Injected(ref Quaternion value)
		{
		}

		// Token: 0x0600069D RID: 1693 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600069D")]
		[Address(RVA = "0xCA9440", Offset = "0xCA8840", VA = "0x10CA9440")]
		private void get_localScale_Injected(out Vector3 ret)
		{
		}

		// Token: 0x0600069E RID: 1694 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600069E")]
		[Address(RVA = "0xCA9BF0", Offset = "0xCA8FF0", VA = "0x10CA9BF0")]
		private void set_localScale_Injected(ref Vector3 value)
		{
		}

		// Token: 0x0600069F RID: 1695 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600069F")]
		[Address(RVA = "0xCA98B0", Offset = "0xCA8CB0", VA = "0x10CA98B0")]
		private void get_worldToLocalMatrix_Injected(out Matrix4x4 ret)
		{
		}

		// Token: 0x060006A0 RID: 1696 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006A0")]
		[Address(RVA = "0xCA94B0", Offset = "0xCA88B0", VA = "0x10CA94B0")]
		private void get_localToWorldMatrix_Injected(out Matrix4x4 ret)
		{
		}

		// Token: 0x060006A1 RID: 1697 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006A1")]
		[Address(RVA = "0xCA8540", Offset = "0xCA7940", VA = "0x10CA8540")]
		private void Internal_LookAt_Injected(ref Vector3 worldPosition, ref Vector3 worldUp)
		{
		}

		// Token: 0x060006A2 RID: 1698 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006A2")]
		[Address(RVA = "0xCA8D20", Offset = "0xCA8120", VA = "0x10CA8D20")]
		private void TransformDirection_Injected(ref Vector3 direction, out Vector3 ret)
		{
		}

		// Token: 0x060006A3 RID: 1699 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006A3")]
		[Address(RVA = "0xCA85A0", Offset = "0xCA79A0", VA = "0x10CA85A0")]
		private void InverseTransformDirection_Injected(ref Vector3 direction, out Vector3 ret)
		{
		}

		// Token: 0x060006A4 RID: 1700 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006A4")]
		[Address(RVA = "0xCA86A0", Offset = "0xCA7AA0", VA = "0x10CA86A0")]
		private void InverseTransformVector_Injected(ref Vector3 vector, out Vector3 ret)
		{
		}

		// Token: 0x060006A5 RID: 1701 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006A5")]
		[Address(RVA = "0xCA8DA0", Offset = "0xCA81A0", VA = "0x10CA8DA0")]
		private void TransformPoint_Injected(ref Vector3 position, out Vector3 ret)
		{
		}

		// Token: 0x060006A6 RID: 1702 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006A6")]
		[Address(RVA = "0xCA8620", Offset = "0xCA7A20", VA = "0x10CA8620")]
		private void InverseTransformPoint_Injected(ref Vector3 position, out Vector3 ret)
		{
		}

		// Token: 0x060006A7 RID: 1703 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006A7")]
		[Address(RVA = "0xCA9520", Offset = "0xCA8920", VA = "0x10CA9520")]
		private void get_lossyScale_Injected(out Vector3 ret)
		{
		}

		// Token: 0x020000EE RID: 238
		[Token(Token = "0x20000EE")]
		private class Enumerator : IEnumerator
		{
			// Token: 0x060006A8 RID: 1704 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60006A8")]
			[Address(RVA = "0x5AC320", Offset = "0x5AB720", VA = "0x105AC320")]
			internal Enumerator(Transform outer)
			{
			}

			// Token: 0x17000177 RID: 375
			// (get) Token: 0x060006A9 RID: 1705 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x17000177")]
			public object Current
			{
				[Token(Token = "0x60006A9")]
				[Address(RVA = "0xCA0820", Offset = "0xC9FC20", VA = "0x10CA0820", Slot = "5")]
				get
				{
					return null;
				}
			}

			// Token: 0x060006AA RID: 1706 RVA: 0x00005D18 File Offset: 0x00003F18
			[Token(Token = "0x60006AA")]
			[Address(RVA = "0xCA07D0", Offset = "0xC9FBD0", VA = "0x10CA07D0", Slot = "4")]
			public bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x060006AB RID: 1707 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60006AB")]
			[Address(RVA = "0x548150", Offset = "0x547550", VA = "0x10548150", Slot = "6")]
			public void Reset()
			{
			}

			// Token: 0x040003DD RID: 989
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40003DD")]
			private Transform outer;

			// Token: 0x040003DE RID: 990
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x40003DE")]
			private int currentIndex;
		}
	}
}
