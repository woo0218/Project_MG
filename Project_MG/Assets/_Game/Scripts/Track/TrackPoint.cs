using System;
using UnityEngine;

[Serializable]
public class TrackPoint
{
    public string sectionName;
    public Vector3 position;
    public bool majorCorner;

    public TrackPoint(string sectionName, Vector3 position, bool majorCorner = false)
    {
        this.sectionName = sectionName;
        this.position = position;
        this.majorCorner = majorCorner;
    }
}
