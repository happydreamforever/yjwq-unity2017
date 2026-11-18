//------------------------------------------------------------------------------
// This file is part of MistLand project in Nirvana.
// Copyright © 2016-2016 Nirvana Technology Co., Ltd.
// All Right Reserved.
//------------------------------------------------------------------------------

using System;
using UnityEngine;

/// <summary>
/// The moveable object is used to control the actor movement for lua script.
/// </summary>
public sealed class MoveableObject : MonoBehaviour
{
    private static RaycastHit[] hits = new RaycastHit[8];

    private bool rotating;
    private Quaternion rotateTarget;
    private float rotateSpeed;
    private Action<int> rotateCallback;

    private bool moving;
    private Vector3 moveTarget;
    private float moveSpeed;
    private Action<int> moveCallback;
    private Vector3 offset;
    private bool checkWater = false;
    private float waterHeight = 0f;
    private bool isInWater = false;
    private Action<bool> enterWaterCallBack;

    public Vector3 FixToGround(Vector3 position)
    {
        var isInWater = false;
        float height = float.NegativeInfinity;
        if (this.checkWater)
        {
            float hight_water = Height(GameLayers.Water, position);
            float hight_groud = Height(GameLayers.Walkable, position);
            if (hight_water - hight_groud > this.waterHeight)
            {
                height = hight_water;
                isInWater = true;
            }
            else
            {
                height = hight_groud;
            }
            if (null != this.enterWaterCallBack)
            {
                if (this.isInWater != isInWater)
                    this.enterWaterCallBack(isInWater);
            }
            this.isInWater = isInWater;
        }
        else
        {
            height = Height(GameLayers.Walkable, position);
        }

        if (height > float.NegativeInfinity)
        {
            return new Vector3(position.x, height, position.z);
        }
        else
        {
            return position;
        }
    }

    /// <summary>
    /// Set the callback to receive the rotate event.
    /// </summary>
    public void SetRotateCallback(Action<int> rotateCallback)
    {
        this.rotateCallback = rotateCallback;
    }

    /// <summary>
    /// Set the callback to receive the move event.
    /// </summary>
    public void SetMoveCallback(Action<int> moveCallback)
    {
        this.moveCallback = moveCallback;
    }

    /// <summary>
    /// Set the position offset.
    /// </summary>
    public void SetOffset(Vector3 offset)
    {
        this.offset = offset;
        this.transform.position = FixToGround(this.transform.position) + this.offset;
    }

    /// <summary>
    /// Set the position of this object and fix to ground.
    /// </summary>
    public void SetPosition(float x, float y, float z)
    {
        this.SetPosition(new Vector3(x, y, z));
    }

    /// <summary>
    /// Set the position of this object and fix to ground.
    /// </summary>
    public void SetPosition(Vector3 position)
    {
        this.transform.position = position;
        this.transform.position = FixToGround(this.transform.position) + this.offset;
    }

    /// <summary>
    /// Rotate to the target direction by specify rotate speed.
    /// </summary>
    public void RotateTo(float x, float y, float z, float speed)
    {
        this.RotateTo(new Vector3(x, y, z), speed);
    }

    /// <summary>
    /// Rotate to the target direction by specify rotate speed.
    /// </summary>
    public void RotateTo(Vector3 target, float speed)
    {
        var offset = target - transform.position;
        offset.y = 0;
        if (offset.sqrMagnitude > float.Epsilon)
        {
            this.rotateTarget = Quaternion.LookRotation(offset);
            this.rotateSpeed = speed;
            this.rotating = true;
        }
    }

    /// <summary>
    /// Stop the rotate.
    /// </summary>
    public void StopRotate()
    {
        this.rotating = false;
        if (this.rotateCallback != null)
        {
            this.rotateCallback(0);
        }
    }

    /// <summary>
    /// Move to specify position at specify speed.
    /// </summary>
    public void MoveTo(float x, float y, float z, float speed)
    {
        this.MoveTo(new Vector3(x, y, z), speed);
    }

    /// <summary>
    /// Move to specify position at specify speed.
    /// </summary>
    public void MoveTo(Vector3 target, float speed)
    {
        this.moveTarget = target;
        this.moveSpeed = speed;
        this.moving = true;
    }

    /// <summary>
    /// Stop moving.
    /// </summary>
    public void StopMove()
    {
        this.moving = false;
        if (this.moveCallback != null)
        {
            this.moveCallback(0);
        }
    }

    private void Update()
    {
        if (this.moving && this.rotating)
        {
            var position = this.DoPosition(this.transform.position);
            var rotation = this.DoRotation(this.transform.rotation);
            this.transform.SetPositionAndRotation(position, rotation);
        }
        else if (this.moving)
        {
            var position = this.DoPosition(this.transform.position);
            this.transform.position = position;
        }
        else if (this.rotating)
        {
            var rotation = this.DoRotation(this.transform.rotation);
            this.transform.rotation = rotation;
        }
    }

    private Vector3 DoPosition(Vector3 position)
    {
        var offset = this.moveTarget - position;
        offset.y = 0;
        var movement = offset.normalized * Time.unscaledDeltaTime * this.moveSpeed;
        if (movement.sqrMagnitude >= offset.sqrMagnitude)
        {
            position = this.moveTarget;
            this.moving = false;
            if (this.moveCallback != null)
            {
                this.moveCallback(1);
            }
        }
        else
        {
            position += movement;
        }

        return FixToGround(position) + this.offset;
    }

    private Quaternion DoRotation(Quaternion rotation)
    {
        rotation = Quaternion.Slerp(
            rotation,
            this.rotateTarget,
            Time.unscaledDeltaTime * this.rotateSpeed);

        var angle = Quaternion.Angle(rotation, this.rotateTarget);
        if (angle < 0.01f)
        {
            rotation = this.rotateTarget;
            this.rotating = false;
            if (this.rotateCallback != null)
            {
                this.rotateCallback(1);
            }
        }

        return rotation;
    }

    public float Height(int layer, Vector3 position = new Vector3())
    {
        if (position.Equals(Vector3.zero))
        {
            position = this.gameObject.transform.position;
        }
        float height = float.NegativeInfinity;
        var ray = new Ray(
            position + (10000.0f * Vector3.up), Vector3.down);
        var count = Physics.RaycastNonAlloc(
            ray, hits, float.PositiveInfinity, 1 << layer);
        if (count > 0 && count <= hits.Length)
        {
            for (int i = 0; i < count; ++i)
            {
                var hit = hits[i];
                if (height < hit.point.y)
                {
                    height = hit.point.y;
                }
            }            
        }
        return height;
    }

    public bool CheckWater
    {
        get { return this.checkWater; }
        set
        {
            var oldValue = this.checkWater;
            this.checkWater = value;
            if (oldValue != value)
            {
                this.transform.position = FixToGround(this.transform.position) + this.offset;
            }
        }
    }

    public float WaterHeight
    {
        get { return this.waterHeight; }
        set
        {
            var oldValue = this.waterHeight;
            this.waterHeight = value;
            if (oldValue != value)
            {
                this.transform.position = FixToGround(this.transform.position) + this.offset;
            }
        }
    }

    public bool IsInWater
    {
        get { return this.isInWater; }
    }

    public void SetEnterWaterCallBack(Action<bool> callBack)
    {
        this.enterWaterCallBack = callBack;
        if (null != callBack)
        {
            callBack(this.isInWater);
        }
    }
}
