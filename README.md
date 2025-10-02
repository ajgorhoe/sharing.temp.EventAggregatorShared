# Generic Event Aggregator

Copyright (c) Igor Grešovnik

## About Event Aggregator

This is a simple generic event aggregator, launched as learning / experimental project of the Investigative Generic Library. The project was created to experiment with a way to fulfill a specific need in the scope of my professional work at that time.

There might be some extensions of the project in the future. In particular,
asynshronous triggering of events in a parallel thread should be added to cover use cases where filtering and execution of events may be too heavy-wight with respect to the expected maximum frequency of the events (because of which synchronous execution might have negative impacts on other tasks performed by the thread that triggers the events).

**Note**:
This project is not actively developed. A heavily modified and updated version of the event aggregator may be included in another IGLib project.

## License

Copyright © Igor Grešovnik.

See [LICENSE.md](https://github.com/ajgorhoe/IGLib.modules.IGLibEventAggregator/blob/main/LICENSE.md) ([local version](./LICENSE.md)) for license information.

Disclaimer:  
The repository owner reserves the right to change the license to any of the permissive open source licenses, such as the Apache-2 or MIT license.
