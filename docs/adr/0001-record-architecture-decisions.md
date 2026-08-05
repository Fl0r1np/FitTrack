# record architecture decisions

Date: 2026-08-04

## Status

* Status: Accepted

## Context and Problem Statement

We need to record the architectural decisions made on this project.
Without a formal process, it is easy to lose track of why certain technologies
or design patterns were chosen over time.

## Decision

We will use Architecture Decision Records, as described by Michael Nygard in
this article:
<http://thinkrelevance.com/blog/2011/11/15/documenting-architecture-decisions>

We will store these records in the project repository alongside the code.

## Consequences

* We will have a historical log of decisions and the context in which they were made.
* Onboarding new developers will be easier as they can read through past decisions.
* We must commit to taking the time to write an ADR when making significant
  architectural choices.
