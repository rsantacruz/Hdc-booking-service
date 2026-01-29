# QueueFlow Architecture Overview

QueueFlow follows Clean Architecture principles to ensure separation of concerns, testability, and scalability.

Layers:
- Domain: Business rules and entities
- Application: Use cases and contracts
- Infrastructure: Technical implementations
- API: Delivery mechanism

Dependency rule: Inner layers must not depend on outer layers.
