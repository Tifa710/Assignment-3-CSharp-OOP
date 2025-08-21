Use a struct when you need a small, lightweight, immutable value type (like a point or coordinate).
Use a record when you want an immutable reference type mainly for data models with built-in value-based equality.
Use a class for most cases, especially when you need complex behavior, inheritance, or mutable reference types.
