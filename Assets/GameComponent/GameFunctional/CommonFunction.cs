using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class CommonFunction 
{
    public static string getNewId()
    {
        Guid myuuid = Guid.NewGuid();
        return myuuid.ToString();
    }
}
