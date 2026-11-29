using System;
using UnityEngine;

namespace RadialTabs
{
    /// <summary>
    /// Where one recipe icon sits on the radial layout: its distance from the centre, its angle and
    /// its size. Computed per icon from the crafting tree node it belongs to.
    /// </summary>
    internal sealed class RadialCell
    {
        private static readonly RadialCell InvalidCell = new RadialCell(0f, 0f, 0f, 0f, 0, null);

        public readonly float radius;
        public readonly float size;
        public readonly float angle;
        public readonly float groupAngle;
        public readonly int siblings;
        public readonly RadialCell parent;

        public Vector2 Position => new Vector2(radius * Mathf.Cos(angle), radius * Mathf.Sin(angle));

        private RadialCell(float radius, float angle, float size, float groupAngle, int siblings, RadialCell parent)
        {
            this.radius = radius;
            this.size = size;
            this.angle = angle;
            this.parent = parent;
            this.groupAngle = groupAngle;
            this.siblings = siblings;
        }

        public static RadialCell Create(TreeNode node)
        {
            if (node.parent == null)
            {
                return InvalidCell;
            }

            RadialCell parentCell = Create(node.parent);
            if (parentCell == InvalidCell)
            {
                return CreateRootCell(node);
            }

            return parentCell.radius == 0f ? CreateChildCellWithOneElementAtRoot(node, parentCell) : CreateChildCell(node, parentCell);
        }

        private static RadialCell CreateRootCell(TreeNode node)
        {
            int childCount = node.parent.childCount;
            float lineSize = Settings.RootIconSize.Value;
            if (childCount <= 1)
            {
                return new RadialCell(0f, 0f, lineSize, float.NaN, childCount, InvalidCell);
            }

            int index = node.parent.IndexOf(node);
            float polygonRadius = GetPolygonRadius(lineSize, childCount);
            if (childCount > Settings.MaxRootIconCount.Value)
            {
                polygonRadius = GetPolygonRadius(lineSize, Settings.MaxRootIconCount.Value);
                lineSize = GetPolygonLineSize(polygonRadius, childCount);
            }

            float angle = (float)Math.PI * 2f / childCount * index + GetExtraAngleOffset(childCount);
            return new RadialCell(polygonRadius, angle, lineSize, float.NaN, childCount, InvalidCell);
        }

        private static RadialCell CreateChildCellWithOneElementAtRoot(TreeNode node, RadialCell parent)
        {
            int childCount = node.parent.childCount;
            float lineSize = ComputeNewSize(parent);
            float radius = ComputeNewRadius(parent, lineSize);
            int index = node.parent.IndexOf(node);
            float polygonLineCount = GetPolygonLineCount(radius, lineSize);
            if (childCount > polygonLineCount)
            {
                lineSize = GetPolygonLineSize(radius, childCount);
            }

            float angle = (float)Math.PI * 2f / childCount * index + GetExtraAngleOffset(childCount);
            return new RadialCell(radius, angle, lineSize, float.NaN, childCount, parent);
        }

        private static RadialCell CreateChildCell(TreeNode node, RadialCell parent)
        {
            int childCount = node.parent.childCount;
            float lineSize = ComputeNewSize(parent);
            float radius = ComputeNewRadius(parent, lineSize);
            float polygonLineCount = GetPolygonLineCount(radius, lineSize);
            int index = node.parent.IndexOf(node);
            if (childCount > polygonLineCount)
            {
                lineSize = GetPolygonLineSize(radius, childCount);
                float angle = (float)Math.PI * 2f / childCount * index + GetExtraAngleOffset(childCount);
                return new RadialCell(radius, angle, lineSize, float.NaN, childCount, parent);
            }

            float angleStep = (float)Math.PI * 2f / polygonLineCount;
            float baseAngle = childCount > parent.siblings ? parent.groupAngle : parent.angle;
            if (float.IsNaN(baseAngle))
            {
                baseAngle = parent.angle;
            }

            float angle2 = baseAngle + angleStep * (index - (childCount - 1) / 2f);
            return new RadialCell(radius, angle2, lineSize, baseAngle, childCount, parent);
        }

        /// <summary>
        /// Size of a ring below the first: the parent shrunk by the configured percentage, then minus
        /// the fixed delta, times the multiplier, never below the minimum.
        /// </summary>
        private static float ComputeNewSize(RadialCell parent)
        {
            float shrunk = parent.size * (1f - Settings.IconSizeShrinkPercent.Value / 100f);
            float size = (shrunk - Settings.IconSizeReductionDelta.Value) * Settings.IconSizeReductionMult.Value;
            return Mathf.Max(size, Settings.MinIconSize.Value);
        }

        private static float ComputeNewRadius(RadialCell parent, float size)
        {
            return parent.radius + parent.size / 2f + size / 2f;
        }

        private static float GetExtraAngleOffset(int elementCount)
        {
            return elementCount < 2 ? 0f : -(float)Math.PI * (elementCount - 2) / (2 * elementCount);
        }

        private static float GetPolygonRadius(float lineSize, float lineCount)
        {
            return lineSize / (2f * Mathf.Sin((float)Math.PI / lineCount));
        }

        public static float GetPolygonLineCount(float radius, float lineSize)
        {
            return (float)(Math.PI / Math.Asin(lineSize / (2f * radius)));
        }

        public static float GetPolygonLineSize(float radius, float lineCount)
        {
            return 2f * radius * Mathf.Sin((float)Math.PI / lineCount);
        }
    }
}
