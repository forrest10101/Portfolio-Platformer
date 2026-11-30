using System;
using UnityEngine;

[DisallowMultipleComponent]
public class PlayerAnimation : MonoBehaviour
{
    private struct Part
    {
        public Transform Transform;
        public Vector3 RestPosition;
        public Vector3 RestScale;

        public Part(Transform part)
        {
            Transform = part;
            RestPosition = part.localPosition;
            RestScale = part.localScale;
        }

        public void Pose(Vector3 offset, Vector3 scale)
        {
            if (Transform == null)
                return;

            Transform.localPosition = RestPosition + offset;
            Transform.localScale = Vector3.Scale(RestScale, scale);
        }
    }

    private CharacterController controller;
    private Part body;
    private Part leftHand;
    private Part rightHand;
    private Part leftFoot;
    private Part rightFoot;
    private Part leftEye;
    private Part rightEye;
    private Vector3 previousPosition;
    private float walkPhase;
    private float idlePhase;
    private float walkBlend;
    private float airBlend;
    private float riseBlend;

    private void Awake()
    {
        controller = GetComponentInParent<CharacterController>();
        foreach (Transform child in transform)
        {
            bool isLeft = child.localPosition.x < 0f;
            Part part = new Part(child);

            if (string.Equals(child.name, "Body", StringComparison.OrdinalIgnoreCase))
                body = part;
            else if (string.Equals(child.name, "Hand", StringComparison.OrdinalIgnoreCase))
            {
                if (isLeft) leftHand = part;
                else rightHand = part;
            }
            else if (string.Equals(child.name, "Foot", StringComparison.OrdinalIgnoreCase))
            {
                if (isLeft) leftFoot = part;
                else rightFoot = part;
            }
            else if (child.TryGetComponent<SpriteRenderer>(out _) && child.localPosition.z > 0f)
            {
                if (isLeft) leftEye = part;
                else rightEye = part;
            }
        }

        if (controller == null || body.Transform == null ||
            leftHand.Transform == null || rightHand.Transform == null ||
            leftFoot.Transform == null || rightFoot.Transform == null)
        {
            Debug.LogWarning("Attach PrototypePlayerAnimation to the Model with Body, Hand and Foot children under the CharacterController.", this);
            enabled = false;
        }
    }

    private void OnEnable()
    {
        if (controller != null)
            previousPosition = controller.transform.position;
    }

    private void LateUpdate()
    {
        float dt = Time.deltaTime;
        Vector3 position = controller.transform.position;
        Vector3 displacement = position - previousPosition;
        previousPosition = position;

        if (dt <= 0f)
            return;

        float upwardSpeed = displacement.y / dt;
        displacement.y = 0f;
        float moveSpeed = displacement.magnitude / dt;
        bool grounded = controller.isGrounded;
        float blend = 1f - Mathf.Exp(-16f * dt);

        float walkTarget = grounded ? Mathf.InverseLerp(0.08f, 2.5f, moveSpeed) : 0f;
        walkBlend = Mathf.Lerp(walkBlend, walkTarget, blend);
        airBlend = Mathf.Lerp(airBlend, grounded ? 0f : 1f, blend);
        riseBlend = Mathf.Lerp(riseBlend, Mathf.InverseLerp(-2f, 2f, upwardSpeed), blend);
        idlePhase = Mathf.Repeat(idlePhase + dt * 3f, Mathf.PI * 2f);

        // Advance the stride by distance so the walk slows with the player.
        if (grounded && moveSpeed > 0.08f)
            walkPhase = Mathf.Repeat(walkPhase + displacement.magnitude * 3f, Mathf.PI * 2f);

        float stride = Mathf.Sin(walkPhase);
        float idle = Mathf.Sin(idlePhase);
        float bob = Mathf.Lerp(idle * 0.025f, Mathf.Abs(stride) * 0.055f, walkBlend);
        bob = Mathf.Lerp(bob, 0.045f, airBlend);
        float stretch = Mathf.Lerp(idle * 0.015f * (1f - walkBlend), Mathf.Lerp(-0.025f, 0.075f, riseBlend), airBlend);
        Vector3 bodyScale = new Vector3(1f - stretch * 0.5f, 1f + stretch, 1f - stretch * 0.5f);

        body.Pose(Vector3.up * bob, bodyScale);
        PoseEye(leftEye, bob, bodyScale);
        PoseEye(rightEye, bob, bodyScale);
        PoseSide(leftHand, leftFoot, stride, -1f, bob);
        PoseSide(rightHand, rightFoot, -stride, 1f, bob);
    }

    private void PoseEye(Part eye, float bob, Vector3 bodyScale)
    {
        Vector3 fromBody = eye.RestPosition - body.RestPosition;
        Vector3 offset = Vector3.Scale(fromBody, bodyScale) - fromBody;
        eye.Pose(offset + Vector3.up * bob, Vector3.one);
    }

    private void PoseSide(Part hand, Part foot, float stride, float side, float bob)
    {
        Vector3 walkHand = new Vector3(0f, bob * 0.7f, -stride * 0.20f * walkBlend);
        Vector3 airHand = new Vector3(side * 0.05f, Mathf.Lerp(0.10f, 0.24f, riseBlend), 0.10f);
        hand.Pose(Vector3.Lerp(walkHand, airHand, airBlend), Vector3.one);

        Vector3 walkFoot = new Vector3(0f, Mathf.Max(0f, stride) * 0.14f, stride * 0.25f) * walkBlend;
        Vector3 airFoot = new Vector3(0f, Mathf.Lerp(0.10f, 0.23f, riseBlend), Mathf.Lerp(0.09f, 0.03f, riseBlend));
        foot.Pose(Vector3.Lerp(walkFoot, airFoot, airBlend), Vector3.one);
    }

    private void OnDisable()
    {
        body.Pose(Vector3.zero, Vector3.one);
        leftHand.Pose(Vector3.zero, Vector3.one);
        rightHand.Pose(Vector3.zero, Vector3.one);
        leftFoot.Pose(Vector3.zero, Vector3.one);
        rightFoot.Pose(Vector3.zero, Vector3.one);
        leftEye.Pose(Vector3.zero, Vector3.one);
        rightEye.Pose(Vector3.zero, Vector3.one);
    }
}
