---
sidebar_position: 5
---

# Branched transitions

There are cases where you have more than one transition from a state with the same action. You want the machine to trigger one by a value match decision, like a switch case. You can achieve this by using lots of [conditions](transitions.mdx#conditional-transitions). Luckyly in this case you can use a branched transition.

A branched transition allows the developer to define a transition to multiple states, being each target state bound to a value. Then, given the return value of a function the machine decides which state to target.

Example: take a scenario where we have a vehicles traffic light that optimizes itself avoiding unnecesarry red lights by using caution (blinking in yellow) and green if people flow is optimal.

```cs

enum PeopleStatus {
    NONE,
    FEW,
    LOTS
}

PeopleStatus CheckPeople() {
    return PeopleStatus.NONE; // Imagine this is a real decision that returns PeopleStatus dynamically
}

var machine = StateMachine<string, string, int>.Factory((mb) => {
    var green = mb.AddState("green");
    var yellowBlinkng = mb.AddState("yellowBlinking");
    var red = mb.AddState("red");

    // We define transitions from green to both red or yellow depending on people presence.
    // Note that we don't define a transition when people presence is PeopleStatus.NONE, in this case we keep the machine in "green".
    var peopleTransitionBranching = new Dictionary<PeopleStatus, Transition<string, string, int>>() {
        { PeopleStatus.FEW, new(yellowBlinkng) },
        { PeopleStatus.LOTS, new(red) }
    };
    green.AddBranchedTransition("toggle", CheckPeople, peopleTransitionBranching);

    // We define transitions to go back to green
    red.AddTransition("toggle", green);
    yellowBlinking.AddTransition("toggle", green);
}, "green")();

```

By using this approach we avoid defining repetitive and difficult to maintain conditions.