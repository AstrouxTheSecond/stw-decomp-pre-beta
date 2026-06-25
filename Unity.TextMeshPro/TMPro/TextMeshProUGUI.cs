using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.UI;

namespace TMPro
{
	// Token: 0x020000A0 RID: 160
	[Token(Token = "0x2000070")]
	[DisallowMultipleComponent]
	[ExecuteAlways]
	[RequireComponent(typeof(RectTransform))]
	[RequireComponent(typeof(CanvasRenderer))]
	[Attribute(Name = "AddComponentMenu", RVA = "0x195B0", Offset = "0x189B0")]
	[Attribute(Name = "HelpURLAttribute", RVA = "0x195B0", Offset = "0x189B0")]
	public class TextMeshProUGUI : TMP_Text, ILayoutElement
	{
		// Token: 0x060005D8 RID: 1496 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000565")]
		[Address(RVA = "0x787340", Offset = "0x786740", VA = "0x10787340", Slot = "4")]
		protected override void Awake()
		{
		}

		// Token: 0x060005D9 RID: 1497 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000566")]
		[Address(RVA = "0x7960C0", Offset = "0x7954C0", VA = "0x107960C0", Slot = "5")]
		protected override void OnEnable()
		{
		}

		// Token: 0x060005DA RID: 1498 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000567")]
		[Address(RVA = "0x795F50", Offset = "0x795350", VA = "0x10795F50", Slot = "7")]
		protected override void OnDisable()
		{
		}

		// Token: 0x060005DB RID: 1499 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000568")]
		[Address(RVA = "0x795DC0", Offset = "0x7951C0", VA = "0x10795DC0", Slot = "8")]
		protected override void OnDestroy()
		{
		}

		// Token: 0x060005DC RID: 1500 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000569")]
		[Address(RVA = "0x795660", Offset = "0x794A60", VA = "0x10795660", Slot = "89")]
		protected override void LoadFontAsset()
		{
		}

		// Token: 0x060005DD RID: 1501 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600056A")]
		[Address(RVA = "0x7948A0", Offset = "0x793CA0", VA = "0x107948A0")]
		private Canvas GetCanvas()
		{
			return null;
		}

		// Token: 0x060005DE RID: 1502 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600056B")]
		[Address(RVA = "0x799ED0", Offset = "0x7992D0", VA = "0x10799ED0")]
		private void UpdateEnvMapMatrix()
		{
		}

		// Token: 0x060005DF RID: 1503 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600056C")]
		[Address(RVA = "0x787CF0", Offset = "0x7870F0", VA = "0x10787CF0")]
		private void EnableMasking()
		{
		}

		// Token: 0x060005E0 RID: 1504 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600056D")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		private void DisableMasking()
		{
		}

		// Token: 0x060005E1 RID: 1505 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600056E")]
		[Address(RVA = "0x79A220", Offset = "0x799620", VA = "0x1079A220")]
		private void UpdateMask()
		{
		}

		// Token: 0x060005E2 RID: 1506 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600056F")]
		[Address(RVA = "0x794E20", Offset = "0x794220", VA = "0x10794E20", Slot = "91")]
		protected override Material GetMaterial(Material mat)
		{
			return null;
		}

		// Token: 0x060005E3 RID: 1507 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000570")]
		[Address(RVA = "0x794F50", Offset = "0x794350", VA = "0x10794F50", Slot = "95")]
		protected override Material[] GetMaterials(Material[] mats)
		{
			return null;
		}

		// Token: 0x060005E4 RID: 1508 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000571")]
		[Address(RVA = "0x331AA0", Offset = "0x330EA0", VA = "0x10331AA0", Slot = "90")]
		protected override void SetSharedMaterial(Material mat)
		{
		}

		// Token: 0x060005E5 RID: 1509 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000572")]
		[Address(RVA = "0x795170", Offset = "0x794570", VA = "0x10795170", Slot = "93")]
		protected override Material[] GetSharedMaterials()
		{
			return null;
		}

		// Token: 0x060005E6 RID: 1510 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000573")]
		[Address(RVA = "0x7997E0", Offset = "0x798BE0", VA = "0x107997E0", Slot = "94")]
		protected override void SetSharedMaterials(Material[] materials)
		{
		}

