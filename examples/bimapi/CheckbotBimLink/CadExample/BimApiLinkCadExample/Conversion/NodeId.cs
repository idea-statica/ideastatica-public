using CadExampleApi;
using IdeaStatiCa.BimApi;
using IdeaStatiCa.BimApiLink.Identifiers;
using System;
using System.Globalization;

namespace BimApiLinkCadExample.Conversion
{
	/// <summary>
	/// A node has no id of its own in the CAD model, so it is identified by its coordinates: "x;y;z".
	/// </summary>
	/// <remarks>
	/// The id is the one <c>ConnectionIdentifier</c> gives the node of a connection at the same point. So the node of a
	/// connection and the member end at that point are one node.
	/// </remarks>
	internal static class NodeId
	{
		/// <summary>
		/// The id of the node at the point.
		/// </summary>
		public static string Of(CadPoint3D point)
			=> (string)new ConnectionIdentifier<IIdeaConnectionPoint>(point.X, point.Y, point.Z).Node.GetId();

		/// <summary>
		/// The point a node id stands for. Reads the "x;y;z" format that <c>ConnectionIdentifier</c> writes.
		/// </summary>
		public static CadPoint3D ToPoint(string nodeId)
		{
			string[] coordinates = nodeId.Split(';');
			if (coordinates.Length != 3)
			{
				throw new FormatException($"'{nodeId}' is not a node id.");
			}

			return new CadPoint3D(Parse(coordinates[0]), Parse(coordinates[1]), Parse(coordinates[2]));
		}

		/// <summary>
		/// Reads one coordinate of a node id.
		/// </summary>
		private static double Parse(string coordinate) => double.Parse(coordinate, NumberStyles.Float, CultureInfo.InvariantCulture);
	}
}
