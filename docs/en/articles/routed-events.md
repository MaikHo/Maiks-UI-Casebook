# Routed Events: source, sender and handled state

A handler on a containing control can observe an event raised by a child. Do not equate the callback's sender with the event's source, or its Handled flag with cancellation of a business operation. This is especially important when composing controls, diagnostics and keyboard or pointer behavior.

## The path is not a new domain action <!-- casebook:route -->
Avalonia's Interactive builds a route through InteractiveParent, normally the visual parent. The event registration determines whether the route supports Tunnel, Bubble or Direct. The individual handler's subscription selects the phases it receives. The same combined event travels from the outer element toward the source in Tunnel, then from the source outward in Bubble; its Source remains the button in the example. The sender is the element at which the callback is invoked.

In the sample tree, StackPanel (root) contains Border (middle), which contains Button (leaf). We register a custom event supporting both phases and a separate Direct event. The controls are created in the program on the Headless dispatcher, so no model or ViewModel is involved. In an application a View can register the corresponding handler on an existing named container after initialization. Use a Command for the intended domain action rather than treating every observed phase as another action.


## Expected result and actual route <!-- casebook:expected-result -->

The same handler is registered on all three controls and explicitly listens to both phases. Each callback verifies the same Source reference and records the actual sender, Route and Handled flag. RaiseEvent is invoked on the child; no native input is generated.


| Phase | Callback senders | Source |
| --- | --- | --- |
| Tunnel | root → middle → leaf | leaf |
| Bubble | leaf → middle → root | leaf |
| Direct (separate event) | leaf only | leaf |

## Handled is a flag, not rollback <!-- casebook:handled-route -->

The middle control marks the event Handled during Tunnel. The earlier root callback has already run. Ordinary handlers at the leaf and the later ordinary Bubble subscriptions no longer receive this event. An explicitly registered observer with handledEventsToo: true still receives it during Bubble, with Handled still true. Do not use this flag for reversing a command or cancelling a task, and do not use handledEventsToo indiscriminately to trigger another action.


## Default subscription and direct event <!-- casebook:default-direct -->

AddHandler without a routes argument defaults to Direct | Bubble, not Tunnel | Bubble. The root's default handler therefore receives one Bubble callback in this combined event. The separately registered Direct event only invokes the source's handler, even if the ancestors subscribe to it.


## Removing handlers: the current route remains <!-- casebook:subscription-snapshot -->

If a view becomes inactive during an event or a handler changes its subscriptions, removal does not cancel the event route that already started. In Avalonia 12.2.1 and 12.2.2, Interactive.RaiseEvent builds the instance-handler list before the first invocation. EventRoute uses that list for both phases; RemoveHandler removes matching registrations from the control, not from the route that has already been constructed.

| State in the example | Observed invocations |
| --- | --- |
| Root tunnel handler removes the twice-registered old bubble handler and adds a new one | root:Tunnel → old:Bubble → old:Bubble |
| Next RaiseEvent with new arguments | root:Tunnel → new:Bubble |
| Tunnel invalidates the state and removes the guarded handler | deactivated → guarded:inactive, no business effect |
| Next RaiseEvent | deactivated, no removed-handler invocation |

The duplicate registration is deliberate: RemoveHandler removes both matching instance registrations for that delegate, but not the two copies in the current route. Check whether a view or operation is still active at the start of its handler if it can become invalid during an event. The guard here is a simple local bool, not a thread-safe lock, authorization check, or way to undo an effect that already happened.

## Complete example code <!-- casebook:example -->

The registration defines both events. CreateTree connects the three controls via Child and Children.

{{code path="Program.cs" region="setup"}}

The handler checks Source and records the actual sender and route. The subscription takes place before RaiseEvent.

{{code path="Program.cs" region="handlers"}}

In the second tree the middle callback marks Handled. Only the Bubble observer gets a later callback.

{{code path="Program.cs" region="handled"}}

A new tree demonstrates the default subscription and direct callback as separate control cases.

{{code path="Program.cs" region="direct-default"}}

The tunnel handler changes the Border subscriptions. The expected invocation lists distinguish the current route from a later RaiseEvent.

{{code path="Program.cs" region="subscription-snapshot"}}

The state guard prevents the simulated effect even when the removed handler is invoked once more on the current route.

{{code path="Program.cs" region="handler-lifetime"}}

[Complete example project](../../../examples/routed-events/README.md)

## Run and limits <!-- casebook:verification -->

Run both locked profiles with .NET 10: their output records six callbacks in order for the combined event, two ordinary callbacks followed by the handled observer, one default Bubble callback, and one Direct callback; the program asserts these sequences and the exact source reference. Avalonia 12.2.1 and 12.2.2 EventRoute implementations are identical; Interactive.BuildEventRoute visibility changes from protected to protected internal, not the routing algorithm. The example uses only public APIs. Actual Linux Headless object events, no native input, templated popup route, class-handler ordering, or screen-reader verification. 17 package/version pairs from existing locks, all 17 local NuSpec license declarations MIT; no new delivered package/version pairs or copied third-party code.

The four additional instance-subscription and state-guard cases ran in both locked Linux Headless profiles. The original four cases remain intact; no claim about class handlers, asynchronous or nested raises, native input, or real business operations.

## Sources <!-- casebook:sources -->

- [Interactive 12.2.1](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Interactivity/Interactive.cs)
- [EventRoute 12.2.1](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Interactivity/EventRoute.cs)
- [Interactive 12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Interactivity/Interactive.cs)
- [EventRoute 12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Interactivity/EventRoute.cs)
- [Original Interactive tests 12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/tests/Avalonia.Base.UnitTests/Interactivity/InteractiveTests.cs)
- [RoutedEvent registration 12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Interactivity/RoutedEvent.cs)
