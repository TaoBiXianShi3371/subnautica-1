using System;
using System.Collections.Generic;
using UnityEngine;
using Face = Base.Face;
using FaceType = Base.FaceType;

namespace PanoramicWindows;

internal sealed class Window
{
	public Face Face;

	public Int3 Room;

	public MeshFilter[] Filters;

	public Vector3 Center;

	public Vector3 Axis;

	public Window Low;

	public Window High;

	public static Window Read(Base habitat, BaseDeconstructable part)
	{
		if (!part.face.HasValue || part.faceType != FaceType.Window)
		{
			return null;
		}
		Face face = part.face.Value;
		Int3 mins = part.bounds.mins;
		Base.CellType cell = habitat.GetCell(mins);
		if (cell != Base.CellType.LargeRoom && cell != Base.CellType.LargeRoomRotated)
		{
			return null;
		}
		if (habitat.GetFace(face) != FaceType.Window)
		{
			return null;
		}
		List<MeshFilter> filters = new List<MeshFilter>();
		Window window = null;
		foreach (MeshFilter filter in part.GetComponentsInChildren<MeshFilter>(true))
		{
			Mesh mesh = filter.sharedMesh;
			if (filter.GetComponent<MeshRenderer>() == null || mesh == null)
			{
				continue;
			}
			if (!Sections.KnownWindow(mesh))
			{
				return null;
			}
			filters.Add(filter);
			if (mesh.name.StartsWith("LargeRoom_InteriorWindowSide01Glass", StringComparison.Ordinal))
			{
				Vector3 center = mesh.bounds.center;
				center.y = -7.5f;
				window = new Window
				{
					Face = face,
					Room = mins,
					Center = filter.transform.TransformPoint(center),
					Axis = filter.transform.up
				};
			}
		}
		if (window != null)
		{
			window.Filters = filters.ToArray();
		}
		return window;
	}

	public void Connect(Window other)
	{
		if (Face.direction != other.Face.direction || !Room.Equals(other.Room))
		{
			return;
		}
		Int3 delta = Face.cell - other.Face.cell;
		if (delta.y != 0 || Math.Abs(delta.x) + Math.Abs(delta.z) != 1)
		{
			return;
		}
		Vector3 offset = other.Center - Center;
		if (Mathf.Abs(Vector3.Dot(offset.normalized, Axis)) < 0.995f)
		{
			return;
		}
		if (Vector3.Dot(offset, Axis) > 0f)
		{
			High = other;
		}
		else
		{
			Low = other;
		}
	}
}
