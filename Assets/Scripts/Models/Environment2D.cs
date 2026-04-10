using UnityEngine;

using System;
using System.Collections.Generic;

[System.Serializable]
public class CreateEnvironmentRequest
{
    public int Id;
    public string UserId;
    public string Name;
    public int MaxHeight;
    public int MaxLength;
}
