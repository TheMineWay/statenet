---
sidebar_position: 1
description: Learn what StateNet is, follow a traffic-light state-machine example, and check its supported .NET versions.
---

# StateNet documentation

StateNet is a .NET library for defining and running state machines. A machine has a current state, accepts actions, and changes state when an available transition matches an action.

## What you will build

The tutorial uses a small traffic-light machine. Its states are `Red`, `Green`, and `Yellow`; the `Change` action advances through the cycle:

```mermaid
stateDiagram-v2
    Red --> Green: Change
    Green --> Yellow: Change
    Yellow --> Red: Change
```

The machine is built by defining states and adding transitions to the state objects returned by `AddState`. This is the recommended style throughout these docs.

## Compatibility

StateNet targets .NET 8, .NET 9, .NET 10, and .NET 11.