		// Token: 0x060005E7 RID: 1511 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000574")]
		[Address(RVA = "0x7993E0", Offset = "0x7987E0", VA = "0x107993E0", Slot = "99")]
		protected override void SetOutlineThickness(float thickness)
		{
		}

		// Token: 0x060005E8 RID: 1512 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000575")]
		[Address(RVA = "0x798F70", Offset = "0x798370", VA = "0x10798F70", Slot = "97")]
		protected override void SetFaceColor(Color32 color)
		{
		}

		// Token: 0x060005E9 RID: 1513 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000576")]
		[Address(RVA = "0x7992D0", Offset = "0x7986D0", VA = "0x107992D0", Slot = "98")]
		protected override void SetOutlineColor(Color32 color)
		{
		}

		// Token: 0x060005EA RID: 1514 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000577")]
		[Address(RVA = "0x799690", Offset = "0x798A90", VA = "0x10799690", Slot = "100")]
		protected override void SetShaderDepth()
		{
		}

		// Token: 0x060005EB RID: 1515 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000578")]
		[Address(RVA = "0x798BE0", Offset = "0x797FE0", VA = "0x10798BE0", Slot = "101")]
		protected override void SetCulling()
		{
		}

		// Token: 0x060005EC RID: 1516 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000579")]
		[Address(RVA = "0x7995D0", Offset = "0x7989D0", VA = "0x107995D0")]
		private void SetPerspectiveCorrection()
		{
		}

		// Token: 0x060005ED RID: 1517 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600057A")]
		[Address(RVA = "0x799250", Offset = "0x798650", VA = "0x10799250")]
		private void SetMeshArrays(int size)
		{
		}

		// Token: 0x060005EE RID: 1518 RVA: 0x000046B0 File Offset: 0x000028B0
		[Token(Token = "0x600057B")]
		[Address(RVA = "0x796B90", Offset = "0x795F90", VA = "0x10796B90", Slot = "114")]
		internal override int SetArraySizes(TMP_Text.UnicodeChar[] unicodeChars)
		{
			return 0;
		}

		// Token: 0x060005EF RID: 1519 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600057C")]
		[Address(RVA = "0x787760", Offset = "0x786B60", VA = "0x10787760", Slot = "119")]
		public override void ComputeMarginSize()
		{
		}

		// Token: 0x060005F0 RID: 1520 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600057D")]
		[Address(RVA = "0x795F10", Offset = "0x795310", VA = "0x10795F10", Slot = "13")]
		protected override void OnDidApplyAnimationProperties()
		{
		}

		// Token: 0x060005F1 RID: 1521 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600057E")]
		[Address(RVA = "0x795CA0", Offset = "0x7950A0", VA = "0x10795CA0", Slot = "15")]
		protected override void OnCanvasHierarchyChanged()
		{
		}

		// Token: 0x060005F2 RID: 1522 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600057F")]
		[Address(RVA = "0x796960", Offset = "0x795D60", VA = "0x10796960", Slot = "12")]
		protected override void OnTransformParentChanged()
		{
		}

		// Token: 0x060005F3 RID: 1523 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000580")]
		[Address(RVA = "0x7965C0", Offset = "0x7959C0", VA = "0x107965C0", Slot = "10")]
		protected override void OnRectTransformDimensionsChange()
		{
		}

		// Token: 0x060005F4 RID: 1524 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000581")]
		[Address(RVA = "0x795540", Offset = "0x794940", VA = "0x10795540", Slot = "132")]
		internal override void InternalUpdate()
		{
		}

		// Token: 0x060005F5 RID: 1525 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000582")]
		[Address(RVA = "0x7962E0", Offset = "0x7956E0", VA = "0x107962E0")]
		private void OnPreRenderCanvas()
		{
		}

		// Token: 0x060005F6 RID: 1526 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000583")]
		[Address(RVA = "0x787F60", Offset = "0x787360", VA = "0x10787F60", Slot = "142")]
		protected virtual void GenerateTextMesh()
		{
		}

		// Token: 0x060005F7 RID: 1527 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000584")]
		[Address(RVA = "0x795290", Offset = "0x794690", VA = "0x10795290", Slot = "105")]
		protected override Vector3[] GetTextContainerLocalCorners()
		{
			return null;
		}

