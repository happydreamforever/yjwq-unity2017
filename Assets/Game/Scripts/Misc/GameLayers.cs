//------------------------------------------------------------------------------
// This file is part of MistLand project in Nirvana.
// Copyright © 2016-2016 Nirvana Technology Co., Ltd.
// All Right Reserved.
//------------------------------------------------------------------------------

using UnityEngine;

/// <summary>
/// The game layers.
/// </summary>
public static class GameLayers
{
    private static int? walkable;
    private static int? clickable;
    private static int? mainRole;
    private static int? role;
    private static int? areaAtmosphere;
    private static int? water;

    /// <summary>
    /// Gets the default layer.
    /// </summary>
    public static int Default
    {
        get { return 0; }
    }

    /// <summary>
    /// Gets the walkable layer.
    /// </summary>
    public static int Walkable
    {
        get
        {
            if (!walkable.HasValue)
            {
                walkable = LayerMask.NameToLayer("Walkable");
            }

            return walkable.Value;
        }
    }

    /// <summary>
    /// Gets the clickable layer.
    /// </summary>
    public static int Clickable
    {
        get
        {
            if (!clickable.HasValue)
            {
                clickable = LayerMask.NameToLayer("Clickable");
            }

            return clickable.Value;
        }
    }

    /// <summary>
    /// Gets the main role layer.
    /// </summary>
    public static int MainRole
    {
        get
        {
            if (!mainRole.HasValue)
            {
                mainRole = LayerMask.NameToLayer("MainRole");
            }

            return mainRole.Value;
        }
    }

    /// <summary>
    /// Gets the role layer.
    /// </summary>
    public static int Role
    {
        get
        {
            if (!role.HasValue)
            {
                role = LayerMask.NameToLayer("Role");
            }

            return role.Value;
        }
    }

    /// <summary>
    /// Gets the area atmosphere layer.
    /// </summary>
    public static int AreaAtmosphere
    {
        get
        {
            if (!areaAtmosphere.HasValue)
            {
                areaAtmosphere = LayerMask.NameToLayer("AreaAtmosphere");
            }

            return areaAtmosphere.Value;
        }
    }

    public static int Water
    {
        get
        {
            if (!water.HasValue)
            {
                water = LayerMask.NameToLayer("Water");
            }

            return water.Value;
        }
    }
}
