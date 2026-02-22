using System;
using UnityEngine;

[RequireComponent(typeof(Animator))]
public class Door : GridContent
{
    public static Action<int> OnDoorOpened;
    private Animator animator;
    private const string OPEN_KEY = "open";
    public bool isOpen = false;
    [SerializeField] private int room;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    public void Open()
    {
        if (isOpen) return;
        isOpen = true;
        animator.SetTrigger(OPEN_KEY);
        OnDoorOpened?.Invoke(room);
    }

    public override string GetName() => "Door";
    public override string GetDesc() => "";

}