		// Token: 0x060005F8 RID: 1528 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000585")]
		[Address(RVA = "0x796A80", Offset = "0x795E80", VA = "0x10796A80", Slot = "127")]
		protected override void SetActiveSubMeshes(bool state)
		{
		}

		// Token: 0x060005F9 RID: 1529 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000586")]
		[Address(RVA = "0x787BF0", Offset = "0x786FF0", VA = "0x10787BF0", Slot = "128")]
		protected override void DestroySubMeshObjects()
		{
		}

		// Token: 0x060005FA RID: 1530 RVA: 0x000046C8 File Offset: 0x000028C8
		[Token(Token = "0x6000587")]
		[Address(RVA = "0x7949C0", Offset = "0x793DC0", VA = "0x107949C0", Slot = "116")]
		protected override Bounds GetCompoundBounds()
		{
			return default(Bounds);
		}

		// Token: 0x060005FB RID: 1531 RVA: 0x000046E0 File Offset: 0x000028E0
		[Token(Token = "0x6000588")]
		[Address(RVA = "0x794590", Offset = "0x793990", VA = "0x10794590", Slot = "117")]
		internal override Rect GetCanvasSpaceClippingRect()
		{
			return default(Rect);
		}

		// Token: 0x060005FC RID: 1532 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000589")]
		[Address(RVA = "0x79AB40", Offset = "0x799F40", VA = "0x1079AB40")]
		private void UpdateSDFScale(float scaleDelta)
		{
		}

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x060005FD RID: 1533 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000147")]
		public override Material materialForRendering
		{
			[Token(Token = "0x600058A")]
			[Address(RVA = "0x79B660", Offset = "0x79AA60", VA = "0x1079B660", Slot = "34")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x060005FE RID: 1534 RVA: 0x000046F8 File Offset: 0x000028F8
		// (set) Token: 0x060005FF RID: 1535 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000148")]
		public override bool autoSizeTextContainer
		{
			[Token(Token = "0x600058B")]
			[Address(RVA = "0x333120", Offset = "0x332520", VA = "0x10333120", Slot = "75")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x600058C")]
			[Address(RVA = "0x79B740", Offset = "0x79AB40", VA = "0x1079B740", Slot = "76")]
			set
			{
			}
		}

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x06000600 RID: 1536 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000149")]
		public override Mesh mesh
		{
			[Token(Token = "0x600058D")]
			[Address(RVA = "0x1C68E0", Offset = "0x1C5CE0", VA = "0x101C68E0", Slot = "77")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x06000601 RID: 1537 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700014A")]
		public new CanvasRenderer canvasRenderer
		{
			[Token(Token = "0x600058E")]
			[Address(RVA = "0x79B5C0", Offset = "0x79A9C0", VA = "0x1079B5C0")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000602 RID: 1538 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600058F")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "133")]
		public void CalculateLayoutInputHorizontal()
		{
		}

		// Token: 0x06000603 RID: 1539 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000590")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "134")]
		public void CalculateLayoutInputVertical()
		{
		}

		// Token: 0x06000604 RID: 1540 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000591")]
		[Address(RVA = "0x799BE0", Offset = "0x798FE0", VA = "0x10799BE0", Slot = "28")]
		public override void SetVerticesDirty()
		{
		}

		// Token: 0x06000605 RID: 1541 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000592")]
		[Address(RVA = "0x799080", Offset = "0x798480", VA = "0x10799080", Slot = "27")]
		public override void SetLayoutDirty()
		{
		}

		// Token: 0x06000606 RID: 1542 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000593")]
		[Address(RVA = "0x799160", Offset = "0x798560", VA = "0x10799160", Slot = "29")]
		public override void SetMaterialDirty()
		{
		}

		// Token: 0x06000607 RID: 1543 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000594")]
		[Address(RVA = "0x32EB10", Offset = "0x32DF10", VA = "0x1032EB10", Slot = "26")]
		public override void SetAllDirty()
		{
		}

		// Token: 0x06000608 RID: 1544 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000595")]
		[Address(RVA = "0x787B30", Offset = "0x786F30", VA = "0x10787B30")]
		private IEnumerator DelayedGraphicRebuild()
		{
			return null;
		}

		// Token: 0x06000609 RID: 1545 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000596")]
		[Address(RVA = "0x787B90", Offset = "0x786F90", VA = "0x10787B90")]
		private IEnumerator DelayedMaterialRebuild()
		{
			return null;
		}

		// Token: 0x0600060A RID: 1546 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000597")]
		[Address(RVA = "0x7969A0", Offset = "0x795DA0", VA = "0x107969A0", Slot = "37")]
		public override void Rebuild(CanvasUpdate update)
		{
		}

		// Token: 0x0600060B RID: 1547 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000598")]
		[Address(RVA = "0x79AE10", Offset = "0x79A210", VA = "0x1079AE10")]
		private void UpdateSubObjectPivot()
		{
		}

		// Token: 0x0600060C RID: 1548 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000599")]
		[Address(RVA = "0x795090", Offset = "0x794490", VA = "0x10795090", Slot = "58")]
		public override Material GetModifiedMaterial(Material baseMaterial)
		{
			return null;
		}

		// Token: 0x0600060D RID: 1549 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600059A")]
		[Address(RVA = "0x79A8D0", Offset = "0x799CD0", VA = "0x1079A8D0", Slot = "40")]
		protected override void UpdateMaterial()
		{
		}

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x0600060E RID: 1550 RVA: 0x00004710 File Offset: 0x00002910
		// (set) Token: 0x0600060F RID: 1551 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700014B")]
		public Vector4 maskOffset
		{
			[Token(Token = "0x600059B")]
			[Address(RVA = "0x79B640", Offset = "0x79AA40", VA = "0x1079B640")]
			get
			{
				return default(Vector4);
			}
			[Token(Token = "0x600059C")]
			[Address(RVA = "0x79B7C0", Offset = "0x79ABC0", VA = "0x1079B7C0")]
			set
			{
			}
		}

		// Token: 0x06000610 RID: 1552 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600059D")]
		[Address(RVA = "0x1AA6E0", Offset = "0x1A9AE0", VA = "0x101AA6E0", Slot = "63")]
		public override void RecalculateClipping()
		{
		}

		// Token: 0x06000611 RID: 1553 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600059E")]
		[Address(RVA = "0x7878D0", Offset = "0x786CD0", VA = "0x107878D0", Slot = "59")]
		public override void Cull(Rect clipRect, bool validRect)
		{
		}

		// Token: 0x06000612 RID: 1554 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600059F")]
		[Address(RVA = "0x799CC0", Offset = "0x7990C0", VA = "0x10799CC0", Slot = "102")]
		internal override void UpdateCulling()
		{
		}

		// Token: 0x06000613 RID: 1555 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005A0")]
		[Address(RVA = "0x79AA20", Offset = "0x799E20", VA = "0x1079AA20", Slot = "111")]
		public override void UpdateMeshPadding()
		{
		}

		// Token: 0x06000614 RID: 1556 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005A1")]
		[Address(RVA = "0x7954A0", Offset = "0x7948A0", VA = "0x107954A0", Slot = "112")]
		protected override void InternalCrossFadeColor(Color targetColor, float duration, bool ignoreTimeScale, bool useAlpha)
		{
		}

		// Token: 0x06000615 RID: 1557 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005A2")]
		[Address(RVA = "0x795410", Offset = "0x794810", VA = "0x10795410", Slot = "113")]
		protected override void InternalCrossFadeAlpha(float alpha, float duration, bool ignoreTimeScale)
		{
		}

		// Token: 0x06000616 RID: 1558 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005A3")]
		[Address(RVA = "0x787ED0", Offset = "0x7872D0", VA = "0x10787ED0", Slot = "106")]
		public override void ForceMeshUpdate(bool ignoreActiveState = false, bool forceTextReparsing = false)
		{
		}

		// Token: 0x06000617 RID: 1559 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60005A4")]
		[Address(RVA = "0x795330", Offset = "0x794730", VA = "0x10795330", Slot = "118")]
		public override TMP_TextInfo GetTextInfo(string text)
		{
			return null;
		}

		// Token: 0x06000618 RID: 1560 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005A5")]
		[Address(RVA = "0x787650", Offset = "0x786A50", VA = "0x10787650", Slot = "129")]
		public override void ClearMesh()
		{
		}

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x06000619 RID: 1561 RVA: 0x00002050 File Offset: 0x00000250
		// (remove) Token: 0x0600061A RID: 1562 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x14000005")]
		public override event Action<TMP_TextInfo> OnPreRenderText
		{
			[Token(Token = "0x60005A6")]
			[Address(RVA = "0x79B540", Offset = "0x79A940", VA = "0x1079B540", Slot = "78")]
			[CompilerGenerated]
			add
			{
			}
			[Token(Token = "0x60005A7")]
			[Address(RVA = "0x79B6C0", Offset = "0x79AAC0", VA = "0x1079B6C0", Slot = "79")]
			[CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x0600061B RID: 1563 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005A8")]
		[Address(RVA = "0x79A1B0", Offset = "0x7995B0", VA = "0x1079A1B0", Slot = "107")]
		public override void UpdateGeometry(Mesh mesh, int index)
		{
		}

		// Token: 0x0600061C RID: 1564 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005A9")]
		[Address(RVA = "0x79AF00", Offset = "0x79A300", VA = "0x1079AF00", Slot = "108")]
		public override void UpdateVertexData(TMP_VertexDataUpdateFlags flags)
		{
		}

		// Token: 0x0600061D RID: 1565 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005AA")]
		[Address(RVA = "0x79B0C0", Offset = "0x79A4C0", VA = "0x1079B0C0", Slot = "109")]
		public override void UpdateVertexData()
		{
		}

		// Token: 0x0600061E RID: 1566 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005AB")]
		[Address(RVA = "0x3322A0", Offset = "0x3316A0", VA = "0x103322A0")]
		public void UpdateFontAsset()
		{
		}

		// Token: 0x0600061F RID: 1567 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005AC")]
		[Address(RVA = "0x79B4B0", Offset = "0x79A8B0", VA = "0x1079B4B0")]
		public TextMeshProUGUI()
		{
		}

		// Token: 0x06000620 RID: 1568 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60005AD")]
		[Address(RVA = "0x79B260", Offset = "0x79A660", VA = "0x1079B260")]
		static TextMeshProUGUI()
		{
		}

		// Token: 0x040005C1 RID: 1473
		[FieldOffset(Offset = "0x520")]
		[Token(Token = "0x400052C")]
		[SerializeField]
		private bool m_hasFontAssetChanged;

		// Token: 0x040005C2 RID: 1474
		[FieldOffset(Offset = "0x524")]
		[Token(Token = "0x400052D")]
		protected TMP_SubMeshUI[] m_subTextObjects;

		// Token: 0x040005C3 RID: 1475
		[FieldOffset(Offset = "0x528")]
		[Token(Token = "0x400052E")]
		private float m_previousLossyScaleY;

		// Token: 0x040005C4 RID: 1476
		[FieldOffset(Offset = "0x52C")]
		[Token(Token = "0x400052F")]
		private Vector3[] m_RectTransformCorners;

		// Token: 0x040005C5 RID: 1477
		[FieldOffset(Offset = "0x530")]
		[Token(Token = "0x4000530")]
		private CanvasRenderer m_canvasRenderer;

		// Token: 0x040005C6 RID: 1478
		[FieldOffset(Offset = "0x534")]
		[Token(Token = "0x4000531")]
		private Canvas m_canvas;

		// Token: 0x040005C7 RID: 1479
		[FieldOffset(Offset = "0x538")]
		[Token(Token = "0x4000532")]
		private bool m_isFirstAllocation;

		// Token: 0x040005C8 RID: 1480
		[FieldOffset(Offset = "0x53C")]
		[Token(Token = "0x4000533")]
		private int m_max_characters;

		// Token: 0x040005C9 RID: 1481
		[FieldOffset(Offset = "0x540")]
		[Token(Token = "0x4000534")]
		[SerializeField]
		private Material m_baseMaterial;

		// Token: 0x040005CA RID: 1482
		[FieldOffset(Offset = "0x544")]
		[Token(Token = "0x4000535")]
		private bool m_isScrollRegionSet;

		// Token: 0x040005CB RID: 1483
		[FieldOffset(Offset = "0x548")]
		[Token(Token = "0x4000536")]
		[SerializeField]
		private Vector4 m_maskOffset;

		// Token: 0x040005CC RID: 1484
		[FieldOffset(Offset = "0x558")]
		[Token(Token = "0x4000537")]
		private Matrix4x4 m_EnvMapMatrix;

		// Token: 0x040005CD RID: 1485
		[FieldOffset(Offset = "0x598")]
		[Token(Token = "0x4000538")]
		[NonSerialized]
		private bool m_isRegisteredForEvents;

		// Token: 0x040005CE RID: 1486
		[Token(Token = "0x4000539")]
		private static ProfilerMarker k_GenerateTextMarker;

		// Token: 0x040005CF RID: 1487
		[Token(Token = "0x400053A")]
		private static ProfilerMarker k_SetArraySizesMarker;

		// Token: 0x040005D0 RID: 1488
		[Token(Token = "0x400053B")]
		private static ProfilerMarker k_GenerateTextPhaseIMarker;

		// Token: 0x040005D1 RID: 1489
		[Token(Token = "0x400053C")]
		private static ProfilerMarker k_ParseMarkupTextMarker;

		// Token: 0x040005D2 RID: 1490
		[Token(Token = "0x400053D")]
		private static ProfilerMarker k_CharacterLookupMarker;

		// Token: 0x040005D3 RID: 1491
		[Token(Token = "0x400053E")]
		private static ProfilerMarker k_HandleGPOSFeaturesMarker;

		// Token: 0x040005D4 RID: 1492
		[Token(Token = "0x400053F")]
		private static ProfilerMarker k_CalculateVerticesPositionMarker;

		// Token: 0x040005D5 RID: 1493
		[Token(Token = "0x4000540")]
		private static ProfilerMarker k_ComputeTextMetricsMarker;

		// Token: 0x040005D6 RID: 1494
		[Token(Token = "0x4000541")]
		private static ProfilerMarker k_HandleVisibleCharacterMarker;

		// Token: 0x040005D7 RID: 1495
		[Token(Token = "0x4000542")]
		private static ProfilerMarker k_HandleWhiteSpacesMarker;

		// Token: 0x040005D8 RID: 1496
		[Token(Token = "0x4000543")]
		private static ProfilerMarker k_HandleHorizontalLineBreakingMarker;

		// Token: 0x040005D9 RID: 1497
		[Token(Token = "0x4000544")]
		private static ProfilerMarker k_HandleVerticalLineBreakingMarker;

		// Token: 0x040005DA RID: 1498
		[Token(Token = "0x4000545")]
		private static ProfilerMarker k_SaveGlyphVertexDataMarker;

		// Token: 0x040005DB RID: 1499
		[Token(Token = "0x4000546")]
		private static ProfilerMarker k_ComputeCharacterAdvanceMarker;

		// Token: 0x040005DC RID: 1500
		[Token(Token = "0x4000547")]
		private static ProfilerMarker k_HandleCarriageReturnMarker;

		// Token: 0x040005DD RID: 1501
		[Token(Token = "0x4000548")]
		private static ProfilerMarker k_HandleLineTerminationMarker;

		// Token: 0x040005DE RID: 1502
		[Token(Token = "0x4000549")]
		private static ProfilerMarker k_SavePageInfoMarker;

		// Token: 0x040005DF RID: 1503
		[Token(Token = "0x400054A")]
		private static ProfilerMarker k_SaveProcessingStatesMarker;

		// Token: 0x040005E0 RID: 1504
		[Token(Token = "0x400054B")]
		private static ProfilerMarker k_GenerateTextPhaseIIMarker;

		// Token: 0x040005E1 RID: 1505
		[Token(Token = "0x400054C")]
		private static ProfilerMarker k_GenerateTextPhaseIIIMarker;

		// Token: 0x040005E2 RID: 1506
		[FieldOffset(Offset = "0x599")]
		[Token(Token = "0x400054D")]
		private bool m_isRebuildingLayout;

		// Token: 0x040005E3 RID: 1507
		[FieldOffset(Offset = "0x59C")]
		[Token(Token = "0x400054E")]
		private Coroutine m_DelayedGraphicRebuild;

		// Token: 0x040005E4 RID: 1508
		[FieldOffset(Offset = "0x5A0")]
		[Token(Token = "0x400054F")]
		private Coroutine m_DelayedMaterialRebuild;

		// Token: 0x040005E5 RID: 1509
		[FieldOffset(Offset = "0x5A4")]
		[Token(Token = "0x4000550")]
		private Rect m_ClipRect;

		// Token: 0x040005E6 RID: 1510
		[FieldOffset(Offset = "0x5B4")]
		[Token(Token = "0x4000551")]
		private bool m_ValidRect;

		// Token: 0x040005E7 RID: 1511
		[FieldOffset(Offset = "0x5B8")]
		[Token(Token = "0x4000552")]
		[CompilerGenerated]
		private new Action<TMP_TextInfo> OnPreRenderText;

		// Token: 0x020000A1 RID: 161
		[Token(Token = "0x20000A6")]
		[CompilerGenerated]
		private sealed class <DelayedGraphicRebuild>d__88 : IEnumerator<object>, IEnumerator, IDisposable
		{
			// Token: 0x06000621 RID: 1569 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000645")]
			[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
			[DebuggerHidden]
			public <DelayedGraphicRebuild>d__88(int <>1__state)
			{
			}

			// Token: 0x06000622 RID: 1570 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000646")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			// Token: 0x06000623 RID: 1571 RVA: 0x00004728 File Offset: 0x00002928
			[Token(Token = "0x6000647")]
			[Address(RVA = "0x1042C30", Offset = "0x1042030", VA = "0x11042C30", Slot = "6")]
			private bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x17000160 RID: 352
			// (get) Token: 0x06000624 RID: 1572 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x1700016F")]
			object IEnumerator<object>.Current
			{
				[Token(Token = "0x6000648")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x06000625 RID: 1573 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000649")]
			[Address(RVA = "0x1042CD0", Offset = "0x10420D0", VA = "0x11042CD0", Slot = "8")]
			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			// Token: 0x17000161 RID: 353
			// (get) Token: 0x06000626 RID: 1574 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x17000170")]
			object IEnumerator.Current
			{
				[Token(Token = "0x600064A")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "7")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x040005E8 RID: 1512
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000604")]
			private int <>1__state;

			// Token: 0x040005E9 RID: 1513
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000605")]
			private object <>2__current;

			// Token: 0x040005EA RID: 1514
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000606")]
			public TextMeshProUGUI <>4__this;
		}

		// Token: 0x020000A2 RID: 162
		[Token(Token = "0x20000A7")]
		[CompilerGenerated]
		private sealed class <DelayedMaterialRebuild>d__89 : IEnumerator<object>, IEnumerator, IDisposable
		{
			// Token: 0x06000627 RID: 1575 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600064B")]
			[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
			[DebuggerHidden]
			public <DelayedMaterialRebuild>d__89(int <>1__state)
			{
			}

			// Token: 0x06000628 RID: 1576 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600064C")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			// Token: 0x06000629 RID: 1577 RVA: 0x00004740 File Offset: 0x00002940
			[Token(Token = "0x600064D")]
			[Address(RVA = "0x1042D20", Offset = "0x1042120", VA = "0x11042D20", Slot = "6")]
			private bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x17000162 RID: 354
			// (get) Token: 0x0600062A RID: 1578 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x17000171")]
			object IEnumerator<object>.Current
			{
				[Token(Token = "0x600064E")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x0600062B RID: 1579 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600064F")]
			[Address(RVA = "0x1042DD0", Offset = "0x10421D0", VA = "0x11042DD0", Slot = "8")]
			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			// Token: 0x17000163 RID: 355
			// (get) Token: 0x0600062C RID: 1580 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x17000172")]
			object IEnumerator.Current
			{
				[Token(Token = "0x6000650")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "7")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x040005EB RID: 1515
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000607")]
			private int <>1__state;

			// Token: 0x040005EC RID: 1516
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000608")]
			private object <>2__current;

			// Token: 0x040005ED RID: 1517
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000609")]
			public TextMeshProUGUI <>4__this;
		}
	}
}
