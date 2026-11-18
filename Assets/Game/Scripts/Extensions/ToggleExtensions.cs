//------------------------------------------------------------------------------
// This file is part of MistLand project in Nirvana.
// Copyright © 2016-2016 Nirvana Technology Co., Ltd.
// All Right Reserved.
//------------------------------------------------------------------------------

using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>
/// The extensions for Toggle.
/// </summary>
public static class ToggleExtensions
{
    /// <summary>
    /// Add a new listener to the button.
    /// </summary>
    public static void AddValueChangedListener(
        this Toggle toggle, UnityAction<bool> call)
    {
        toggle.onValueChanged.AddListener(call);
    }
}
